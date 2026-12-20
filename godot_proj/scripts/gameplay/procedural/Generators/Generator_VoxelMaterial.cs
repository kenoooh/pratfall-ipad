using Godot;

[GlobalClass]
public partial class Generator_VoxelMaterial : Generator_SpawnObjectBase
{
	[Export(PropertyHint.None, "")]
	public MaterialConfig Material;

	protected override bool RunOnMainThread => false;

	protected override void SpawnObjectInThread(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, ref float depth, ref byte materialId)
	{
		materialId = Material.MaterialId;
	}
}
