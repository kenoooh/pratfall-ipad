#if IOS || ANDROID || NO_DESKTOP_PLUGIN
using System;
using System.Collections.Generic;

/// <summary>
/// Mobile builds do not ship the Sentry.Godot native plugin. Keep the shared API
/// available to game code while the local mobile diagnostics collect startup errors.
/// </summary>
public static class CrashReporter
{
	public static bool IsInitialized => false;
	public static bool IsEnabled { get; private set; } = true;

	public static void Initialize(bool force = false) { }
	public static void Shutdown() { }
	public static void SetEnabled(bool isEnabled) => IsEnabled = isEnabled;
	public static void SetUserId(string userId) { }
	public static void SetTag(string key, string value) { }
	public static void UpdateContext() { }
	public static void AddContextProvider(Action<Dictionary<string, object>> provider) { }
	public static void AddSkipReportFilter(Func<bool> filter) { }
	public static void CaptureMessage(string message) => MobileDiagnostics.Mark($"MESSAGE {message}");
	public static void CaptureException(Exception exception) => MobileDiagnostics.Mark($"EXCEPTION {exception}");
}
#endif
