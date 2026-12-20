#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using Godot;

public static class LifecycleHelper
{
	public static bool BlockAllNotifications;

	public static bool ProfileEnabled;

	public static readonly Dictionary<string, (int Count, long Ticks)> Profile = new Dictionary<string, (int, long)>();

	public static long NotificationCount;

	public static void ProcessNotification(ILifecycleHandler handler, Node node, int what)
	{
		if (BlockAllNotifications)
		{
			return;
		}
		NotificationCount++;
		long profileStart = (ProfileEnabled ? Stopwatch.GetTimestamp() : 0);
		try
		{
			switch (what)
			{
			case 10:
				if (handler is IComponent component)
				{
					component.RegisterComponent();
				}
				handler.OnEnterTree();
				break;
			case 13:
				LifecycleManager.Instance.Register(handler);
				handler.OnReady();
				break;
			case 11:
				handler.OnExitTree();
				break;
			case 1:
				handler.OnDestroy();
				break;
			}
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
		if (ProfileEnabled && (what == 10 || what == 13))
		{
			Record(handler.GetType().Name + ((what == 13) ? ".Ready" : ".Enter"), profileStart);
		}
	}

	public static void Record(string key, long start)
	{
		long ticks = Stopwatch.GetTimestamp() - start;
		Profile.TryGetValue(key, out (int, long) entry);
		Profile[key] = (entry.Item1 + 1, entry.Item2 + ticks);
	}

	public static string TakeProfileReport(int top)
	{
		if (!ProfileEnabled)
		{
			return "";
		}
		List<(string, int, long)> list = new List<(string, int, long)>();
		foreach (KeyValuePair<string, (int, long)> pair in Profile)
		{
			list.Add((pair.Key, pair.Value.Item1, pair.Value.Item2));
		}
		Profile.Clear();
		list.Sort(((string Key, int Count, long Ticks) a, (string Key, int Count, long Ticks) b) => b.Ticks.CompareTo(a.Ticks));
		StringBuilder sb = new StringBuilder();
		for (int i = 0; i < list.Count && i < top; i++)
		{
			(string, int, long) e = list[i];
			double ms = (double)e.Item3 * 1000.0 / (double)Stopwatch.Frequency;
			StringBuilder stringBuilder = sb;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(6, 4, stringBuilder);
			handler.AppendLiteral(" ");
			handler.AppendFormatted(e.Item1);
			handler.AppendLiteral(" ");
			handler.AppendFormatted(e.Item2);
			handler.AppendLiteral("x");
			handler.AppendFormatted((ms / (double)e.Item2).ToString("F3", CultureInfo.InvariantCulture));
			handler.AppendLiteral("=");
			handler.AppendFormatted(ms.ToString("F0", CultureInfo.InvariantCulture));
			handler.AppendLiteral("ms");
			stringBuilder.Append(ref handler);
		}
		return sb.ToString();
	}
}
