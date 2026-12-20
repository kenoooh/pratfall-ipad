using Godot;

public struct Pcg32
{
	private ulong state;

	private readonly ulong increment;

	public Pcg32(ulong seed, ulong seq = 1442695040888963407uL)
	{
		state = 0uL;
		increment = (seq << 1) | 1;
		NextUInt();
		state += seed;
		NextUInt();
		NextUInt();
		NextUInt();
		NextUInt();
	}

	public uint NextUInt()
	{
		ulong oldState = state;
		state = oldState * 6364136223846793005L + increment;
		uint xorshifted = (uint)(((oldState >> 18) ^ oldState) >> 27);
		int rot = (int)(oldState >> 59);
		return (xorshifted >> rot) | (xorshifted << (-rot & 0x1F));
	}

	public ulong NextULong()
	{
		long num = NextUInt();
		ulong lo = NextUInt();
		return (ulong)(num << 32) | lo;
	}

	public int NextInt()
	{
		return (int)(NextUInt() & 0x7FFFFFFF);
	}

	public int Next(int min, int max)
	{
		if (min == max)
		{
			return min;
		}
		uint range = (uint)(max - min);
		return (int)(NextUInt() % range) + min;
	}

	public float Next(float min, float max, int resolution = 100)
	{
		if (Mathf.IsEqualApprox(min, max))
		{
			return min;
		}
		return (float)Next((int)(min * (float)resolution), (int)(max * (float)resolution)) / (float)resolution;
	}

	public float NextFloat()
	{
		return (float)(NextUInt() >> 8) * 5.9604645E-08f;
	}
}
