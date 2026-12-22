#define INCLUDE_LOGGING
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Sockets;
using System.Net.WebSockets;
using Godot;

[GlobalClass]
public partial class GameEntry : Node
{
	public static Node RootNode;

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public Color ClearColor = Colors.Black;

	[Export(PropertyHint.None, "")]
	public string AnalyticsApiKey;

	[ExportGroup("EOS Settings", "")]
	[Export(PropertyHint.None, "")]
	public string EosProductId;

	[Export(PropertyHint.None, "")]
	public string EosSandboxId;

	[Export(PropertyHint.None, "")]
	public string EosDeploymentId;

	[Export(PropertyHint.None, "")]
	public string EosClientId;

	[Export(PropertyHint.None, "")]
	public string EosClientSecret;

	private GcTimingListener _gcListener;

	public static bool IsFirstLaunch { get; private set; }

	public override void _Ready()
	{
		base._Ready();
		MobileDiagnostics.Start();
		MobileDiagnostics.Mark("GameEntry._Ready");
		RootNode = this;
		CrashReporter.AddSkipReportFilter(() => ModManager.IsLoading || ModManager.EnabledModCount > 0);
		if (SettingsManager.PeekIsAnalyticsEnabled())
		{
			CrashReporter.Initialize();
		}
		Network.Initialize();
		MobileDiagnostics.Mark("Network.Initialize complete");
		RenderingServer.SetDefaultClearColor(ClearColor);
		Game.OnQuit = (Action)Delegate.Combine(Game.OnQuit, (Action)delegate
		{
			if (!string.IsNullOrEmpty(GameOverUIController.GifExportPath))
			{
				FileHelper.OpenDirectoryInFileExplorer(Path.GetDirectoryName(ProjectSettings.GlobalizePath(GameOverUIController.GifExportPath)));
			}
			SettingsManager.Shutdown();
		});
		Log.ShouldPrintException = ShouldPrintException;
		SmokeTest.StartLogFile();
		GameConfig gameConfig = new GameConfig
		{
			AllowUserLocalization = false,
			Steam = new SteamConfig
			{
				AppId = 4244510u
			}
		};
		Game.Start(this, gameConfig, OnGameSetupCompleted);
		MobileDiagnostics.Mark("Game.Start returned");
	}

