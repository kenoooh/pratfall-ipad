using Godot;

[GlobalClass]
public partial class Generator_SpawnInstancedMesh : Generator_SpawnObjectBase
{
	[Export(PropertyHint.None, "")]
	public InstancedMeshSpawnSetting[] Settings;

	[Export(PropertyHint.None, "")]
	public bool RandomRotation = true;

	[Export(PropertyHint.None, "")]
	public Vector3 RandomRotationMultiplier = new Vector3(1f, 1f, 1f);

	[Export(PropertyHint.None, "")]
	public float RandomPositionOffsetRadius = -1f;

	[Export(PropertyHint.None, "")]
	public bool AlignWithNormal;

	[Export(PropertyHint.None, "")]
	public bool IgnoreZeroNormal;

	[Export(PropertyHint.None, "")]
	public bool PushToSurfaceWithNormal;

	[Export(PropertyHint.None, "")]
	public float MaxDensityChangeForNeighbour = -1f;

	protected override bool ReadsNormal => true;

	protected override bool ShouldQueueOnMainThread(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, float depth, byte materialId, Vector3 normal)
	{
		if (IgnoreZeroNormal && normal.IsZeroApprox())
		{
			return false;
		}
		if (MaxDensityChangeForNeighbour > 0f)
		{
			Vector3 dirA = Vector3.Up.Cross(normal);
			Vector3 dirB = dirA.Cross(normal);
			if (Mathf.Abs(field.GetVoxelAtWorldPosition(pos + dirA).density - depth) > MaxDensityChangeForNeighbour)
			{
				return false;
			}
			if (Mathf.Abs(field.GetVoxelAtWorldPosition(pos - dirA).density - depth) > MaxDensityChangeForNeighbour)
			{
				return false;
			}
			if (Mathf.Abs(field.GetVoxelAtWorldPosition(pos + dirB).density - depth) > MaxDensityChangeForNeighbour)
			{
				return false;
			}
			if (Mathf.Abs(field.GetVoxelAtWorldPosition(pos - dirB).density - depth) > MaxDensityChangeForNeighbour)
			{
				return false;
			}
		}
		InstancedMeshSpawnSetting settings = Settings[(int)SettingsManager.Current.Video.FoliageDensity];
		if (settings.Meshes.Length == 0)
		{
			return false;
		}
		if (settings.AmountPerUnit.X == 0 && settings.AmountPerUnit.Y == 0)
		{
			return false;
		}
		return true;
	}

	protected override void SpawnObject(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, float depth, byte materialId, Vector3 normal)
	{
		InstancedMeshSpawnSetting settings = Settings[(int)SettingsManager.Current.Video.FoliageDensity];
		Pcg32 random = new Pcg32(ProceduralCaveComponent.GetPositionSeed(pos, _seed));
		int amount = random.Next(settings.AmountPerUnit.X, settings.AmountPerUnit.Y);
		if (IgnoreZeroNormal && normal.IsZeroApprox())
		{
			return;
		}
		for (int i = 0; i < amount; i++)
		{
			if (normal.IsZeroApprox())
			{
				normal = Vector3.Up;
			}
			Transform3D transform = Transform3D.Identity;
			transform.Origin = field.WorldOffset + pos;
			Basis basis = PhysicsHelper.BasisWithUpVector(normal);
			if (basis.IsFinite())
			{
				transform.Basis = basis;
			}
			if (RandomRotation)
			{
				if (AlignWithNormal)
				{
					transform.Basis = new Basis(normal, random.Next(0, 360)) * transform.Basis;
				}
				else
				{
					Vector3 euler = Vector3.Zero;
					euler.X = (float)random.Next(0, 360) * RandomRotationMultiplier.X;
					euler.Y = (float)random.Next(0, 360) * RandomRotationMultiplier.Y;
					euler.Z = (float)random.Next(0, 360) * RandomRotationMultiplier.Z;
					transform.Basis = Basis.FromEuler(euler, EulerOrder.Yxz);
				}
			}
			if (RandomPositionOffsetRadius > 0f)
			{
				Vector3 randomPos = Vector3.Zero;
				randomPos.X = random.Next(0f - RandomPositionOffsetRadius, RandomPositionOffsetRadius);
				randomPos.Z = random.Next(0f - RandomPositionOffsetRadius, RandomPositionOffsetRadius);
				transform.Origin += randomPos.Cross(normal);
			}
			if (PushToSurfaceWithNormal)
			{
				transform.Origin += (0f - depth) * normal * 2f;
			}
			Mesh mesh = settings.Meshes[random.Next(0, settings.Meshes.Length)];
			float scale = random.Next(settings.ScaleRange.X, settings.ScaleRange.Y);
			transform = transform.ScaledLocal(scale * Vector3.One);
			ProceduralCaveComponent.Instance.VoxelField.RegisterInstancedMeshOnChunk(field.WorldOffset + pos, mesh, transform);
		}
	}
}
