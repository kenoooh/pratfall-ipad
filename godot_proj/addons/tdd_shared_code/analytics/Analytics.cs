using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Godot;

public static class Analytics
{
	private static AnalyticsConfig _config;

	private static AnalyticsHeartbeat _heartbeat;

	private static AnalyticsSaveData _userData;

	private static Guid _sessionId;

	private static string _currentRegion;

	private static int _trackedEvents;

	private static readonly ConcurrentQueue<AnalyticsEvent> EventQueue = new ConcurrentQueue<AnalyticsEvent>();

	private static CancellationTokenSource _flushToken;

	private static readonly List<AnalyticsEvent> AnalyticsEvents = new List<AnalyticsEvent>(32);

	private static readonly SemaphoreSlim FlushLock = new SemaphoreSlim(1, 1);

	private static CancellationTokenSource _heartbeatCts;

	private static readonly System.Net.Http.HttpClient HttpClient = new System.Net.Http.HttpClient();

	private static readonly JsonSerializerOptions JsonSerializerOptions = new JsonSerializerOptions
	{
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
		DefaultIgnoreCondition = JsonIgnoreCondition.Never
	};

	public static bool IsEnabled { get; private set; }

	public static string UserId => _userData?.UserId;

	public static void Setup(AnalyticsConfig config)
	{
		_config = config;
		HttpClient.DefaultRequestHeaders.Add("X-API-Key", config.ApiKey);
	}

	public static void SetEnabled(bool enabled)
	{
		IsEnabled = enabled && BuildHelper.IsValid();
		if (IsEnabled)
		{
			Initialize();
			StartFlushLoop();
			StartHeartbeat();
			LoadEventsFromFile();
		}
		else
		{
			StopFlushLoop();
			StopHeartbeat();
		}
	}

	private static void Initialize()
	{
		if (_userData == null)
		{
			_userData = LoadSaveData();
			_heartbeat = new AnalyticsHeartbeat
			{
				UserId = _userData?.UserId,
				ProjectName = Game.Config.GameName,
				Region = GetRegion()
			};
			Log.Always("Analytics initialized for user: " + _userData?.UserId, Log.LogLevel.Info, "[color=cyan]Analytics[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\analytics\\Analytics.cs", 88);
		}
	}

	public static async Task Shutdown()
	{
		if (!IsEnabled)
		{
			return;
		}
		StopFlushLoop();
		StopHeartbeat();
		await FlushEventsAsync();
		await FlushLock.WaitAsync();
		try
		{
			WriteEventsToFile();
		}
		finally
		{
			FlushLock.Release();
		}
	}

	public static void Track(string eventType, bool forceFlush = false)
	{
		if (IsEnabled)
		{
			AnalyticsEvent analyticsEvent = new AnalyticsEvent();
			analyticsEvent.EventType = eventType;
			analyticsEvent.SessionId = _sessionId.ToString();
			analyticsEvent.Timestamp = DateTime.UtcNow;
			AnalyticsEvent analyticsEvent2 = analyticsEvent;
			EventQueue.Enqueue(analyticsEvent2);
			if (forceFlush)
			{
				FlushAsync();
			}
		}
	}

	public static void Track<T>(string eventType, T data, bool forceFlush = false) where T : struct
	{
		if (IsEnabled)
		{
			AnalyticsEvent analyticsEvent = new AnalyticsEvent();
			analyticsEvent.EventType = eventType;
			analyticsEvent.SessionId = _sessionId.ToString();
			analyticsEvent.Data = data;
			analyticsEvent.Timestamp = DateTime.UtcNow;
			AnalyticsEvent analyticsEvent2 = analyticsEvent;
			EventQueue.Enqueue(analyticsEvent2);
			if (forceFlush)
			{
				FlushAsync();
			}
		}
	}

	public static void SetSessionId(Guid sessionId)
	{
		_sessionId = sessionId;
	}

	public static async Task FlushAsync()
	{
		await FlushEventsAsync();
	}

	private static void StartFlushLoop()
	{
		_flushToken?.Cancel();
		_flushToken = new CancellationTokenSource();
		Task.Run(() => FlushQueue(_flushToken.Token));
	}

	private static void StopFlushLoop()
	{
		_flushToken?.Cancel();
		_flushToken?.Dispose();
		_flushToken = null;
	}

