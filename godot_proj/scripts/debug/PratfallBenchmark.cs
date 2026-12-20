using System.Globalization;
using Godot;

public static class PratfallBenchmark
{
	public const int DefaultSeed = 1234;

	public static int? GetSeedOverride()
	{
		bool isBenchmark = BenchmarkMode.IsRequested();
		if (!isBenchmark && !OS.IsDebugBuild())
		{
			return null;
		}
		string value = BenchmarkMode.GetArg("--qh-seed");
		if (value != null && int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var seed))
		{
			return seed;
		}
		if (!isBenchmark)
		{
			return null;
		}
		return 1234;
	}
}
