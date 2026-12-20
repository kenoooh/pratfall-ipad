using Godot;
using Godot.Collections;

public static class SquirrelNoise5
{
	private const uint BIT_NOISE1 = 3534228031u;

	private const uint BIT_NOISE2 = 2827284887u;

	private const uint BIT_NOISE3 = 1819504459u;

	private const uint BIT_NOISE4 = 3080665787u;

	private const uint BIT_NOISE5 = 458671349u;

	private const int PRIME1 = 198491317;

	private const int PRIME2 = 6542989;

	private const int PRIME3 = 357239;

	private const double ONE_OVER_MAX_UINT = 2.3283064370807974E-10;

	private const double ONE_OVER_MAX_INT = 4.656612875245797E-10;

	private static int CurrentPosition;

	private static uint Seed;

	public static void SetSeed(uint seed)
	{
		Seed = seed;
	}

	public static int NextInt(int min, int max, uint seed)
	{
		return (int)(Get1DNoiseZeroToOne((int)seed) * (float)(max - min) + (float)min);
	}

	public static int NextInt(int min, int max)
	{
		return (int)(Get1DNoiseZeroToOne(CurrentPosition++, Seed) * (float)(max - min) + (float)min);
	}

	public static double NextDouble(double min, double max)
	{
		return (double)Get1DNoiseZeroToOne(CurrentPosition++, Seed) * (max - min) + min;
	}

	public static T GetRandomEntry<T>(T[] array)
	{
		int randomIndex = NextInt(0, array.Length);
		return array[randomIndex];
	}

	public static T GetRandomEntry<[MustBeVariant] T>(Array<T> array) where T : class
	{
		int randomIndex = NextInt(0, array.Count);
		return array[randomIndex];
	}

	public static GameplayTag GetRandomEntry(Array<GameplayTag> array)
	{
		int randomIndex = NextInt(0, array.Count);
		return array[randomIndex];
	}

	public static T GetRandomEntry<[MustBeVariant] T>(uint seed, Array<T> array) where T : struct
	{
		int randomIndex = NextInt(0, array.Count, seed);
		return array[randomIndex];
	}

	public static uint Get1DNoiseUint(int position, uint seed = 0u)
	{
		return SquirrelNoise(position, seed);
	}

	public static uint Get2DNoiseUint(int x, int y, uint seed = 0u)
	{
		return SquirrelNoise(x + 198491317 * y, seed);
	}

	public static uint Get3DNoiseUint(int x, int y, int z, uint seed = 0u)
	{
		return SquirrelNoise(x + 198491317 * y + 6542989 * z, seed);
	}

	public static uint Get4DNoiseUint(int x, int y, int z, int t, uint seed = 0u)
	{
		return SquirrelNoise(x + 198491317 * y + 6542989 * z + 357239 * t, seed);
	}

	public static float Get1DNoiseZeroToOne(int position, uint seed = 0u)
	{
		return (float)((double)Get1DNoiseUint(position, seed) * 2.3283064370807974E-10);
	}

	public static float Get2DNoiseZeroToOne(int x, int y, uint seed = 0u)
	{
		return (float)((double)Get2DNoiseUint(x, y, seed) * 2.3283064370807974E-10);
	}

	public static float Get3DNoiseZeroToOne(int x, int y, int z, uint seed = 0u)
	{
		return (float)((double)Get3DNoiseUint(x, y, z, seed) * 2.3283064370807974E-10);
	}

	public static float Get4DNoiseZeroToOne(int x, int y, int z, int t, uint seed = 0u)
	{
		return (float)((double)Get4DNoiseUint(x, y, z, t, seed) * 2.3283064370807974E-10);
	}

	public static float Get1DNoiseNegOneToOne(int position, uint seed = 0u)
	{
		return (float)((double)(int)Get1DNoiseUint(position, seed) * 4.656612875245797E-10);
	}

	public static float Get2DNoiseNegOneToOne(int x, int y, uint seed = 0u)
	{
		return (float)((double)(int)Get2DNoiseUint(x, y, seed) * 4.656612875245797E-10);
	}

	public static float Get3DNoiseNegOneToOne(int x, int y, int z, uint seed = 0u)
	{
		return (float)((double)(int)Get3DNoiseUint(x, y, z, seed) * 4.656612875245797E-10);
	}

	public static float Get4DNoiseNegOneToOne(int x, int y, int z, int t, uint seed = 0u)
	{
		return (float)((double)(int)Get4DNoiseUint(x, y, z, t, seed) * 4.656612875245797E-10);
	}

	private static uint SquirrelNoise(int position, uint seed)
	{
		int num = position * -760739265 + (int)seed;
		int num2 = (num ^ (num >>> 9)) + -1467682409;
		int num3 = (num2 ^ (num2 >>> 11)) * 1819504459;
		int num4 = (num3 ^ (num3 >>> 13)) + -1214301509;
		int num5 = (num4 ^ (num4 >>> 15)) * 458671349;
		return (uint)(num5 ^ (num5 >>> 17));
	}
}
