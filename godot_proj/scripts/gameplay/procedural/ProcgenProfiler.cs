using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Threading;

public static class ProcgenProfiler
{
	public enum Stage
	{
		VoxelInit,
		EntityInit,
		MeshBuild,
		MeshThread,
		FieldUpdate,
		BudgetMain,
		MeshFill,
		EntitySpawn,
		InstanceAdd,
		MeshUpload,
		Count
	}

	public static bool Enabled;

	private static readonly long[] Ticks = new long[10];

	private static readonly long[] Calls = new long[10];

	private static readonly Dictionary<string, (int Count, long Ticks)> SceneTicks = new Dictionary<string, (int, long)>();

	public static long Begin()
	{
		return Stopwatch.GetTimestamp();
	}

	public static void End(Stage stage, long start)
	{
		if (Enabled)
		{
			Interlocked.Add(ref Ticks[(int)stage], Stopwatch.GetTimestamp() - start);
			Interlocked.Increment(ref Calls[(int)stage]);
		}
	}

	public static double GetTotalMs(Stage stage)
	{
		return (double)Interlocked.Read(in Ticks[(int)stage]) * 1000.0 / (double)Stopwatch.Frequency;
	}

	public static long GetCalls(Stage stage)
	{
		return Interlocked.Read(in Calls[(int)stage]);
	}

	public static void EndEntity(string scene, long start)
	{
		if (Enabled)
		{
			long ticks = Stopwatch.GetTimestamp() - start;
			Interlocked.Add(ref Ticks[7], ticks);
			Interlocked.Increment(ref Calls[7]);
			SceneTicks.TryGetValue(scene ?? "", out (int, long) entry);
			SceneTicks[scene ?? ""] = (entry.Item1 + 1, entry.Item2 + ticks);
		}
	}

	public static string TakeSceneReport(int top)
	{
		List<(string, int, long)> list = new List<(string, int, long)>();
		foreach (KeyValuePair<string, (int, long)> pair in SceneTicks)
		{
			list.Add((pair.Key, pair.Value.Item1, pair.Value.Item2));
		}
		SceneTicks.Clear();
		list.Sort(((string Scene, int Count, long Ticks) a, (string Scene, int Count, long Ticks) b) => b.Ticks.CompareTo(a.Ticks));
		StringBuilder sb = new StringBuilder();
		for (int i = 0; i < list.Count && i < top; i++)
		{
			(string, int, long) e = list[i];
			string name = e.Item1.Substring(e.Item1.LastIndexOf('/') + 1);
			StringBuilder stringBuilder = sb;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(5, 3, stringBuilder);
			handler.AppendLiteral(" ");
			handler.AppendFormatted(name);
			handler.AppendLiteral(" ");
			handler.AppendFormatted(e.Item2);
			handler.AppendLiteral("x");
			handler.AppendFormatted(((double)e.Item3 * 1000.0 / (double)Stopwatch.Frequency / (double)e.Item2).ToString("F2", CultureInfo.InvariantCulture));
			handler.AppendLiteral("ms");
			stringBuilder.Append(ref handler);
		}
		return sb.ToString();
	}
}
