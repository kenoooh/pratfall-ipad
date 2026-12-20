using Godot;

[GlobalClass]
public partial class BiomeMarkerControl : Control
{
	[Export(PropertyHint.None, "")]
	public TextureRect IconGray;

	[Export(PropertyHint.None, "")]
	public TextureRect IconColor;

	public bool HasBounced;

	public bool IsYarnBall;

	public Vector3 WorldPosition;
}
