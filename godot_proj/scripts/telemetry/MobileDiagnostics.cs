using System;
using System.Threading.Tasks;
using Godot;

/// <summary>Persistent startup and error log for mobile builds.</summary>
public static class MobileDiagnostics
{
	private static readonly object Sync = new object();
	private static FileAccess _file;
	private static bool _started;

	public static void Start()
	{
		if (_started || (!OS.HasFeature("ios") && !OS.HasFeature("android")))
		{
			return;
		}
		_started = true;

		try
		{
			string logPath = ProjectSettings.GlobalizePath("user://logs/pratfall-mobile.log");
			DirAccess.MakeDirRecursiveAbsolute(logPath.GetBaseDir());
			_file = FileAccess.Open(logPath, FileAccess.ModeFlags.Write);
			if (_file == null)
			{
				GD.PrintErr($"[mobile-diagnostics] Cannot open log: {logPath} ({FileAccess.GetOpenError()})");
				return;
			}

			Log.Mirror += WriteLine;
			AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
			TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;
			WriteLine($"[mobile-diagnostics] START utc={DateTime.UtcNow:O}");
			WriteLine($"[mobile-diagnostics] OS={OS.GetName()} features=ios:{OS.HasFeature("ios")},android:{OS.HasFeature("android")}");
			WriteLine($"[mobile-diagnostics] Engine={Engine.GetVersionInfo()}");
			WriteLine($"[mobile-diagnostics] UserData={OS.GetUserDataDir()}");
		}
		catch (Exception exception)
		{
			GD.PrintErr($"[mobile-diagnostics] Failed to start: {exception}");
		}
	}

	public static void Mark(string stage)
	{
		WriteLine($"[mobile-diagnostics] STAGE {stage} utc={DateTime.UtcNow:O}");
	}

	private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs args)
	{
		WriteLine($"[mobile-diagnostics] UNHANDLED terminating={args.IsTerminating} exception={args.ExceptionObject}");
	}

	private static void OnUnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs args)
	{
		WriteLine($"[mobile-diagnostics] UNOBSERVED_TASK exception={args.Exception}");
	}

	private static void WriteLine(string line)
	{
		lock (Sync)
		{
			if (_file == null)
			{
				return;
			}
			try
			{
				_file.StoreLine(line);
				_file.Flush();
			}
			catch
			{
				// Logging must not interrupt startup or shutdown.
			}
		}
	}
}
