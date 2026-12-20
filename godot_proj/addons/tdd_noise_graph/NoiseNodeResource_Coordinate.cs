using Godot;

[Tool]
[GlobalClass]
public partial class NoiseNodeResource_Coordinate : NoiseNodeResource
{
	[Export(PropertyHint.None, "")]
	public bool CoordinateX { get; set; }

	[Export(PropertyHint.None, "")]
	public bool CoordinateY { get; set; } = true;

	[Export(PropertyHint.None, "")]
	public bool CoordinateZ { get; set; }

	public NoiseNodeResource_Coordinate()
	{
		base.TypeName = "Coordinate";
	}

	public override (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		return (0f + (CoordinateX ? x : 0f) + (CoordinateY ? y : 0f) + (CoordinateZ ? z : 0f), 0f);
	}

	public override (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		return (0f + (CoordinateX ? x : 0f) + (CoordinateY ? y : 0f) + (CoordinateZ ? z : 0f), 0f);
	}

	public override void SetupGraphNode(GraphNode node, GraphEdit graph, NoiseGraphResource noiseGraph, int seed)
	{
		base.SetupGraphNode(node, graph, noiseGraph, seed);
		node.SetSlot(0, enableLeftPort: false, 0, Colors.White, enableRightPort: true, 0, Colors.White);
		AddPinSpacer(node);
	}
}
