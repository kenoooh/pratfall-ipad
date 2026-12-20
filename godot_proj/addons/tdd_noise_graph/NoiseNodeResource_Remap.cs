using Godot;

[Tool]
[GlobalClass]
public partial class NoiseNodeResource_Remap : NoiseNodeResource_OneInputOneOutput
{
	[Export(PropertyHint.None, "")]
	public float FromMin;

	[Export(PropertyHint.None, "")]
	public float FromMax = 1f;

	[Export(PropertyHint.None, "")]
	public float ToMin;

	[Export(PropertyHint.None, "")]
	public float ToMax = 1f;

	public NoiseNodeResource_Remap()
	{
		base.TypeName = "Remap";
	}

	public override (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		var (value, mat) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, 0f);
		return (Mathf.Remap(value, FromMin, FromMax, ToMin, ToMax), mat);
	}

	public override (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		var (value, mat) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, yBiomeOffset);
		return (Mathf.Remap(value, FromMin, FromMax, ToMin, ToMax), mat);
	}
}
