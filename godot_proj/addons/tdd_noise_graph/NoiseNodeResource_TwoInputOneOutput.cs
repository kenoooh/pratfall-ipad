using Godot;

[Tool]
[GlobalClass]
public abstract partial class NoiseNodeResource_TwoInputOneOutput : NoiseNodeResource
{
	protected override int GetInputCount()
	{
		return 2;
	}

	public override void SetupGraphNode(GraphNode node, GraphEdit graph, NoiseGraphResource noiseGraph, int seed)
	{
		base.SetupGraphNode(node, graph, noiseGraph, seed);
		node.SetSlot(0, enableLeftPort: true, 0, Colors.White, enableRightPort: true, 0, Colors.White);
		AddPinSpacer(node);
		node.SetSlot(1, enableLeftPort: true, 0, Colors.White, enableRightPort: false, 0, Colors.White);
		AddPinSpacer(node);
		AddTextureSampled(node, graph, noiseGraph, seed);
	}
}
