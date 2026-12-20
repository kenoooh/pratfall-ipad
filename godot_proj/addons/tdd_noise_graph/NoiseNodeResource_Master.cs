using Godot;

[Tool]
[GlobalClass]
public partial class NoiseNodeResource_Master : NoiseNodeResource
{
	[Export(PropertyHint.None, "")]
	public bool SmoothValue = true;

	protected override int GetInputCount()
	{
		return 1;
	}

	public NoiseNodeResource_Master()
	{
		base.TypeName = "Master";
	}

	public override (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		float mat;
		float a;
		(a, mat) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, 0f);
		if (SmoothValue)
		{
			a = Mathf.Clamp(a, -1f, 1f);
			a = (a + 1f) * 0.5f;
			a = Mathf.SmoothStep(0.1f, 0.9f, a);
			a -= 0.5f;
		}
		return (a, mat);
	}

	public override (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		float mat;
		float a;
		(a, mat) = GetValue3DOfInputIndex(noiseGraph, 0, x, y, z, yBiomeOffset);
		if (SmoothValue)
		{
			a *= -1f;
			a = Mathf.Clamp(a, -1f, 1f);
			a = (a + 1f) * 0.5f;
			a = Mathf.SmoothStep(0.1f, 0.9f, a);
			a -= 0.5f;
		}
		return (a, mat);
	}

	public override void SetupGraphNode(GraphNode node, GraphEdit graph, NoiseGraphResource noiseGraph, int seed)
	{
		base.SetupGraphNode(node, graph, noiseGraph, seed);
		node.SetSlot(0, enableLeftPort: true, 0, Colors.White, enableRightPort: false, 0, Colors.White);
		AddPinSpacer(node);
		AddTextureSampled(node, graph, noiseGraph, seed);
	}
}
