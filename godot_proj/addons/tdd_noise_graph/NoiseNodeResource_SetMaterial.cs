using Godot;

[Tool]
[GlobalClass]
public partial class NoiseNodeResource_SetMaterial : NoiseNodeResource_TwoInputOneOutput
{
	[Export(PropertyHint.None, "")]
	public float Material;

	[Export(PropertyHint.None, "")]
	public float MinThreshold;

	public NoiseNodeResource_SetMaterial()
	{
		base.TypeName = "Set Material";
	}

	private (float, float) ApplyOperation(float a, float matA, float b, float matB)
	{
		if (b >= MinThreshold)
		{
			return (a, Material);
		}
		return (a, matA);
	}

	public override (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		var (a, matA) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, 0f);
		var (b, matB) = GetValue3DOfInputIndex(noiseGraph, 1, x, y, z, 0f);
		return ApplyOperation(a, matA, b, matB);
	}

	public override (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		var (a, matA) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, yBiomeOffset);
		var (b, matB) = GetValue3DOfInputIndex(noiseGraph, 1, x, y, z, yBiomeOffset);
		return ApplyOperation(a, matA, b, matB);
	}
}
