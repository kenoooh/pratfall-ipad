using System;
using System.Globalization;

public static class BenchmarkMode
{
	public const string Flag = "--qh-benchmark";

	public const string TestName = "benchmark";

	public const string MenuSecondsArg = "--qh-benchmark-menu-seconds";

	public const bool IsCompiledIn = false;

	public static bool IsRequested()
	{
		return false;
	}

	private static string[] GetAllArgs()
	{
		return SystemArguments.All;
	}

	public static bool HasArg(string name)
	{
		return Array.IndexOf(GetAllArgs(), name) >= 0;
	}

	public static string GetArg(string name)
	{
		string[] args = GetAllArgs();
		for (int i = 0; i < args.Length - 1; i++)
		{
			if (args[i] == name)
			{
				return args[i + 1];
			}
		}
		return null;
	}

	public static float GetFloatArg(string name, float defaultValue)
	{
		string value = GetArg(name);
		if (value == null || !float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return defaultValue;
		}
		return result;
	}
}
