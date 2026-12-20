using System;
using Godot;

public static class SmokeTest
{
	private static bool _started;

	private static FileAccess _logFile;

	public static bool IsRequested => SystemArguments.HasFlag("--qh-smoke-test");

	public static void StartLogFile()
	{
		if (_logFile != null || !IsRequested)
		{
			return;
		}
		string path = SystemArguments.GetArgFor("--qh-session-log");
		if (string.IsNullOrEmpty(path))
		{
			return;
		}
		DirAccess.MakeDirRecursiveAbsolute(path.GetBaseDir());
		_logFile = FileAccess.Open(path, FileAccess.ModeFlags.Write);
		if (_logFile == null)
		{
			return;
		}
		Log.Mirror = (Action<string>)Delegate.Combine(Log.Mirror, (Action<string>)delegate(string line)
		{
			lock (_logFile)
			{
				_logFile.StoreLine(line);
				_logFile.Flush();
			}
		});
	}

	public static bool OnMainMenuShown()
	{
		if (_started || !IsRequested)
		{
			return false;
		}
		_started = true;
		Log.Always("[smoke] main menu reached, version " + Game.Version.GetVersion(), Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\game\\SmokeTest.cs", 44);
		WaitJob.Create(delegate
		{
			Log.Always("[smoke] quitting", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\game\\SmokeTest.cs", 47);
			Game.Quit();
		}, 3.0);
		return true;
	}
}
