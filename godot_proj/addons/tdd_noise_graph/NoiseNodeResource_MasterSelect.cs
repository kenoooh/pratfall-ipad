using Godot;

[Tool]
[GlobalClass]
public partial class NoiseNodeResource_MasterSelect : NoiseNodeResource_Master
{
	[Export(PropertyHint.None, "")]
	public Vector2 ValidRange = new Vector2(0f, 1f);

	protected override int GetInputCount()
	{
		return 1;
	}

	public NoiseNodeResource_MasterSelect()
	{
		base.TypeName = "Master Select";
	}

	public override (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		(float, float) value3DOfInputIndex = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, 0f);
		float a = value3DOfInputIndex.Item1;
		float mat = value3DOfInputIndex.Item2;
		a = Mathf.Clamp(a, -1f, 1f);
		return (a, mat);
	}

	public override (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		(float, float) value3DOfInputIndex = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, yBiomeOffset);
		float a = value3DOfInputIndex.Item1;
		float mat = value3DOfInputIndex.Item2;
		a = Mathf.Clamp(a, -1f, 1f);
		return (a, mat);
	}

	public bool GetValue3DSelect(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		float value = GetValue3D(noiseGraph, x, y, z, yBiomeOffset).Item1;
		if (value >= ValidRange.X && value <= ValidRange.Y)
		{
			return true;
		}
		return false;
	}

	protected override Color GetColorForPosition(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		float value = GetValue3D(noiseGraph, x, y, z, 0f).Item1;
		if (value >= ValidRange.X && value <= ValidRange.Y)
		{
			return Colors.Red;
		}
		return Colors.Black.Lerp(Colors.White, value);
	}
}
