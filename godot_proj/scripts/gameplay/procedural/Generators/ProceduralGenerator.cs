using Godot;

[GlobalClass]
public partial class ProceduralGenerator : Resource
{
	[Export(PropertyHint.None, "")]
	public bool RunForUninitializedChunks;

	[Export(PropertyHint.None, "")]
	public bool RunForEntitySpawn;

	[Export(PropertyHint.None, "")]
	public bool UseOverrideSeed;

	[Export(PropertyHint.None, "")]
	public int OverrideSeed;

	public virtual void Setup(VoxelField3D field, BiomeDepthMapping biomeMapping, int seed)
	{
	}

	public virtual void Generate(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, ref float depth, ref byte materialId)
	{
	}
}
