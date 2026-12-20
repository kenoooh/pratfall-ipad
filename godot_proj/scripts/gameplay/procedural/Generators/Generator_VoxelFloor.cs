using Godot;

[GlobalClass]
public partial class Generator_VoxelFloor : Generator_SpawnObjectBase
{
	[Export(PropertyHint.None, "")]
	public MaterialConfig Material;

	[Export(PropertyHint.None, "")]
	public int Depth;

	protected override bool RunOnMainThread => false;

	protected override void SpawnObjectInThread(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, ref float depth, ref byte materialId)
	{
		if ((float)(-pos.Y - biomeMapping.MinWorldDepth) >= (float)Depth)
		{
			materialId = Material.MaterialId;
			depth = -1f;
		}
	}
}
