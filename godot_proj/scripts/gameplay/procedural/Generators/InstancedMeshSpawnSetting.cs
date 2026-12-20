using Godot;

[GlobalClass]
public partial class InstancedMeshSpawnSetting : Resource
{
	[Export(PropertyHint.None, "")]
	public Mesh[] Meshes;

	[Export(PropertyHint.None, "")]
	public Vector2 ScaleRange = new Vector2(1f, 1f);

	[Export(PropertyHint.None, "")]
	public Vector2I AmountPerUnit = new Vector2I(1, 3);
}
