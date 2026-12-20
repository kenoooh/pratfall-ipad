using Godot;

[Tool]
[GlobalClass]
public partial class NoiseNodeResource_Lerp : NoiseNodeResource_TwoInputOneOutput
{
	[Export(PropertyHint.None, "")]
	public float LerpFrom = 50f;

	[Export(PropertyHint.None, "")]
	public float LerpTo = 60f;

	public NoiseNodeResource_Lerp()
	{
		base.TypeName = "Lerp";
	}

	public override (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		var (a, matA) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, 0f);
		var (b, matB) = GetValue3DOfInputIndex(noiseGraph, 1, x, y, z, 0f);
		if (!(0f - y < LerpFrom))
		{
			if (!(0f - y > LerpTo))
			{
				return (Mathf.Lerp(a, b, (y - LerpFrom) / (LerpTo - LerpFrom)), matA);
			}
			return (b, matB);
		}
		return (a, matA);
	}

	public override (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		(float, float) value3DOfInputIndex = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, yBiomeOffset);
		float a = value3DOfInputIndex.Item1;
		float matA = value3DOfInputIndex.Item2;
		(float, float) value3DOfInputIndex2 = GetValue3DOfInputIndex(noiseGraph, 1, x, y, z, yBiomeOffset);
		float b = value3DOfInputIndex2.Item1;
		float matB = value3DOfInputIndex2.Item2;
		float t = (0f - y - LerpFrom) / (LerpTo - LerpFrom);
		if (!(0f - y < LerpFrom))
		{
			if (!(0f - y > LerpTo))
			{
				return (Mathf.Lerp(a, b, t), matA);
			}
			return (b, matB);
		}
		return (a, matA);
	}
}
