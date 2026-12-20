using Godot;

[GlobalClass]
public partial class ScenePositionMapping : Resource
{
	[Export(PropertyHint.None, "")]
	public PackedScene Scene;

	[Export(PropertyHint.None, "")]
	public Vector3 SceneOffset = Vector3.Zero;

	[Export(PropertyHint.None, "")]
	public bool Networked = true;
}
