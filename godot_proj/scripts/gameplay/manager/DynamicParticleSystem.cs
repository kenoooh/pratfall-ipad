using Godot;

[GlobalClass]
public partial class DynamicParticleSystem : Resource
{
	[Export(PropertyHint.None, "")]
	public Mesh[] Meshes;

	[Export(PropertyHint.None, "")]
	public int NumParticles = 10;

	[Export(PropertyHint.None, "")]
	public float SpawnRadius = 1f;

	[Export(PropertyHint.None, "")]
	public Vector2 VelocityRange = new Vector2(2f, 5f);

	[Export(PropertyHint.None, "")]
	public bool RandomVelocity;

	[Export(PropertyHint.None, "")]
	public Vector2 LifeTime = new Vector2(1f, 3f);

	[Export(PropertyHint.None, "")]
	public float ShrinkDuration = 0.2f;

	[Export(PropertyHint.None, "")]
	public float Scale = 1f;
}