	private void OnGameSetupCompleted()
	{
		MobileDiagnostics.Mark("OnGameSetupCompleted");
		Analytics.Setup(new AnalyticsConfig
		{
			UseHeartbeat = true,
			ApiKey = AnalyticsApiKey
		});
		VoiceSpeakingOverlay voiceSpeakingOverlay = new VoiceSpeakingOverlay();
		voiceSpeakingOverlay.Name = new StringName("VoiceSpeakingOverlay");
		AddChild(voiceSpeakingOverlay, forceReadableName: false, InternalMode.Disabled);
		InputActions.Setup();
		double connectionResetTime = 15.0;
		Network.Setup(new NetworkConfig
		{
			ConnectionTimeoutCheckInterval = 1.0,
			ConnectionResetTime = connectionResetTime
		});
		NetworkUpdateManager.CanRequestMissingSpawns = () => Network.UpdateManager.HasReceivedFullState && !NetworkSceneComponentManager.IsChangingScenes && LevelManager.Instance.IsValid() && !LevelManager.Instance.IsInLoadOperation && (!LateJoinManager.Instance.IsValid() || !LateJoinManager.Instance.IsLateSpawning);
		CrashReporter.AddContextProvider(AddCrashReportContext);
		NetworkHelper.TriggerFirewallPrompt();
		NetworkCheck.StartOnlineCheck(delegate
		{
			CrashReporter.UpdateContext();
		});
		EosHelper.Initialize(EosProductId, EosSandboxId, EosDeploymentId, EosClientId, EosClientSecret);
		ByteBufferWriterCache.WarmUp();
		ByteBufferReaderCache.WarmUp();
		DlcHelper.CheckInstalledDlcs();
		ModManager.Setup();
		_gcListener = new GcTimingListener();
		_gcListener.OnGcTiming += delegate(GcTimingListener.GcTiming t)
		{
			double num = t.DurationSeconds * 1000.0;
			if (num > 16.0)
			{
				Log.Always($"GC (gen {t.Generation}) took {num:F3}ms (index {t.Index})", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\game\\GameEntry.cs", 273);
			}
		};
		SettingsManager.Setup(GetWindow());
		SettingsManager.LoadSettings(applySettings: true, delegate(SettingsFile settings, SettingsFileType settingsFileType)
		{
			Log.Always($"Settings file loaded with type: {settingsFileType}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\game\\GameEntry.cs", 349);
			IsFirstLaunch = settingsFileType == SettingsFileType.CreatedSettings;
			SavegameManager.IsInMemoryOnly = BenchmarkMode.IsRequested();
			SetupSavegame();
		});
	}

	private void SetupSavegame()
	{
		MobileDiagnostics.Mark("SetupSavegame");
		SavegameManager.Setup(Helper.GetSavegameName(), delegate(SaveDataLoadResult result, Savegame savegame)
		{
			MobileDiagnostics.Mark($"Savegame callback result={result}");
			if (result != SaveDataLoadResult.Success && result != SaveDataLoadResult.DataDoesNotExist)
			{
				Log.Error($"Failed to load savegame: {result}", null, "C:\\Dev\\pratfall\\Project\\scripts\\game\\GameEntry.cs", 371);
			}
			Scenes.LoadAndAddScene(this, GetNextScenePath());
		});
	}

	private static string GetNextScenePath()
	{
		if (!ShaderPreloader.NeedsPrecompile())
		{
			return "res://scenes/core/game_controller.tscn";
		}
		return "res://scenes/shader_compiler.tscn";
	}

	private static void AddCrashReportContext(Dictionary<string, object> context)
	{
		context["ModsCount"] = ModManager.EnabledModCount;
	}

	private static bool ShouldPrintException(Exception exception)
	{
		if (Game.IsShuttingDown || !BuildHelper.IsValid())
		{
			return false;
		}
		if (ModManager.IsLoading || ModManager.EnabledModCount > 0)
		{
			return false;
		}
		if (exception is OperationCanceledException || exception is ObjectDisposedException)
		{
			return false;
		}
		if (exception is HttpRequestException || exception is SocketException)
		{
			return false;
		}
		if (exception is TimeoutException)
		{
			return false;
		}
		if (exception is DllNotFoundException)
		{
			return false;
		}
		if (exception is ArgumentOutOfRangeException)
		{
			string? stackTrace = exception.StackTrace;
			if (stackTrace != null && stackTrace.Contains("StartNoGCRegion"))
			{
				return false;
			}
		}
		if (exception is IOException ioException && ioException.Message.Contains("Unable to read data from the transport connection: "))
		{
			return false;
		}
		if (exception is WebSocketException webSocketException && webSocketException.Message.Contains("The WebSocket is in an invalid state ('Aborted') for this operation"))
		{
			return false;
		}
		return true;
	}

	private bool _wasMasterMutedBeforePause;
	private bool _isPausedByOs;

	public override void _Notification(int what)
	{
		base._Notification(what);
		switch ((long)what)
		{
		case NotificationApplicationPaused:
			if (!_isPausedByOs)
			{
				_isPausedByOs = true;
				if (TouchControlsController.Instance.IsValid())
				{
					TouchControlsController.Instance.ReleaseAll();
				}
				int masterBus = AudioServer.GetBusIndex("Master");
				if (masterBus >= 0)
				{
					_wasMasterMutedBeforePause = AudioServer.IsBusMute(masterBus);
					AudioServer.SetBusMute(masterBus, true);
				}
				SettingsManager.Shutdown();
			}
			break;
		case NotificationApplicationResumed:
			if (_isPausedByOs)
			{
				_isPausedByOs = false;
				int masterBus = AudioServer.GetBusIndex("Master");
				if (masterBus >= 0)
				{
					AudioServer.SetBusMute(masterBus, _wasMasterMutedBeforePause);
				}
			}
			break;
		case Node.NotificationWMGoBackRequest:
			if (InputMap.HasAction("_toggle_pause_menu"))
			{
				InputEventAction pauseDown = new InputEventAction
				{
					Action = "_toggle_pause_menu",
					Pressed = true,
					Strength = 1f
				};
				InputEventAction pauseUp = new InputEventAction
				{
					Action = "_toggle_pause_menu",
					Pressed = false,
					Strength = 0f
				};
				Input.ParseInputEvent(pauseDown);
				Callable.From(() => Input.ParseInputEvent(pauseUp)).CallDeferred();
			}
			break;
		}
	}
}