	private static async Task FlushQueue(CancellationToken token)
	{
		while (!token.IsCancellationRequested)
		{
			try
			{
				await Task.Delay(_config.FlushIntervalMs, token);
				await FlushEventsAsync();
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch (Exception)
			{
			}
		}
	}

	private static async Task FlushEventsAsync()
	{
		if (EventQueue.IsEmpty && AnalyticsEvents.Count == 0)
		{
			return;
		}
		await FlushLock.WaitAsync();
		try
		{
			AnalyticsEvent analyticsEvent;
			while (EventQueue.TryDequeue(out analyticsEvent))
			{
				AnalyticsEvents.Add(analyticsEvent);
			}
			if (AnalyticsEvents.Count == 0)
			{
				return;
			}
			if (AnalyticsEvents.Count > _config.MaxEventsKeptInQueue)
			{
				int toRemove = AnalyticsEvents.Count - _config.MaxEventsKeptInQueue;
				AnalyticsEvents.RemoveRange(0, toRemove);
			}
			using HttpResponseMessage response = await HttpClient.PostAsJsonAsync(_config.AnalyticsUrl, AnalyticsEvents, JsonSerializerOptions);
			if (response.IsSuccessStatusCode)
			{
				_trackedEvents += AnalyticsEvents.Count;
				AnalyticsEvents.Clear();
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			FlushLock.Release();
		}
	}

	private static void WriteEventsToFile()
	{
		if (AnalyticsEvents.Count == 0 || !_config.WriteUnsentEventsToFile)
		{
			return;
		}
		using FileAccess createdFile = FileAccess.Open(_config.EventsQueueDataPath, FileAccess.ModeFlags.Write);
		createdFile?.StoreString(JsonSerializer.Serialize(AnalyticsEvents, JsonSerializerOptions));
	}

	private static void LoadEventsFromFile()
	{
		if (!_config.WriteUnsentEventsToFile)
		{
			return;
		}
		string filePath = _config.EventsQueueDataPath;
		if (!FileAccess.FileExists(filePath))
		{
			return;
		}
		using FileAccess existingFile = FileAccess.Open(filePath, FileAccess.ModeFlags.Read);
		if (existingFile == null)
		{
			return;
		}
		string content = existingFile.GetAsText();
		if (!string.IsNullOrEmpty(content))
		{
			List<AnalyticsEvent> events = JsonSerializer.Deserialize<List<AnalyticsEvent>>(content, JsonSerializerOptions);
			if (events != null && events.Count > 0)
			{
				foreach (AnalyticsEvent e in events)
				{
					EventQueue.Enqueue(e);
				}
			}
		}
		existingFile.Close();
		DirAccess.RemoveAbsolute(filePath);
	}

	private static void StartHeartbeat()
	{
		StopHeartbeat();
		if (_config.UseHeartbeat)
		{
			_heartbeatCts = new CancellationTokenSource();
			RunHeartbeatLoop(_heartbeatCts.Token);
		}
	}

	private static void StopHeartbeat()
	{
		_heartbeatCts?.Cancel();
		_heartbeatCts?.Dispose();
		_heartbeatCts = null;
	}

	private static async Task RunHeartbeatLoop(CancellationToken token)
	{
		await SendHeartbeatAsync();
		using PeriodicTimer timer = new PeriodicTimer(TimeSpan.FromSeconds(_config.HeartbeatInterval));
		try
		{
			while (await timer.WaitForNextTickAsync(token))
			{
				await SendHeartbeatAsync();
			}
		}
		catch (OperationCanceledException)
		{
		}
	}

	private static async Task SendHeartbeatAsync()
	{
		try
		{
			_heartbeat.Region = GetRegion();
			await HttpClient.PostAsJsonAsync(_config.HeartbeatUrl, _heartbeat, JsonSerializerOptions);
		}
		catch
		{
		}
	}

	private static AnalyticsSaveData LoadSaveData()
	{
		string filePath = _config.SaveDataPath;
		if (FileAccess.FileExists(filePath))
		{
			using FileAccess existingFile = FileAccess.Open(filePath, FileAccess.ModeFlags.Read);
			if (existingFile != null)
			{
				string content = existingFile.GetAsText();
				if (!string.IsNullOrEmpty(content))
				{
					return JsonSerializer.Deserialize<AnalyticsSaveData>(content, JsonSerializerOptions);
				}
			}
		}
		AnalyticsSaveData data = new AnalyticsSaveData
		{
			UserId = Guid.NewGuid().ToString()
		};
		using FileAccess createdFile = FileAccess.Open(filePath, FileAccess.ModeFlags.Write);
		createdFile?.StoreString(JsonSerializer.Serialize(data, JsonSerializerOptions));
		return data;
	}

	private static string GetRegion()
	{
		if (string.IsNullOrEmpty(_currentRegion))
		{
			try
			{
				_currentRegion = RegionInfo.CurrentRegion.TwoLetterISORegionName;
				if (_currentRegion == "IV")
				{
					_currentRegion = GamePlatformBase.GetRegionFromLocale("XX");
				}
			}
			catch (CultureNotFoundException)
			{
				_currentRegion = "XX";
			}
		}
		return _currentRegion;
	}
}
