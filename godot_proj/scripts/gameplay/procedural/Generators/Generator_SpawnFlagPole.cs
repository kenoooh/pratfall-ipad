using Godot;

[GlobalClass]
public partial class Generator_SpawnFlagPole : ProceduralGenerator
{
	[Export(PropertyHint.None, "")]
	public PackedScene FlagPoleScene;

	[Export(PropertyHint.None, "")]
	public PackedScene FlagPoleSoloScene;

	[Export(PropertyHint.None, "")]
	public int DiggableLayerWidth = 2;

	[Export(PropertyHint.None, "")]
	public int TargetX;

	[Export(PropertyHint.None, "")]
	public int TargetZ;

	[Export(PropertyHint.None, "")]
	public MaterialConfig DiggableBottomLayerMaterial;

	private CustomGameSettingsBiomeLength _biomeLength;

	public override void Setup(VoxelField3D field, BiomeDepthMapping biomeMapping, int seed)
	{
		base.Setup(field, biomeMapping, seed);
		_biomeLength = CustomGameManager.GetGameSettings(CustomGameSettings.BiomeLength, CustomGameSettingsBiomeLength.Default);
		if (_biomeLength != CustomGameSettingsBiomeLength.Infinite && LevelManager.Instance.NetworkComponent.HasAuthority())
		{
			Node3D node = ((PlayerManager.Instance.GetAllPlayer().Count != 1) ? Network.ComponentManager.SpawnNetworkPrefab(FlagPoleScene) : Network.ComponentManager.SpawnNetworkPrefab(FlagPoleSoloScene)).RootNode as Node3D;
			node.GlobalPosition = new Vector3(TargetX, -biomeMapping.MaxWorldDepth, TargetZ);
		}
	}

	public override void Generate(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, ref float depth, ref byte materialId)
	{
		if (spawnType != ChunkSpawnType.Unloaded && _biomeLength != CustomGameSettingsBiomeLength.Infinite)
		{
			Vector3I targetPos = new Vector3I(TargetX, -biomeMapping.MaxWorldDepth, TargetZ);
			if (pos == targetPos)
			{
				ScheduleFlagPoleSpawn(field, targetPos);
			}
		}
		if (pos.Y <= -biomeMapping.MaxWorldDepth + DiggableLayerWidth && _biomeLength != CustomGameSettingsBiomeLength.Infinite)
		{
			materialId = DiggableBottomLayerMaterial.MaterialId;
		}
	}

	private void ScheduleFlagPoleSpawn(VoxelField3D field, Vector3I targetPos)
	{
		DeferredManager.Instance.Schedule(delegate
		{
			field.EnsureChunkAtPositionLoaded(targetPos, 6, delegate
			{
				field.AddSphere(targetPos, 5f, null, cut: true);
				field.AddBox(targetPos - new Vector3I(0, 2, 0), new Vector3(5f, 2f, 5f), DiggableBottomLayerMaterial);
			});
		});
	}
}
