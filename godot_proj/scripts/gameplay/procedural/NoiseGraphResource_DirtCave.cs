using Godot;

[GlobalClass]
public partial class NoiseGraphResource_DirtCave : NoiseGraphResource
{
	[Export(PropertyHint.None, "")]
	public NoiseNodeResource_Master Master;

	public override NoiseNodeResource_Master GetMasterNode()
	{
		return Master;
	}
}
