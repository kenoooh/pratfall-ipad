#if !IOS && !ANDROID && !NO_DESKTOP_PLUGIN
#define INCLUDE_LOGGING
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Godot;
using Sentry;
using Sentry.Godot;
using Sentry.Protocol;

public static class CrashReporter
{
	private static readonly Dictionary<string, string> Tags = new Dictionary<string, string>();

	private static readonly List<Action<Dictionary<string, object>>> ContextProviders = new List<Action<Dictionary<string, object>>>();

	private static readonly List<Func<bool>> SkipReportFilters = new List<Func<bool>>();

	private static readonly string[] IgnoredErrors = new string[24]
	{
		"Parameter \"t\" is null", "Parameter \"tex\" is null", "Parameter \"src_texture\" is null", "Parameter \"vertex_array\" is null", "The up vector can't be zero, look_at() failed", "Attempted to free invalid ID", "All attachments unused", "WASAPI: GetBufferSize error", "Storage buffer supplied (binding:", "Buffer argument is not a valid buffer of any type",
		"No loader found for resource: res:// (expected type: unknown)", "Failed loading resource:", "Can't load dependency:", "Cannot open file", "Can't open pack-referenced file", "Condition \"!texture.driver_id\" is true. Returning: RID()", "Failed to build Jolt Physics concave polygon shape with", "Attempting to use an uninitialized RID", "Condition \"ref_count <= 0\" is true. Continuing.", "Can't create buffer of size",
		"CreateResource failed with error", "Unable to connect to the remote server", "The remote party closed the WebSocket connection without completing the close handshake.", "The operation has timed out. at System.IO.Pipes.NamedPipeClientStream.ConnectInternal"
	};

	public static bool IsInitialized { get; private set; }

	public static bool IsEnabled { get; private set; } = true;

