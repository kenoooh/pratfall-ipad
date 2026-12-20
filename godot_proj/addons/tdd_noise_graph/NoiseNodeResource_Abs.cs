using Godot;

[Tool]
[GlobalClass]
public partial class NoiseNodeResource_Abs : NoiseNodeResource_OneInputOneOutput
{
	public NoiseNodeResource_Abs()
	{
		base.TypeName = "Abs";
	}

	public override (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		var (value, mat) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, 0f);
		return (Mathf.Abs(value), mat);
	}

	public override (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		var (value, mat) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, yBiomeOffset);
		return (Mathf.Abs(value), mat);
	}
}
