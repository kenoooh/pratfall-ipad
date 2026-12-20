using Godot;

[GlobalClass]
public partial class HalloweenBoardManager : Node3DEntity
{
	[Export(PropertyHint.None, "")]
	public Node3D Posters;

	[Export(PropertyHint.None, "")]
	public Label3D BoardText;

	public override void _Ready()
	{
		base._Ready();
		if (HalloweenManager.IsHalloweenEvent())
		{
			Posters.Visible = false;
			BoardText.Text = "";
		}
	}
}
