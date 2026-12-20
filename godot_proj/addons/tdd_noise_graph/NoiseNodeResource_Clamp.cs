using Godot;

[Tool]
[GlobalClass]
public partial class NoiseNodeResource_Clamp : NoiseNodeResource_OneInputOneOutput
{
	[Export(PropertyHint.None, "")]
	public float Min;

	[Export(PropertyHint.None, "")]
	public float Max = 1f;

	public NoiseNodeResource_Clamp()
	{
		base.TypeName = "Clamp";
	}

	public override (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		var (value, mat) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, 0f);
		return (Mathf.Clamp(value, Min, Max), mat);
	}

	public override (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		var (value, mat) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, yBiomeOffset);
		return (Mathf.Clamp(value, Min, Max), mat);
	}
}
