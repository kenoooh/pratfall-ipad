using Godot;

[Tool]
[GlobalClass]
public partial class NoiseNodeResource_Noise : NoiseNodeResource
{
	[Export(PropertyHint.None, "")]
	public int SeedOffset;

	[Export(PropertyHint.None, "")]
	public Vector3 CoordMultiplier = new Vector3(1f, 1f, 1f);

	[Export(PropertyHint.None, "")]
	public bool EnableCoordCurve;

	[Export(PropertyHint.None, "")]
	public float InitialSlope = 4f;

	[Export(PropertyHint.None, "")]
	public float FinalSlope = 1f;

	[Export(PropertyHint.None, "")]
	public float SlopeBegin;

	[Export(PropertyHint.None, "")]
	public float SlopeEnd = 200f;

	[Export(PropertyHint.None, "")]
	public FastNoiseLite Noise;

	public NoiseNodeResource_Noise()
	{
		base.TypeName = "Noise";
		Noise = new FastNoiseLite();
	}

	protected override void InternalCacheWithSeed(NoiseGraphResource noiseGraph, int seed)
	{
		base.InternalCacheWithSeed(noiseGraph, seed);
		Noise.Seed = seed + SeedOffset;
	}

	public override (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		Vector3 multiplier = CoordMultiplier;
		return (Noise.GetNoise3D(x * multiplier.X, y * multiplier.Y, z * multiplier.Z), 0f);
	}

	public override (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		Vector3 multiplier = CoordMultiplier;
		if (EnableCoordCurve)
		{
			float x2 = SlopeBegin;
			float x3 = SlopeEnd;
			float k = InitialSlope;
			float oldY = 0f - y - yBiomeOffset;
			float u = (oldY - x2) / (x3 - x2);
			float nY = 0f;
			if (oldY < SlopeBegin)
			{
				nY = k * oldY;
			}
			else if (oldY < SlopeEnd)
			{
				nY = k * x2 + k * (oldY - x2) - (k - 1f) * (x3 - x2) * (u * u * u - 0.5f * u * u * u * u);
			}
			else
			{
				u = 1f;
				nY = k * x2 + k * (x3 - x2) - (k - 1f) * (x3 - x2) * (u * u * u - 0.5f * u * u * u * u) + (oldY - x3);
			}
			y = 0f - nY - yBiomeOffset;
			return (Noise.GetNoise3D(x * multiplier.X, y, z * multiplier.Z), 0f);
		}
		return (Noise.GetNoise3D(x * multiplier.X, y * multiplier.Y, z * multiplier.Z), 0f);
	}

	public override void SetupGraphNode(GraphNode node, GraphEdit graph, NoiseGraphResource noiseGraph, int seed)
	{
		base.SetupGraphNode(node, graph, noiseGraph, seed);
		node.SetSlot(0, enableLeftPort: false, 0, Colors.White, enableRightPort: true, 0, Colors.White);
		AddTextureSampled(node, graph, noiseGraph, seed);
	}
}
