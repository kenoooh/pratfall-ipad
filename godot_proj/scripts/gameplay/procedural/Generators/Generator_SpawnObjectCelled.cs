using Godot;

[GlobalClass]
public partial class Generator_SpawnObjectCelled : ProceduralGenerator
{
	[Export(PropertyHint.None, "")]
	public PackedScene ObjectScene;

	[Export(PropertyHint.None, "")]
	public Vector3 RandomRotationMultiplier = new Vector3(1f, 1f, 1f);

	[Export(PropertyHint.None, "")]
	public int DontSpawnInCellFromTop = 4;

	[Export(PropertyHint.None, "")]
	public int DontSpawnInCellFromBottom = 1;

	[Export(PropertyHint.None, "")]
	public int CellSize = 32;

	[Export(PropertyHint.None, "")]
	public int ValidSpawnAreaInCell = 5;

	[Export(PropertyHint.None, "")]
	public float SpawnChance = 30f;

	protected int _seed;

	private NoiseGraphResource _instancedNoiseGraph;

	protected virtual bool RunOnMainThread => true;

	public override void Setup(VoxelField3D field, BiomeDepthMapping biomeMapping, int seed)
	{
		_seed = seed;
	}

	public override void Generate(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, ref float depth, ref byte materialId)
	{
		Vector3I cellId = GetCellIdForPosition(pos);
		bool hasObject = GetCellHasObject(cellId, biomeMapping, out var objectPos, out var rotation);
		if (hasObject)
		{
			RunObjectSDF(pos, objectPos, rotation, ref depth);
		}
		if ((spawnType != ChunkSpawnType.EntitiesOnly && spawnType != ChunkSpawnType.Spawn) || !hasObject || !(objectPos == pos))
		{
			return;
		}
		BudgetWorker.Instance.Enqueue(delegate
		{
			if (objectPos == pos)
			{
				ProceduralCaveComponent.Instance.SpawnProceduralEntity(pos, networked: false, ObjectScene, rotation, null);
			}
		});
	}

	protected virtual void RunObjectSDF(Vector3I pos, Vector3I pipePos, Vector3 rotation, ref float depth)
	{
	}

	private bool GetCellHasObject(Vector3I cellId, BiomeDepthMapping biomeMapping, out Vector3I objectPos, out Vector3 objectRotation)
	{
		objectPos = Vector3I.Zero;
		objectRotation = Vector3.Zero;
		int lastCellY = (int)Mathf.Floor((float)biomeMapping.MaxWorldDepth / (float)CellSize);
		if (-cellId.Y < DontSpawnInCellFromTop || -cellId.Y > lastCellY - DontSpawnInCellFromBottom)
		{
			return false;
		}
		Pcg32 random = new Pcg32(ProceduralCaveComponent.GetPositionSeed(cellId, _seed));
		if ((float)random.Next(0, 10000) / 100f < SpawnChance)
		{
			objectPos.X = cellId.X * CellSize + CellSize / 2 - ValidSpawnAreaInCell / 2 + random.Next(0, ValidSpawnAreaInCell);
			objectPos.Y = cellId.Y * CellSize + CellSize / 2 - ValidSpawnAreaInCell / 2 + random.Next(0, ValidSpawnAreaInCell);
			objectPos.Z = cellId.Z * CellSize + CellSize / 2 - ValidSpawnAreaInCell / 2 + random.Next(0, ValidSpawnAreaInCell);
			objectRotation.X = (float)random.Next(0, 360) * RandomRotationMultiplier.X;
			objectRotation.Y = (float)random.Next(0, 360) * RandomRotationMultiplier.Y;
			objectRotation.Z = (float)random.Next(0, 360) * RandomRotationMultiplier.Z;
			return true;
		}
		return false;
	}

	private Vector3I GetCellIdForPosition(Vector3 position)
	{
		int x = (int)Mathf.Floor(position.X / (float)CellSize);
		int cy = (int)Mathf.Floor(position.Y / (float)CellSize);
		int cz = (int)Mathf.Floor(position.Z / (float)CellSize);
		return new Vector3I(x, cy, cz);
	}
}
