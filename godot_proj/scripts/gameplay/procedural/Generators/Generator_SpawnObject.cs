using Godot;

[GlobalClass]
public partial class Generator_SpawnObject : Generator_SpawnObjectBase
{
	[Export(PropertyHint.None, "")]
	public PackedScene ObjectScene;

	[Export(PropertyHint.None, "")]
	public PackedScene[] RandomObjectScenes;

	[Export(PropertyHint.None, "")]
	public bool UseImposter;

	[Export(PropertyHint.None, "")]
	public PackedScene ImposterScene;

	[Export(PropertyHint.None, "")]
	public PackedScene SingleplayerOverrideObjectScene;

	[Export(PropertyHint.None, "")]
	public bool Networked = true;

	[Export(PropertyHint.None, "")]
	public bool RandomRotation = true;

	[Export(PropertyHint.None, "")]
	public Vector3 RandomRotationMultiplier = new Vector3(1f, 1f, 1f);

	[Export(PropertyHint.None, "")]
	public Vector3 RandomRotationAroundNormaAxis = Vector3.Zero;

	[Export(PropertyHint.None, "")]
	public bool AlignWithNormal;

	[Export(PropertyHint.None, "")]
	public bool Freeze;

	[Export(PropertyHint.None, "")]
	public bool PushToSurfaceWithNormal;

	[Export(PropertyHint.None, "")]
	public float PushToSurfaceWithNormalAmount = 3f;

	[Export(PropertyHint.None, "")]
	public CustomGameSettings FrequencySettings;

	[Export(PropertyHint.None, "")]
	public bool FrequencySettingIsBool;

	[Export(PropertyHint.None, "")]
	public InstancedObjectConfig InstancedObjectConfig;

	private CustomGameSettingsOffLowDefaultHigh _frequency;

	private float _chance;

	protected override bool ReadsNormal
	{
		get
		{
			if (!AlignWithNormal)
			{
				return PushToSurfaceWithNormal;
			}
			return true;
		}
	}

	public override void Setup(VoxelField3D field, BiomeDepthMapping biomeMapping, int seed)
	{
		base.Setup(field, biomeMapping, seed);
		_chance = Chance;
		if (FrequencySettings != CustomGameSettings.None)
		{
			if (FrequencySettingIsBool)
			{
				_frequency = (CustomGameManager.GetGameSettings(FrequencySettings, defaultValue: true) ? CustomGameSettingsOffLowDefaultHigh.Default : CustomGameSettingsOffLowDefaultHigh.Off);
				return;
			}
			_frequency = CustomGameManager.GetGameSettings(FrequencySettings, CustomGameSettingsOffLowDefaultHigh.Default);
			if (_frequency == CustomGameSettingsOffLowDefaultHigh.Low)
			{
				_chance = Chance * CustomGameManager.LowFrequencyMultiplier;
			}
			if (_frequency == CustomGameSettingsOffLowDefaultHigh.High)
			{
				_chance = Chance * CustomGameManager.HighFrequencyMultiplier;
			}
		}
		else
		{
			_frequency = CustomGameSettingsOffLowDefaultHigh.Default;
		}
	}

	protected override float GetChance()
	{
		return _chance;
	}

	protected virtual void OnSpawn(VoxelField3D field, BiomeDepthMapping biomeMapping, Vector3I pos, Vector3 rotation, float depth, byte materialId)
	{
	}

	protected override void SpawnObjectInThread(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, ref float depth, ref byte materialId)
	{
	}

	protected override bool ShouldQueueOnMainThread(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, float depth, byte materialId, Vector3 normal)
	{
		if (_frequency == CustomGameSettingsOffLowDefaultHigh.Off)
		{
			return false;
		}
		return base.ShouldQueueOnMainThread(field, spawnType, biomeMapping, pos, depth, materialId, normal);
	}

	protected override void SpawnObject(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, float depth, byte materialId, Vector3 normal)
	{
		Vector3 rotation = Vector3.Zero;
		if (RandomRotation && RandomRotationAroundNormaAxis.IsZeroApprox())
		{
			Pcg32 random = new Pcg32(ProceduralCaveComponent.Instance.GetPositionSeed(pos));
			rotation.X = (float)random.Next(0, 360) * RandomRotationMultiplier.X;
			rotation.Y = (float)random.Next(0, 360) * RandomRotationMultiplier.Y;
			rotation.Z = (float)random.Next(0, 360) * RandomRotationMultiplier.Z;
		}
		PackedScene scene = ObjectScene;
		if (SingleplayerOverrideObjectScene.IsValid() && PlayerManager.Instance.GetAllPlayer().Count == 1)
		{
			scene = SingleplayerOverrideObjectScene;
		}
		if (RandomObjectScenes.IsNotNullAndEmpty())
		{
			ulong seed = ProceduralCaveComponent.Instance.GetPositionSeed(pos);
			int index = new Pcg32(seed).Next(0, RandomObjectScenes.Length);
			scene = RandomObjectScenes[index];
		}
		PackedScene originalScene = scene;
		if (UseImposter)
		{
			scene = ImposterScene;
		}
		Vector3 finalPos = pos;
		if (PushToSurfaceWithNormal)
		{
			finalPos += (0f - depth) * normal * PushToSurfaceWithNormalAmount;
		}
		OnSpawn(field, biomeMapping, pos, rotation, depth, materialId);
		ProceduralCaveComponent.Instance.SpawnProceduralEntity(finalPos, !UseImposter && Networked, scene, rotation, InstancedObjectConfig, delegate(Node3D node)
		{
			if (node.IsValid())
			{
				if (UseImposter)
				{
					IEntity obj = node as IEntity;
					obj.ImposterReplaceComponent.Scene = originalScene;
					obj.ImposterReplaceComponent.Freeze = Freeze;
				}
				if (Freeze && !UseImposter)
				{
					(node as RigidBody3D).Freeze = true;
				}
				if (AlignWithNormal)
				{
					WaitFrameJob.Create(delegate
					{
						if (node.IsValid() && this.IsValid() && !normal.IsZeroApprox())
						{
							node.LookAtSafe(node.GlobalPosition + node.GlobalBasis.Z, normal);
							if (!RandomRotationAroundNormaAxis.IsZeroApprox())
							{
								Pcg32 pcg = new Pcg32(ProceduralCaveComponent.Instance.GetPositionSeed(pos));
								node.RotateObjectLocal(RandomRotationAroundNormaAxis, Mathf.DegToRad(pcg.Next(0, 360)));
							}
						}
					}, 1uL);
				}
			}
		});
	}
}
