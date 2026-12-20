using System;
using System.Collections.Generic;
using Godot;

[GlobalClass]
public abstract partial class Generator_SpawnObjectBase : ProceduralGenerator
{
	private sealed class SpawnJob
	{
		private const int MaxPooled = 4096;

		private static readonly Stack<SpawnJob> Pool = new Stack<SpawnJob>(256);

		public readonly Action Run;

		public Generator_SpawnObjectBase Generator;

		public VoxelField3D Field;

		public ChunkSpawnType SpawnType;

		public BiomeDepthMapping BiomeMapping;

		public Vector3I Pos;

		public float Depth;

		public byte MaterialId;

		public Vector3 Normal;

		private SpawnJob()
		{
			Run = Execute;
		}

		public static SpawnJob Get()
		{
			lock (Pool)
			{
				if (Pool.Count > 0)
				{
					return Pool.Pop();
				}
			}
			return new SpawnJob();
		}

		private void Execute()
		{
			Generator_SpawnObjectBase generator = Generator;
			VoxelField3D field = Field;
			ChunkSpawnType spawnType = SpawnType;
			BiomeDepthMapping biomeMapping = BiomeMapping;
			Vector3I pos = Pos;
			float depth = Depth;
			byte materialId = MaterialId;
			Vector3 normal = Normal;
			Generator = null;
			Field = null;
			BiomeMapping = null;
			lock (Pool)
			{
				if (Pool.Count < 4096)
				{
					Pool.Push(this);
				}
			}
			if (generator.IsValid())
			{
				generator.SpawnObject(field, spawnType, biomeMapping, pos, depth, materialId, normal);
			}
		}
	}

	[Export(PropertyHint.None, "")]
	public Vector2 DepthRange = new Vector2(-0.3f, 0f);

	[Export(PropertyHint.None, "")]
	public float MinYDepth = -100000f;

	[Export(PropertyHint.None, "")]
	public float MaxDepthFromBottom = -100000f;

	[Export(PropertyHint.None, "")]
	public float MaxDistanceFromCenter = -1f;

	[Export(PropertyHint.None, "")]
	public NoiseGraphResource NoiseGraph;

	[Export(PropertyHint.None, "")]
	public float Chance = 100f;

	[Export(PropertyHint.None, "")]
	public bool DrawNoiseDebug;

	[Export(PropertyHint.None, "")]
	public bool DrawSpawnDebug;

	[Export(PropertyHint.None, "")]
	public int RadiusToSetMaterial;

	[Export(PropertyHint.None, "")]
	public MaterialConfig MaterialToPlaceAround;

	[Export(PropertyHint.None, "")]
	public Vector3 NormalRestrictionVector = Vector3.Zero;

	[Export(PropertyHint.None, "")]
	public Vector2 NormalRestrictionDotRange = Vector2.Zero;

	[Export(PropertyHint.None, "")]
	public bool OnlyInStandardAndProgressionMode;

	private NoiseNodeResource_MasterSelect _masterNoiseNode;

	protected int _seed;

	private NoiseGraphResource _instancedNoiseGraph;

	private CustomGameSettingsBiomeLength _biomeLength;

	private bool _isDisabled;

	protected virtual bool RunOnMainThread => true;

	protected virtual bool ReadsNormal => false;

	public override void Setup(VoxelField3D field, BiomeDepthMapping biomeMapping, int seed)
	{
		_seed = seed;
		if (NoiseGraph.IsValid())
		{
			_instancedNoiseGraph = NoiseGraph.CreateDuplicate();
			_masterNoiseNode = _instancedNoiseGraph.GetMasterNode() as NoiseNodeResource_MasterSelect;
			_masterNoiseNode.CacheNodesWithSeed(_instancedNoiseGraph, seed);
		}
		_biomeLength = CustomGameManager.GetGameSettings(CustomGameSettings.BiomeLength, CustomGameSettingsBiomeLength.Default);
		if (!OnlyInStandardAndProgressionMode)
		{
			return;
		}
		_isDisabled = true;
		if (GameModeManager.Instance.IsValid())
		{
			GameModeBaseConfig gamemode = GameModeManager.Instance.GetCurrentMode();
			if (gamemode.IsValid() && (gamemode.ModeType == GameModeType.Default || gamemode.ModeType == GameModeType.Progression))
			{
				_isDisabled = false;
			}
		}
	}

	protected virtual void SpawnObject(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, float depth, byte materialId, Vector3 normal)
	{
	}

	protected virtual void SpawnObjectInThread(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, ref float depth, ref byte materialId)
	{
		if (RadiusToSetMaterial > 0)
		{
			materialId = MaterialToPlaceAround.MaterialId;
		}
	}

	private void DrawDebugNoise(VoxelField3D field, Vector3I pos)
	{
	}

	protected virtual bool ShouldQueueOnMainThread(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, float depth, byte materialId, Vector3 normal)
	{
		return true;
	}

	protected virtual float GetChance()
	{
		return Chance;
	}

	public override void Generate(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, ref float depth, ref byte materialId)
	{
		if (_isDisabled || (MaxDistanceFromCenter > 0f && (float)pos.DistanceSquaredTo(new Vector3I(0, pos.Y, 0)) > MaxDistanceFromCenter * MaxDistanceFromCenter))
		{
			return;
		}
		float depthPos = -pos.Y - biomeMapping.MinWorldDepth;
		if (depthPos <= MinYDepth || (depthPos >= (float)biomeMapping.ModifiedDepth - MaxDepthFromBottom && _biomeLength != CustomGameSettingsBiomeLength.Infinite))
		{
			return;
		}
		if (DrawNoiseDebug)
		{
			DrawDebugNoise(field, pos);
		}
		if (depth < DepthRange.X || depth > DepthRange.Y)
		{
			return;
		}
		bool spawn = (float)new Pcg32(ProceduralCaveComponent.GetPositionSeed(pos, _seed)).Next(0, 10000) / 100f < GetChance();
		if (_masterNoiseNode.IsValid() && !_masterNoiseNode.GetValue3DSelect(_instancedNoiseGraph, pos.X, pos.Y, pos.Z, biomeMapping.MinWorldDepth))
		{
			spawn = false;
		}
		Vector3 normal = Vector3.Zero;
		if (spawn && !NormalRestrictionVector.IsZeroApprox())
		{
			normal = field.VoxelNormalFunction(pos.X, pos.Y, pos.Z);
			float dot = normal.Dot(NormalRestrictionVector);
			if (dot < NormalRestrictionDotRange.X || dot > NormalRestrictionDotRange.Y)
			{
				spawn = false;
			}
		}
		if (spawn)
		{
			if (ReadsNormal && normal.IsZeroApprox())
			{
				normal = field.VoxelNormalFunction(pos.X, pos.Y, pos.Z);
			}
			SpawnObjectInThread(field, spawnType, biomeMapping, pos, ref depth, ref materialId);
			if (RunOnMainThread && ShouldQueueOnMainThread(field, spawnType, biomeMapping, pos, depth, materialId, normal))
			{
				QueueSpawnObject(field, spawnType, biomeMapping, pos, depth, materialId, normal);
			}
		}
	}

	private void QueueSpawnObject(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, float depth, byte materialId, Vector3 normal)
	{
		SpawnJob job = SpawnJob.Get();
		job.Generator = this;
		job.Field = field;
		job.SpawnType = spawnType;
		job.BiomeMapping = biomeMapping;
		job.Pos = pos;
		job.Depth = depth;
		job.MaterialId = materialId;
		job.Normal = normal;
		BudgetWorker.Instance.Enqueue(job.Run);
	}
}
