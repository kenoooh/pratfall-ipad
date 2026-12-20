using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class FlagPoleItemSpawnComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableComponent;

	[Export(PropertyHint.None, "")]
	public Node3D SpawnTransform;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D LightMesh;

	[Export(PropertyHint.None, "")]
	public Color DisabledLightColor = Colors.Gray;

	[Export(PropertyHint.None, "")]
	public float ThrowPower = 5f;

	[Export(PropertyHint.None, "")]
	public float ThrowDelay = 1f;

	[Export(PropertyHint.None, "")]
	public AudioClip ThrowClip;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D ThrowParticles;

	[Export(PropertyHint.None, "")]
	public Vector3 Spin = new Vector3(5f, 5f, 5f);

	[Export(PropertyHint.None, "")]
	public Vector3 RandomSpin = new Vector3(3f, 3f, 3f);

	[Export(PropertyHint.None, "")]
	public GpuParticles3D RewardSparkleParticles;

	[Export(PropertyHint.None, "")]
	public PackedScene ChestScene;

	[Export(PropertyHint.None, "")]
	public PackedScene FoodScene;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		LightMesh.SetSurfaceOverrideMaterial(0, (StandardMaterial3D)LightMesh.GetActiveMaterial(0).Duplicate());
		InteractableComponent interactableComponent = InteractableComponent;
		interactableComponent.OnInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactableComponent.OnInteraction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			((StandardMaterial3D)LightMesh.GetActiveMaterial(0)).Emission = DisabledLightColor;
			InteractableComponent.IsInteractable = false;
			RewardSparkleParticles.Emitting = false;
			SpawnItems();
			if (LiveSplitManager.Instance.IsConnectedAndEnabled)
			{
				Node3D entity = GetEntity<Node3D>();
				int indexForDepthPosition = ProceduralCaveComponent.Instance.GetIndexForDepthPosition(entity.GlobalPosition.RoundToVector3I() + Vector3I.Up * 3);
				LiveSplitManager.Instance.Split(ProceduralCaveComponent.Instance.GetBiomeMappingForDepthIndex(indexForDepthPosition).Biome.Name);
			}
			GameModeBaseConfig currentMode = GameModeManager.Instance.GetCurrentMode();
			if (currentMode.IsValid() && currentMode.ModeType == GameModeType.Speedrun)
			{
				GameModeManager.Instance.OnGameModeEnd(success: true);
				WorldEntity.Instance.GameOverOnAllPlayersDeadComponent.TriggerGameOverFromOutside(success: true);
			}
			if (currentMode.IsValid() && currentMode.ModeType == GameModeType.Custom && CustomGameManager.GetGameSettings(CustomGameSettings.SingleBiome, CustomGameSettingsSingleBiome.AllBiomes) != CustomGameSettingsSingleBiome.AllBiomes)
			{
				GameModeManager.Instance.OnGameModeEnd(success: true);
				WorldEntity.Instance.GameOverOnAllPlayersDeadComponent.TriggerGameOverFromOutside(success: true);
			}
		});
	}

	private void SpawnItems()
	{
		List<PackedScene> scenesToSpawn = new List<PackedScene>();
		scenesToSpawn.Add(ChestScene);
		scenesToSpawn.Add(FoodScene);
		scenesToSpawn.Add(ChestScene);
		for (int i = 1; i < PlayerManager.Instance.GetAllPlayer().Count; i++)
		{
			scenesToSpawn.Add(FoodScene);
		}
		for (int j = 0; j < scenesToSpawn.Count; j++)
		{
			PackedScene scene = scenesToSpawn[j];
			int treasureIndex = j;
			WaitJob.Create(delegate
			{
				if (ThrowParticles.IsValid())
				{
					ThrowParticles.Restart();
				}
				if (SpawnTransform.IsValid())
				{
					if (ThrowClip.IsValid())
					{
						ThrowClip.Play(SpawnTransform.GlobalPosition);
					}
					if (Entity.IsEntityValid() && Entity.NetworkComponent.HasAuthority())
					{
						RigidBody3D rigidBody3D = Network.ComponentManager.SpawnNetworkPrefab(scene).RootNode as RigidBody3D;
						IEntity entity = rigidBody3D as IEntity;
						rigidBody3D.Freeze = false;
						rigidBody3D.GlobalPosition = SpawnTransform.GlobalPosition;
						rigidBody3D.GlobalRotation = SpawnTransform.GlobalRotation;
						rigidBody3D.LookAtSafe(rigidBody3D.GlobalPosition - rigidBody3D.GlobalBasis.Z, Vector3.Up);
						rigidBody3D.LinearVelocity = rigidBody3D.GlobalBasis.Z * ThrowPower;
						Vector3 zero = Vector3.Zero;
						zero.X = (float)GD.RandRange(0f - RandomSpin.X, RandomSpin.X) + (float)((GD.RandRange(0, 100) >= 50) ? 1 : (-1)) * Spin.X;
						zero.Y = (float)GD.RandRange(0f - RandomSpin.Y, RandomSpin.Y) + (float)((GD.RandRange(0, 100) >= 50) ? 1 : (-1)) * Spin.Y;
						zero.Z = (float)GD.RandRange(0f - RandomSpin.Z, RandomSpin.Z) + (float)((GD.RandRange(0, 100) >= 50) ? 1 : (-1)) * Spin.Z;
						rigidBody3D.AngularVelocity = zero;
						if (entity.InteractableTreasureChestComponent.IsValid())
						{
							entity.InteractableTreasureChestComponent.MakeInteractableImmediately.Value = true;
							entity.InteractableTreasureChestComponent.SeedOffset.Value = treasureIndex;
						}
					}
				}
			}, ThrowDelay * (float)j);
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.FlagPoleItemSpawnComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
