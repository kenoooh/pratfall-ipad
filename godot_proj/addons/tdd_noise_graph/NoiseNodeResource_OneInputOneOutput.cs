using Godot;

[Tool]
[GlobalClass]
public abstract partial class NoiseNodeResource_OneInputOneOutput : NoiseNodeResource
{
	protected override int GetInputCount()
	{
		return 1;
	}

	public override void SetupGraphNode(GraphNode node, GraphEdit graph, NoiseGraphResource noiseGraph, int seed)
	{
		base.SetupGraphNode(node, graph, noiseGraph, seed);
		node.SetSlot(0, enableLeftPort: true, 0, Colors.White, enableRightPort: true, 0, Colors.White);
		AddPinSpacer(node);
		AddTextureSampled(node, graph, noiseGraph, seed);
	}
}
