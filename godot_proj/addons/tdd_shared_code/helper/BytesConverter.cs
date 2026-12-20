using System;
using System.Globalization;

public static class BytesConverter
{
	private static readonly string[] Units = new string[7] { "B", "KB", "MB", "GB", "TB", "PB", "EB" };

	private const double Step = 1024.0;

	public static string BytesToHuman(long bytes, int decimals = 2)
	{
		if (bytes == 0L)
		{
			return "0 B";
		}
		bool isNegative = bytes < 0;
		double value = Math.Abs((double)bytes);
		int unitIndex = 0;
		while (value >= 1024.0 && unitIndex < Units.Length - 1)
		{
			value /= 1024.0;
			unitIndex++;
		}
		int usedDecimals = ((unitIndex != 0) ? Math.Max(0, decimals) : 0);
		string formatted = Math.Round(value, usedDecimals).ToString((usedDecimals == 0) ? "0" : "0.##", CultureInfo.InvariantCulture);
		return (isNegative ? "-" : "") + formatted + " " + Units[unitIndex];
	}

	public static double ConvertBytesToKb(long bytes)
	{
		return (double)bytes / 1024.0;
	}

	public static double ConvertBytesToMb(long bytes)
	{
		return (double)bytes / 1048576.0;
	}

	public static double ConvertBytesToGb(long bytes)
	{
		return (double)bytes / 1073741824.0;
	}

	public static double ConvertBytesToTb(long bytes)
	{
		return (double)bytes / 1099511627776.0;
	}

	public static double ConvertBytesToPb(long bytes)
	{
		return (double)bytes / 1125899906842624.0;
	}
}