	public static void Initialize(bool force = false)
	{
		try
		{
			if (IsInitialized || (!force && ((!OS.HasFeature("windows") && !OS.HasFeature("linuxbsd") && !OS.HasFeature("macos")) || (OS.HasFeature("editor") && ProjectSettings.GetSetting(new string("sentry/options/skip_auto_init_on_editor_play")).AsBool()))))
			{
				return;
			}
			string dsn = ProjectSettings.GetSetting(new string("sentry/options/dsn")).AsString();
			Log.Always("Initializing Sentry", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\crash_reporter\\CrashReporter.cs", 80);
			Sentry.Godot.SentrySdk.Init(delegate(SentryGodotOptions options)
			{
				options.Dsn = dsn;
				options.SetBeforeSend(BeforeSend);
				options.Native.SetBeforeSend(BeforeSendNative);
				options.AddExceptionFilterForType<OperationCanceledException>();
				options.AddExceptionFilterForType<ObjectDisposedException>();
				options.AddExceptionFilterForType<TaskCanceledException>();
				options.AddExceptionFilterForType<HttpRequestException>();
				options.AddExceptionFilterForType<SocketException>();
				options.AddExceptionFilterForType<TimeoutException>();
				options.AddExceptionFilterForType<DllNotFoundException>();
				options.Debug = false;
			});
			IsInitialized = true;
			foreach (KeyValuePair<string, string> tag in Tags)
			{
				Sentry.Godot.SentrySdk.SetTag(tag.Key, tag.Value);
			}
		}
		catch
		{
		}
	}

	public static void Shutdown()
	{
		if (!IsInitialized)
		{
			return;
		}
		try
		{
			Sentry.Godot.SentrySdk.Close();
			IsInitialized = false;
		}
		catch
		{
		}
	}

	private static SentryEvent BeforeSend(SentryEvent sentryEvent, SentryHint sentryHint)
	{
		try
		{
			if (!IsEnabled || Game.IsShuttingDown || !BuildHelper.IsValid() || ShouldSkipReport())
			{
				return null;
			}
			string searchText = string.Empty;
			if (sentryEvent.Message != null)
			{
				searchText = sentryEvent.Message.Message;
			}
			if (sentryEvent.SentryExceptions != null)
			{
				foreach (SentryException exception in sentryEvent.SentryExceptions)
				{
					searchText += exception.Value;
				}
			}
			if (!string.IsNullOrEmpty(searchText))
			{
				string[] ignoredErrors = IgnoredErrors;
				foreach (string ignoredError in ignoredErrors)
				{
					if (searchText.Contains(ignoredError))
					{
						return null;
					}
				}
			}
		}
		catch
		{
		}
		return sentryEvent;
	}

	private static SentryNativeEvent BeforeSendNative(SentryNativeEvent sentryEvent)
	{
		try
		{
			if (!IsEnabled || Game.IsShuttingDown || !BuildHelper.IsValid() || ShouldSkipReport())
			{
				return null;
			}
			string searchText = string.Empty;
			if (sentryEvent.Message != null)
			{
				searchText = sentryEvent.Message;
			}
			for (int i = 0; i < sentryEvent.ExceptionCount; i++)
			{
				searchText += sentryEvent.GetExceptionValue(i);
			}
			if (!string.IsNullOrEmpty(searchText))
			{
				string[] ignoredErrors = IgnoredErrors;
				foreach (string ignoredError in ignoredErrors)
				{
					if (searchText.Contains(ignoredError))
					{
						return null;
					}
				}
			}
		}
		catch
		{
		}
		return sentryEvent;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Conditional("QH_CRASH_REPORTER_ENABLED")]
	public static void CaptureMessage(string message)
	{
		if (IsInitialized && IsEnabled)
		{
			Sentry.Godot.SentrySdk.CaptureMessage(message, SentryLevel.Error);
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Conditional("QH_CRASH_REPORTER_ENABLED")]
	public static void CaptureException(Exception exception)
	{
		Log.Error($"Captured exception: {exception}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\crash_reporter\\CrashReporter.cs", 233);
		if (IsInitialized && IsEnabled)
		{
			Sentry.Godot.SentrySdk.CaptureException(exception);
		}
	}

	public static void SetEnabled(bool isEnabled)
	{
		IsEnabled = isEnabled;
	}

	public static void SetUserId(string userId)
	{
		Log.Always("Setting Sentry user id to: " + userId, Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\crash_reporter\\CrashReporter.cs", 249);
		try
		{
			Sentry.Godot.SentrySdk.ConfigureScope(delegate(Scope scope)
			{
				scope.User = new SentryUser
				{
					Id = "QH-" + userId
				};
			});
		}
		catch
		{
		}
	}

	public static void SetTag(string key, string value)
	{
		try
		{
			Tags[key] = value;
			if (IsInitialized)
			{
				Sentry.Godot.SentrySdk.SetTag(key, value);
			}
		}
		catch
		{
		}
	}

	public static void UpdateContext()
	{
		if (!IsInitialized)
		{
			return;
		}
		try
		{
			Dictionary<string, object> context = new Dictionary<string, object>();
			foreach (Action<Dictionary<string, object>> contextProvider in ContextProviders)
			{
				contextProvider(context);
			}
			Sentry.Godot.SentrySdk.ConfigureScope(delegate(Scope scope)
			{
				scope.Contexts["quad_head"] = context;
			});
		}
		catch
		{
		}
	}

	public static void AddContextProvider(Action<Dictionary<string, object>> provider)
	{
		if (provider != null && !ContextProviders.Contains(provider))
		{
			ContextProviders.Add(provider);
		}
	}

	public static void AddSkipReportFilter(Func<bool> filter)
	{
		if (filter != null && !SkipReportFilters.Contains(filter))
		{
			SkipReportFilters.Add(filter);
		}
	}

	private static bool ShouldSkipReport()
	{
		foreach (Func<bool> skipReportFilter in SkipReportFilters)
		{
			if (skipReportFilter())
			{
				return true;
			}
		}
		return false;
	}
}
#endif
