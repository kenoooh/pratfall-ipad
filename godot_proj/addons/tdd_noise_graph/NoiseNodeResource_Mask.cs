using Godot;

[Tool]
[GlobalClass]
public partial class NoiseNodeResource_Mask : NoiseNodeResource_OneInputOneOutput
{
	[Export(PropertyHint.None, "")]
	public float Min;

	[Export(PropertyHint.None, "")]
	public float Max = 1f;

	[Export(PropertyHint.None, "")]
	public float Value = 1f;

	public NoiseNodeResource_Mask()
	{
		base.TypeName = "Mask";
	}

	public override (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		var (value, mat) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, 0f);
		return ((value > Min && value < Max) ? Value : 0f, mat);
	}

	public override (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		var (value, mat) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, yBiomeOffset);
		return ((value > Min && value < Max) ? Value : 0f, mat);
	}
}
