using Godot;

[GlobalClass]
public partial class Generator_VoxelFloorRadius : Generator_SpawnObjectBase
{
	[Export(PropertyHint.None, "")]
	public MaterialConfig Material;

	[Export(PropertyHint.None, "")]
	public Vector3I TargetPos;

	[Export(PropertyHint.None, "")]
	public bool FromBottom = true;

	[Export(PropertyHint.None, "")]
	public float Radius = 5f;

	protected override bool RunOnMainThread => false;

	protected override void SpawnObjectInThread(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, ref float depth, ref byte materialId)
	{
		Vector3I targetPos = new Vector3I(TargetPos.X, FromBottom ? (-biomeMapping.MaxWorldDepth - TargetPos.Y) : TargetPos.Y, TargetPos.Z);
		if (pos.DistanceTo(targetPos) <= Radius)
		{
			materialId = Material.MaterialId;
		}
	}
}
