using Godot;

[Tool]
[GlobalClass]
public partial class NoiseNodeResource_Select : NoiseNodeResource_TwoInputOneOutput
{
	[Export(PropertyHint.None, "")]
	public float SelectMultiplier = 1f;

	[Export(PropertyHint.None, "")]
	public float NotSelectValue;

	[Export(PropertyHint.None, "")]
	public float MinThreshold;

	public NoiseNodeResource_Select()
	{
		base.TypeName = "Select";
	}

	private float ApplyOperation(float a, float b)
	{
		if (b > MinThreshold)
		{
			return a * SelectMultiplier;
		}
		return NotSelectValue;
	}

	public override (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		(float, float) value3DOfInputIndex = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, 0f);
		float a = value3DOfInputIndex.Item1;
		float matA = value3DOfInputIndex.Item2;
		float b = GetValue3DOfInputIndex(noiseGraph, 1, x, y, z, 0f).Item1;
		return (ApplyOperation(a, b), matA);
	}

	public override (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		(float, float) value3DOfInputIndex = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, yBiomeOffset);
		float a = value3DOfInputIndex.Item1;
		float matA = value3DOfInputIndex.Item2;
		float b = GetValue3DOfInputIndex(noiseGraph, 1, x, y, z, yBiomeOffset).Item1;
		return (ApplyOperation(a, b), matA);
	}
}
