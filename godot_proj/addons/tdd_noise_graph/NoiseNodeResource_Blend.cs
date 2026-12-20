using Godot;

[Tool]
[GlobalClass]
public partial class NoiseNodeResource_Blend : NoiseNodeResource_TwoInputOneOutput
{
	public NoiseNodeResource_Blend()
	{
		base.TypeName = "Blend";
	}

	public override (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		var (a, matA) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, 0f);
		var (b, matB) = GetValue3DOfInputIndex(noiseGraph, 1, x, y, z, 0f);
		if (a > 0f && b <= 0f)
		{
			return (a, matA);
		}
		if (b > 0f && a <= 0f)
		{
			return (b, matB);
		}
		return ((a + b) / 2f, matA);
	}

	public override (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		var (a, matA) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, yBiomeOffset);
		var (b, matB) = GetValue3DOfInputIndex(noiseGraph, 1, x, y, z, yBiomeOffset);
		if (a > 0f && b <= 0f)
		{
			return (a, matA);
		}
		if (b > 0f && a <= 0f)
		{
			return (b, matB);
		}
		return ((a + b) / 2f, matA);
	}
}
