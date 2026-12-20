#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using Godot;

public static class Log
{
	public delegate bool PrintExceptionDelegate(Exception exception);

	public enum LogLevel
	{
		Info,
		Success,
		Warning,
		Error,
		Exception
	}

	public enum LogTimeMode
	{
		EngineTime,
		SystemTime,
		UtcTime
	}

	private const string DateFormat = "HH:mm:ss";

	private const string DateFormatMs = "HH:mm:ss:fff";

	public static LogTimeMode TimeMode = LogTimeMode.EngineTime;

	public static bool ShowFrameCount = false;

	public static bool CacheTimestampPerFrame = true;

	public static bool ShowMilliseconds = false;

	public static PrintExceptionDelegate ShouldPrintException;

	public static Action<string> Mirror;

	private static string _cachedTimestamp;

	private static int _currentFrameCount = -1;

	private static int _lastFrameCount = -1;

	private static string _machinePrefix = string.Empty;

	private static readonly ConcurrentDictionary<(string, int), string> PrefixCache = new ConcurrentDictionary<(string, int), string>();

	[ThreadStatic]
	private static bool _isHandlingFirstChanceException;

	public static void Setup()
	{
		AppDomain.CurrentDomain.FirstChanceException += OnException;
	}

	private static void OnException(object sender, FirstChanceExceptionEventArgs e)
	{
		if (_isHandlingFirstChanceException)
		{
			return;
		}
		_isHandlingFirstChanceException = true;
		try
		{
			if (ShouldPrintException == null || ShouldPrintException(e.Exception))
			{
				WriteToLog(e.Exception.ToString(), LogLevel.Exception, null, string.Empty, 0);
			}
		}
		finally
		{
			_isHandlingFirstChanceException = false;
		}
	}

	[Conditional("INCLUDE_LOGGING")]
	public static void Info(object message, string labelName = null, [CallerFilePath] string file = null, [CallerLineNumber] int line = 0)
	{
		WriteToLog(message?.ToString(), LogLevel.Info, labelName, file, line);
	}

	[Conditional("INCLUDE_LOGGING")]
	public static void Success(object message, string labelName = null, [CallerFilePath] string file = null, [CallerLineNumber] int line = 0)
	{
		WriteToLog(message?.ToString(), LogLevel.Success, labelName, file, line);
	}

	[Conditional("INCLUDE_LOGGING")]
	[Conditional("INCLUDE_WARN_LOGGING")]
	public static void Warn(object message, string labelName = null, [CallerFilePath] string file = null, [CallerLineNumber] int line = 0)
	{
		WriteToLog(message?.ToString(), LogLevel.Warning, labelName, file, line);
	}

	[Conditional("INCLUDE_LOGGING")]
	[Conditional("INCLUDE_ERROR_LOGGING")]
	public static void Error(object message, string labelName = null, [CallerFilePath] string file = null, [CallerLineNumber] int line = 0)
	{
		WriteToLog(message?.ToString(), LogLevel.Error, labelName, file, line);
	}

	[Conditional("INCLUDE_LOGGING")]
	[Conditional("INCLUDE_EXCEPTION_LOGGING")]
	public static void Exception(Exception exception, string labelName = null, [CallerFilePath] string file = null, [CallerLineNumber] int line = 0)
	{
		WriteToLog(exception?.ToString(), LogLevel.Exception, labelName, file, line);
	}

	public static void Always(object message, LogLevel logLevel = LogLevel.Info, string labelName = null, [CallerFilePath] string file = null, [CallerLineNumber] int line = 0)
	{
		WriteToLog(message?.ToString(), logLevel, labelName, file, line);
	}

	public static void SetCustomMachineName(string machineName, string machineColor)
	{
		if (string.IsNullOrEmpty(machineName))
		{
			_machinePrefix = string.Empty;
			return;
		}
		_machinePrefix = $"[color={machineColor}][{machineName}][/color]";
	}

	private static void WriteToLog(string message, LogLevel logLevel, string labelName, string file, int line)
	{
		string currentTime;
		try
		{
			_currentFrameCount = Engine.GetFramesDrawn();
			if (!CacheTimestampPerFrame || _currentFrameCount > _lastFrameCount)
			{
				currentTime = (_cachedTimestamp = GetTimestamp());
				_lastFrameCount = _currentFrameCount;
			}
			else
			{
				currentTime = _cachedTimestamp;
			}
		}
		catch
		{
			currentTime = string.Empty;
		}
		string callingClass = GetCachedPrefix(file, line);
		string finalMessage = (string.IsNullOrEmpty(labelName) ? $"{_machinePrefix}[{currentTime}][{logLevel}][{callingClass}] {message}" : $"{_machinePrefix}[{currentTime}][{logLevel}][{labelName}][{callingClass}] {message}");
		switch (logLevel)
		{
		case LogLevel.Info:
			GD.PrintRich(finalMessage);
			break;
		case LogLevel.Exception:
			if (CrashReporter.IsInitialized)
			{
				GD.PrintRich("[color=red]" + finalMessage + "[/color]");
				break;
			}
			GD.PrintErr(finalMessage);
			GD.PushError(message);
			break;
		case LogLevel.Error:
			if (CrashReporter.IsInitialized)
			{
				GD.PrintRich("[color=red]" + finalMessage + "[/color]");
				GD.PushError(message);
				CrashReporter.CaptureMessage(message);
			}
			else
			{
				GD.PrintErr(finalMessage);
				GD.PushError(message);
			}
			break;
		case LogLevel.Warning:
			GD.PrintRich("[color=yellow]" + finalMessage + "[/color]");
			GD.PushWarning(message);
			break;
		case LogLevel.Success:
			GD.PrintRich("[color=green]" + finalMessage + "[/color]");
			break;
		default:
			GD.PrintRich(finalMessage);
			break;
		}
		Mirror?.Invoke(finalMessage);
	}

	private static string GetTimestamp()
	{
		string timestamp = null;
		if (TimeMode == LogTimeMode.EngineTime)
		{
			timestamp = ((!ShowMilliseconds) ? TimeFormatHelper.FormatSeconds(Time.GetTicksMsec() / 1000) : TimeFormatHelper.FormatMilliseconds(Time.GetTicksMsec()));
		}
		if (TimeMode == LogTimeMode.SystemTime)
		{
			if (ShowMilliseconds)
			{
				return DateTime.Now.ToString("HH:mm:ss:fff");
			}
			timestamp = DateTime.Now.ToString("HH:mm:ss");
		}
		if (TimeMode == LogTimeMode.UtcTime)
		{
			timestamp = DateTime.UtcNow.ToString("HH:mm:ss");
		}
		if (ShowFrameCount && !string.IsNullOrEmpty(timestamp))
		{
			timestamp = $"{timestamp} F{_currentFrameCount}";
		}
		return timestamp;
	}

	private static string GetCachedPrefix(string file, int line)
	{
		return PrefixCache.GetOrAdd((file, line), delegate((string, int) key)
		{
			string value = SafeFileName(key.Item1);
			return $"{value}:{key.Item2}";
		});
	}

	private static string SafeFileName(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return string.Empty;
		}
		try
		{
			return Path.GetFileNameWithoutExtension(path);
		}
		catch
		{
			return path;
		}
	}
}
