using Godot;

public class InstancedObjectEntry
{
	public Rid MeshInstance;

	public Rid Body;

	public Rid Particles;

	public Rid ParticlesInstance;

	public Transform3D Xform;

	public InstancedObjectConfig Config;

	public ulong EntityId;

	public Vector3I VoxelPosition;
}
