using Godot;

[Tool]
[GlobalClass]
public partial class NoiseNodeResource_Floor : NoiseNodeResource
{
	[Export(PropertyHint.None, "")]
	public Vector2 Range;

	[Export(PropertyHint.None, "")]
	public float InsideRangeValue = 1f;

	[Export(PropertyHint.None, "")]
	public float OutsideRangeValue = -1f;

	public NoiseNodeResource_Floor()
	{
		base.TypeName = "Floor";
	}

	public override (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		return (0f, 0f);
	}

	public override (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		y = 0f - y - yBiomeOffset;
		if (y >= Range.X && y <= Range.Y)
		{
			return (InsideRangeValue, 0f);
		}
		return (OutsideRangeValue, 0f);
	}

	public override void SetupGraphNode(GraphNode node, GraphEdit graph, NoiseGraphResource noiseGraph, int seed)
	{
		base.SetupGraphNode(node, graph, noiseGraph, seed);
		node.SetSlot(0, enableLeftPort: false, 0, Colors.White, enableRightPort: true, 0, Colors.White);
		AddTextureSampled(node, graph, noiseGraph, seed);
	}
}
