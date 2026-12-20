using Godot;

[Tool]
[GlobalClass]
public partial class IconScreenshotTaker : Node3D
{
	[Export(PropertyHint.None, "")]
	public bool DoUpdate;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D Icon;

	[Export(PropertyHint.None, "")]
	public SubViewport SubViewport;

	[Export(PropertyHint.None, "")]
	public SubViewport SubViewportOutline;

	[Export(PropertyHint.None, "")]
	public TextureRect OutlineIcon;

	[Export(PropertyHint.None, "")]
	public Camera3D Camera;

	[Export(PropertyHint.None, "")]
	public bool ApplyOutline = true;

	public override void _Process(double delta)
	{
		base._Process(delta);
		if (DoUpdate)
		{
			DoUpdate = false;
			UpdateMaterials();
		}
	}

	public Viewport GetTargetViewport()
	{
		if (!ApplyOutline)
		{
			return SubViewport;
		}
		return SubViewportOutline;
	}

	private void DoTakeScreenshot()
	{
	}

	private void UpdateMaterials()
	{
	}
}
