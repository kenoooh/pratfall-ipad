#define QH_CRASH_REPORTER_ENABLED
using System;
using System.IO;
using Godot;

public static class BuildHelper
{
	public static bool IsValid()
	{
		try
		{
			return !Godot.FileAccess.FileExists(Path.GetDirectoryName(OS.GetExecutablePath()) + "/SteamOverlay64.dll");
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
			return true;
		}
	}
}
