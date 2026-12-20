using Godot;

[GlobalClass]
public partial class TouchControlsConfigItem : Resource
{
	[Export(PropertyHint.None, "")]
	public Vector2 Position;

	[Export(PropertyHint.None, "")]
	public float Scale = 1f;

	[Export(PropertyHint.None, "")]
	public float Opacity = 1f;
}
