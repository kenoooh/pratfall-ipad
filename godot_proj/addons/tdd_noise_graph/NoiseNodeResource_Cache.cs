using System.Threading;
using Godot;

[Tool]
[GlobalClass]
public partial class NoiseNodeResource_Cache : NoiseNodeResource_OneInputOneOutput
{
	private sealed class Entry
	{
		public float X = -10000f;

		public float Y = -10000f;

		public float Z = -10000f;

		public float Value;
	}

	private readonly ThreadLocal<Entry> _entry = new ThreadLocal<Entry>(() => new Entry());

	public NoiseNodeResource_Cache()
	{
		base.TypeName = "Cache";
	}

	public override (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		var (value, mat) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, 0f);
		return (value, mat);
	}

	public override (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		Entry entry = _entry.Value;
		if (x.ApproximatelyEqual(entry.X) && y.ApproximatelyEqual(entry.Y) && z.ApproximatelyEqual(entry.Z))
		{
			return (entry.Value, 0f);
		}
		(float, float) value3DOfInputIndex = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, yBiomeOffset);
		float value = value3DOfInputIndex.Item1;
		float mat = value3DOfInputIndex.Item2;
		entry.X = x;
		entry.Y = y;
		entry.Z = z;
		entry.Value = value;
		return (value, mat);
	}
}
