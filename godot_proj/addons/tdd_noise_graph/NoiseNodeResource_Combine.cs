using Godot;

[Tool]
[GlobalClass]
public partial class NoiseNodeResource_Combine : NoiseNodeResource_TwoInputOneOutput
{
	[Export(PropertyHint.None, "")]
	public NodeCombineOperation Operation;

	[Export(PropertyHint.None, "")]
	public NodeCombineMaterialOperation MaterialOperation = NodeCombineMaterialOperation.Higher;

	[Export(PropertyHint.None, "")]
	public float MultiplierA = 1f;

	[Export(PropertyHint.None, "")]
	public float MultiplierB = 1f;

	public NoiseNodeResource_Combine()
	{
		base.TypeName = "Combine";
	}

	private float ApplyOperation(float a, float b)
	{
		a *= MultiplierA;
		b *= MultiplierB;
		if (Operation == NodeCombineOperation.Add)
		{
			return a + b;
		}
		if (Operation == NodeCombineOperation.Subtract)
		{
			return a - b;
		}
		if (Operation == NodeCombineOperation.Multiply)
		{
			return a * b;
		}
		if (Operation == NodeCombineOperation.Min)
		{
			return Mathf.Min(a, b);
		}
		if (Operation == NodeCombineOperation.Max)
		{
			return Mathf.Max(a, b);
		}
		return 0f;
	}

	private float ApplyMaterialOperation(float a, float matA, float b, float matB)
	{
		if (MaterialOperation == NodeCombineMaterialOperation.A)
		{
			return matA;
		}
		if (MaterialOperation == NodeCombineMaterialOperation.B)
		{
			return matB;
		}
		if (MaterialOperation == NodeCombineMaterialOperation.Higher)
		{
			if (!(a > b))
			{
				return matB;
			}
			return matA;
		}
		if (MaterialOperation == NodeCombineMaterialOperation.Smaller)
		{
			if (!(a < b))
			{
				return matB;
			}
			return matA;
		}
		return 0f;
	}

	public override (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		var (a, matA) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, 0f);
		var (b, matB) = GetValue3DOfInputIndex(noiseGraph, 1, x, y, z, 0f);
		return (ApplyOperation(a, b), ApplyMaterialOperation(a, matA, b, matB));
	}

	public override (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		var (a, matA) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, yBiomeOffset);
		var (b, matB) = GetValue3DOfInputIndex(noiseGraph, 1, x, y, z, yBiomeOffset);
		return (ApplyOperation(a, b), ApplyMaterialOperation(a, matA, b, matB));
	}
}
