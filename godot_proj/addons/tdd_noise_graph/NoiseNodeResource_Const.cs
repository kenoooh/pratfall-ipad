using Godot;

[Tool]
[GlobalClass]
public partial class NoiseNodeResource_Const : NoiseNodeResource
{
	[Export(PropertyHint.None, "")]
	public bool EnableCoordCurve;

	[Export(PropertyHint.None, "")]
	public Curve CoordCurveY;

	[Export(PropertyHint.None, "")]
	public float Value { get; set; }

	public NoiseNodeResource_Const()
	{
		base.TypeName = "Const";
	}

	public override (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		float val = Value;
		if (EnableCoordCurve)
		{
			val *= CoordCurveY.Sample(y);
		}
		return (val, 0f);
	}

	public override (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		float val = Value;
		if (EnableCoordCurve)
		{
			val *= CoordCurveY.Sample(0f - y);
		}
		return (val, 0f);
	}

	public override void SetupGraphNode(GraphNode node, GraphEdit graph, NoiseGraphResource noiseGraph, int seed)
	{
		base.SetupGraphNode(node, graph, noiseGraph, seed);
		node.SetSlot(0, enableLeftPort: false, 0, Colors.White, enableRightPort: true, 0, Colors.White);
		AddPinSpacer(node);
		Label label = new Label();
		label.Text = Value.ToString();
		node.AddChild(label, forceReadableName: false, Node.InternalMode.Disabled);
	}
}
