using Godot;

[GlobalClass]
public partial class InstancedObjectConfig : Resource
{
	[Export(PropertyHint.None, "")]
	public Mesh Mesh;

	[Export(PropertyHint.None, "")]
	public Material OverrideMaterial;

	[Export(PropertyHint.None, "")]
	public Shape3D Shape;

	[Export(PropertyHint.None, "")]
	public ParticleProcessMaterial ProcessMaterial;

	[Export(PropertyHint.None, "")]
	public Mesh ParticleDrawMesh;

	[Export(PropertyHint.None, "")]
	public int ParticleAmount = 12;

	[Export(PropertyHint.None, "")]
	public float ParticleLifetime = 1.5f;

	[Export(PropertyHint.None, "")]
	public float ParticleSpeedscale = 0.8f;

	[Export(PropertyHint.None, "")]
	public Aabb ParticleAabb = new Aabb(new Vector3(-4f, -4f, -4f), new Vector3(8f, 8f, 8f));

	[Export(PropertyHint.None, "")]
	public PackedScene RealScene;

	[Export(PropertyHint.None, "")]
	public bool IsChest;

	[Export(PropertyHint.None, "")]
	public AudioClip DigOutSound;
}
