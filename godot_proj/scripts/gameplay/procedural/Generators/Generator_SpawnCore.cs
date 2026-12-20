using Godot;

[GlobalClass]
public partial class Generator_SpawnCore : ProceduralGenerator
{
	[Export(PropertyHint.None, "")]
	public ScenePositionMapping[] CoreScenes;

	[Export(PropertyHint.None, "")]
	public float Depth;

	[Export(PropertyHint.None, "")]
	public int Radius = 20;

	[Export(PropertyHint.None, "")]
	public int CenterTargetX;

	[Export(PropertyHint.None, "")]
	public int TargetZ;

	[Export(PropertyHint.None, "")]
	public MaterialConfig Material;

	[Export(PropertyHint.None, "")]
	public MaterialConfig MaterialHard;

	[Export(PropertyHint.None, "")]
	public float RoomRadius = 50f;

	public override void Setup(VoxelField3D field, BiomeDepthMapping biomeMapping, int seed)
	{
		base.Setup(field, biomeMapping, seed);
		ScenePositionMapping[] coreScenes = CoreScenes;
		foreach (ScenePositionMapping coreScene in coreScenes)
		{
			Vector3 worldPos = new Vector3(CenterTargetX, (float)(-biomeMapping.MinWorldDepth) - Depth, TargetZ) + coreScene.SceneOffset;
			if (coreScene.Networked)
			{
				if (LevelManager.Instance.NetworkComponent.HasAuthority())
				{
					Node3D node = Network.ComponentManager.SpawnNetworkPrefab(coreScene.Scene).RootNode as Node3D;
					node.GlobalPosition = worldPos;
				}
				continue;
			}
			WaitFrameJob.Create(delegate
			{
				if (this.IsValid())
				{
					Node3D node3D = (Node3D)coreScene.Scene.Instantiate(PackedScene.GenEditState.Disabled);
					if (LevelManager.GetActiveWorldRoot(out var worldRoot))
					{
						worldRoot.AddChild(node3D, forceReadableName: false, Node.InternalMode.Disabled);
						node3D.GlobalPosition = worldPos;
					}
				}
			}, 1uL);
		}
	}

	public override void Generate(VoxelField3D field, ChunkSpawnType spawnType, BiomeDepthMapping biomeMapping, Vector3I pos, ref float depth, ref byte materialId)
	{
		Vector3I targetCenterPos = new Vector3I(CenterTargetX, -biomeMapping.MinWorldDepth - (int)Depth, TargetZ);
		float radius = pos.DistanceTo(targetCenterPos);
		if (radius >= RoomRadius - 2f)
		{
			materialId = MaterialHard.MaterialId;
			if (radius >= RoomRadius)
			{
				depth = RoomRadius - radius;
			}
		}
	}
}
