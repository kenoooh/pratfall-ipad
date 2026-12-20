using Godot;

[GlobalClass]
public partial class Generator_SpawnVoxelCube : Generator_SpawnObjectBase
{
	[Export(PropertyHint.None, "")]
	public Vector3 Size = Vector3.One;

	[Export(PropertyHint.None, "")]
	public MaterialConfig Material;

	protected override void SpawnObject(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, float depth, byte materialId, Vector3 normal)
	{
		field.AddBox(pos, Size, Material, cut: false, isSetup: true);
	}
}
