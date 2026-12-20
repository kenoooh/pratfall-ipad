using Godot;

public partial class PlayerCompassHudController : Node
{
	public static PlayerCompassHudController Instance;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public Label LabelN;

	[Export(PropertyHint.None, "")]
	public Label LabelE;

	[Export(PropertyHint.None, "")]
	public Label LabelS;

	[Export(PropertyHint.None, "")]
	public Label LabelW;

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
	}

	public override void _Process(double delta)
	{
		if (Player.LocalPlayer.IsValid())
		{
			Vector3 globalPosition = Player.LocalPlayer.GlobalPosition;
			float distance = 100f;
			Vector3 northPos = globalPosition + Vector3.Back * distance;
			Vector3 southPos = globalPosition + Vector3.Forward * distance;
			Vector3 eastPos = globalPosition + Vector3.Left * distance;
			Vector3 westPos = globalPosition + Vector3.Right * distance;
			UpdateCompassLabel(LabelN, northPos);
			UpdateCompassLabel(LabelE, eastPos);
			UpdateCompassLabel(LabelS, southPos);
			UpdateCompassLabel(LabelW, westPos);
		}
	}

	private void UpdateCompassLabel(Label label, Vector3 worldTarget)
	{
		Camera3D camera = Player.LocalPlayer.Camera;
		Vector2 viewportSize = GetViewport().GetVisibleRect().Size;
		Vector2 screenPos = camera.UnprojectPosition(worldTarget);
		Vector3 camForward = camera.GlobalTransform.Basis.Z * -1f;
		bool isBehind = (worldTarget - camera.GlobalPosition).Normalized().Dot(camForward) < 0f;
		float padding = 30f;
		label.Visible = !isBehind;
		screenPos.X = Mathf.Clamp(screenPos.X, padding, viewportSize.X - padding);
		screenPos.Y = 0f;
		label.Position = screenPos - label.Size / 2f;
	}
}
