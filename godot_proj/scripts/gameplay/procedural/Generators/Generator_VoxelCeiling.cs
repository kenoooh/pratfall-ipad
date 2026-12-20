using Godot;

[GlobalClass]
public partial class Generator_VoxelCeiling : Generator_SpawnObjectBase
{
	[Export(PropertyHint.None, "")]
	public MaterialConfig Material;

	[Export(PropertyHint.None, "")]
	public int CeilingStartDepth;

	[Export(PropertyHint.None, "")]
	public float StartHoleRadius = 1f;

	protected override bool RunOnMainThread => false;

	protected override void SpawnObjectInThread(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, ref float depth, ref byte materialId)
	{
		if ((float)(-pos.Y - biomeMapping.MinWorldDepth) <= (float)CeilingStartDepth)
		{
			materialId = Material.MaterialId;
			float sdf = Mathf.Sqrt(pos.X * pos.X + pos.Z * pos.Z) - StartHoleRadius;
			depth = 0f - sdf;
		}
	}
}
