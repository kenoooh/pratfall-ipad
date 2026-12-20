using System.Runtime.CompilerServices;
using Godot;

public static class EcsHelper
{
	public static IEntity GetParentEntity(Node node)
	{
		if (!node.IsValid())
		{
			return null;
		}
		Node current = node.GetParent();
		while (current.IsValid())
		{
			if (current is IEntity result)
			{
				return result;
			}
			current = current.GetParent();
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static IEntity GetEntityRef(ref IEntity entity, Node node)
	{
		if (!entity.IsEntityValid())
		{
			entity = GetParentEntity(node);
		}
		return entity;
	}

	public static T CastEntityTo<T>(IEntity entity) where T : class
	{
		if (!entity.IsEntityValid())
		{
			GD.PushError("Entity is not valid, cast failed");
			return null;
		}
		T obj = entity as T;
		if (obj == null)
		{
			if (entity is Node node)
			{
				GD.PushError($"Entity cast failed:\nEntity {node.Name} is type {entity?.GetType()} and not of type {typeof(T)}");
				return obj;
			}
			GD.PushError($"Entity cast failed:\nEntity {entity} is type {entity?.GetType()} and not of type {typeof(T)}");
		}
		return obj;
	}

	public static void RegisterComponent<T>(T component, IEntity entity) where T : class, IComponent
	{
		if (entity.IsEntityValid())
		{
			entity.Components[(int)component.GetComponentType()] = component;
		}
	}

	public static void RegisterComponent<T>(T component) where T : class, IComponent
	{
		IEntity entity = component.Entity;
		if (entity.IsEntityValid())
		{
			entity.Components[(int)component.GetComponentType()] = component;
		}
	}

	public static T FindComponentRecursive<T>(Node node, bool includeRoot = true) where T : class, IComponent
	{
		if (!node.IsValid())
		{
			return null;
		}
		if (includeRoot && node is T targetNode)
		{
			return targetNode;
		}
		int count = node.GetChildCount();
		for (int i = 0; i < count; i++)
		{
			Node child = node.GetChild(i);
			if (!(child is IEntity))
			{
				T result = FindComponentRecursive<T>(child);
				if (result.IsComponentValid())
				{
					return result;
				}
			}
		}
		return null;
	}

	public static T GetComponentRef<T>(ref T component, Node node, ComponentType componentType) where T : Node, IComponent
	{
		if (!component.IsValid())
		{
			if (node is IEntity entity && entity.Components.TryGetValue((int)componentType, out var foundComponent))
			{
				component = (T)foundComponent;
			}
			if (!component.IsValid())
			{
				component = FindComponentRecursive<T>(node);
			}
		}
		return component;
	}

	public static IComponent GetComponent(IEntity entity, ComponentType componentType)
	{
		return componentType switch
		{
			ComponentType.AlignWithVelocityComponent => entity.AlignWithVelocityComponent, 
			ComponentType.AudioPlayerComponent => entity.AudioPlayerComponent, 
			ComponentType.BallMachineComponent => entity.BallMachineComponent, 
			ComponentType.BallMachineSpawnedComponent => entity.BallMachineSpawnedComponent, 
			ComponentType.BatEatComponent => entity.BatEatComponent, 
			ComponentType.BatExplodeComponent => entity.BatExplodeComponent, 
			ComponentType.BatFlyingMovementComponent => entity.BatFlyingMovementComponent, 
			ComponentType.BatKickComponent => entity.BatKickComponent, 
			ComponentType.BiomeFlagPoleComponent => entity.BiomeFlagPoleComponent, 
			ComponentType.BoneAttachmentSyncComponent => entity.BoneAttachmentSyncComponent, 
			ComponentType.BossHealthComponent => entity.BossHealthComponent, 
			ComponentType.BuriedMineComponent => entity.BuriedMineComponent, 
			ComponentType.CameraShakeComponent => entity.CameraShakeComponent, 
			ComponentType.CameraShakeReceiverComponent => entity.CameraShakeReceiverComponent, 
			ComponentType.ChangeLightOverTimeComponent => entity.ChangeLightOverTimeComponent, 
			ComponentType.ChangeMaterialContinuouslyComponent => entity.ChangeMaterialContinuouslyComponent, 
			ComponentType.CheckpointStatueComponent => entity.CheckpointStatueComponent, 
			ComponentType.ChunkEntityComponent => entity.ChunkEntityComponent, 
			ComponentType.ChunkLoaderComponent => entity.ChunkLoaderComponent, 
			ComponentType.ChunkPhysicsObjectComponent => entity.ChunkPhysicsObjectComponent, 
			ComponentType.CloudRotationComponent => entity.CloudRotationComponent, 
			ComponentType.CollisionSoundComponent => entity.CollisionSoundComponent, 
			ComponentType.ContactListenerComponent => entity.ContactListenerComponent, 
			ComponentType.CoreDamageCrackComponent => entity.CoreDamageCrackComponent, 
			ComponentType.CoreDeathComponent => entity.CoreDeathComponent, 
			ComponentType.CosmeticUnlockVisualizerComponent => entity.CosmeticUnlockVisualizerComponent, 
			ComponentType.CrownFloatComponent => entity.CrownFloatComponent, 
			ComponentType.DeathComponent => entity.DeathComponent, 
			ComponentType.DepthScoreComponent => entity.DepthScoreComponent, 
			ComponentType.DespawnWhenTooFarAwayComponent => entity.DespawnWhenTooFarAwayComponent, 
			ComponentType.DestroyEntityBelowYComponent => entity.DestroyEntityBelowYComponent, 
			ComponentType.DestroyOnDeathComponent => entity.DestroyOnDeathComponent, 
			ComponentType.DestroyWhenOutOfBoundsComponent => entity.DestroyWhenOutOfBoundsComponent, 
			ComponentType.DiggingMineComponent => entity.DiggingMineComponent, 
			ComponentType.DisableVisibilityOnCompatibilityRendererComponent => entity.DisableVisibilityOnCompatibilityRendererComponent, 
			ComponentType.DistanceLightComponent => entity.DistanceLightComponent, 
			ComponentType.DogBarkComponent => entity.DogBarkComponent, 
			ComponentType.EmissiveLightComponent => entity.EmissiveLightComponent, 
			ComponentType.EmitParticlesOnStartComponent => entity.EmitParticlesOnStartComponent, 
			ComponentType.EmoteComponent => entity.EmoteComponent, 
			ComponentType.EnableInteractableOnDugOut => entity.EnableInteractableOnDugOut, 
			ComponentType.EnemySpawnerComponent => entity.EnemySpawnerComponent, 
			ComponentType.ExplosionComponent => entity.ExplosionComponent, 
			ComponentType.ExplosionInstanceComponent => entity.ExplosionInstanceComponent, 
			ComponentType.ExplosionReceiverComponent => entity.ExplosionReceiverComponent, 
			ComponentType.ExtractableComponent => entity.ExtractableComponent, 
			ComponentType.FirstPersonMovementComponent => entity.FirstPersonMovementComponent, 
			ComponentType.FlagPoleItemSpawnComponent => entity.FlagPoleItemSpawnComponent, 
			ComponentType.FlickerLightSizeComponent => entity.FlickerLightSizeComponent, 
			ComponentType.GameOverOnAllPlayersDeadComponent => entity.GameOverOnAllPlayersDeadComponent, 
			ComponentType.GamemodeSignComponent => entity.GamemodeSignComponent, 
			ComponentType.GameplayTagComponent => entity.GameplayTagComponent, 
			ComponentType.GenerateBlobOnContactComponent => entity.GenerateBlobOnContactComponent, 
			ComponentType.GenerateBridgeTrajectoryComponent => entity.GenerateBridgeTrajectoryComponent, 
			ComponentType.GenerateSpikeOnBounceComponent => entity.GenerateSpikeOnBounceComponent, 
			ComponentType.GoalDetectorComponent => entity.GoalDetectorComponent, 
			ComponentType.GoblinMovementComponent => entity.GoblinMovementComponent, 
			ComponentType.GoblinSpawnComponent => entity.GoblinSpawnComponent, 
			ComponentType.GoldCoinComponent => entity.GoldCoinComponent, 
			ComponentType.HalloweenPumpkinGoalComponent => entity.HalloweenPumpkinGoalComponent, 
			ComponentType.HalloweenPumpkinHitComponent => entity.HalloweenPumpkinHitComponent, 
			ComponentType.HalloweenPumpkinObjectHitComponent => entity.HalloweenPumpkinObjectHitComponent, 
			ComponentType.HatFallPropellerComponent => entity.HatFallPropellerComponent, 
			ComponentType.HealOnKillComponent => entity.HealOnKillComponent, 
			ComponentType.HitPointsComponent => entity.HitPointsComponent, 
			ComponentType.HudMarkerComponent => entity.HudMarkerComponent, 
			ComponentType.IconComponent => entity.IconComponent, 
			ComponentType.ImposterReplaceComponent => entity.ImposterReplaceComponent, 
			ComponentType.IncreaseLightIntensityOnCompatibilityRendererComponent => entity.IncreaseLightIntensityOnCompatibilityRendererComponent, 
			ComponentType.IncreaseParticlesOnCompatibilityRendererComponent => entity.IncreaseParticlesOnCompatibilityRendererComponent, 
			ComponentType.InteractableActivateFreezeBootComponent => entity.InteractableActivateFreezeBootComponent, 
			ComponentType.InteractableActivatePlayerBuffComponent => entity.InteractableActivatePlayerBuffComponent, 
			ComponentType.InteractableAudioPlayerComponent => entity.InteractableAudioPlayerComponent, 
			ComponentType.InteractableBatHornComponent => entity.InteractableBatHornComponent, 
			ComponentType.InteractableBatteryComponent => entity.InteractableBatteryComponent, 
			ComponentType.InteractableBounceComponent => entity.InteractableBounceComponent, 
			ComponentType.InteractableBubbleBombComponent => entity.InteractableBubbleBombComponent, 
			ComponentType.InteractableCameraComponent => entity.InteractableCameraComponent, 
			ComponentType.InteractableChameleonBranchComponent => entity.InteractableChameleonBranchComponent, 
			ComponentType.InteractableColliderTrackingComponent => entity.InteractableColliderTrackingComponent, 
			ComponentType.InteractableColorBalloonComponent => entity.InteractableColorBalloonComponent, 
			ComponentType.InteractableComponent => entity.InteractableComponent, 
			ComponentType.InteractableCrownComponent => entity.InteractableCrownComponent, 
			ComponentType.InteractableDogHoleComponent => entity.InteractableDogHoleComponent, 
			ComponentType.InteractableDogPoopComponent => entity.InteractableDogPoopComponent, 
			ComponentType.InteractableDrillLauncherComponent => entity.InteractableDrillLauncherComponent, 
			ComponentType.InteractableDrillerComponent => entity.InteractableDrillerComponent, 
			ComponentType.InteractableEmissionEnergyCurveComponent => entity.InteractableEmissionEnergyCurveComponent, 
			ComponentType.InteractableExplosionComponent => entity.InteractableExplosionComponent, 
			ComponentType.InteractableExtractorComponent => entity.InteractableExtractorComponent, 
			ComponentType.InteractableFeedFoodToPlayer => entity.InteractableFeedFoodToPlayer, 
			ComponentType.InteractableFireworksComponent => entity.InteractableFireworksComponent, 
			ComponentType.InteractableFlareComponent => entity.InteractableFlareComponent, 
			ComponentType.InteractableFoodVoiceModifierComponent => entity.InteractableFoodVoiceModifierComponent, 
			ComponentType.InteractableGrappleHookComponent => entity.InteractableGrappleHookComponent, 
			ComponentType.InteractableGravityComponent => entity.InteractableGravityComponent, 
			ComponentType.InteractableGravityModifierComponent => entity.InteractableGravityModifierComponent, 
			ComponentType.InteractableGrenadeComponent => entity.InteractableGrenadeComponent, 
			ComponentType.InteractableGumballComponent => entity.InteractableGumballComponent, 
			ComponentType.InteractableGunComponent => entity.InteractableGunComponent, 
			ComponentType.InteractableHealthPotionComponent => entity.InteractableHealthPotionComponent, 
			ComponentType.InteractableHitscanGunComponent => entity.InteractableHitscanGunComponent, 
			ComponentType.InteractableHolderComponent => entity.InteractableHolderComponent, 
			ComponentType.InteractableLaserGunComponent => entity.InteractableLaserGunComponent, 
			ComponentType.InteractableLoadLevelComponent => entity.InteractableLoadLevelComponent, 
			ComponentType.InteractableMegaphoneComponent => entity.InteractableMegaphoneComponent, 
			ComponentType.InteractableNodeVisibilityComponent => entity.InteractableNodeVisibilityComponent, 
			ComponentType.InteractableParticleComponent => entity.InteractableParticleComponent, 
			ComponentType.InteractablePickupItemComponent => entity.InteractablePickupItemComponent, 
			ComponentType.InteractablePlaySoundComponent => entity.InteractablePlaySoundComponent, 
			ComponentType.InteractableReviveAllComponent => entity.InteractableReviveAllComponent, 
			ComponentType.InteractableScaleCurveComponent => entity.InteractableScaleCurveComponent, 
			ComponentType.InteractableScoreCounterComponent => entity.InteractableScoreCounterComponent, 
			ComponentType.InteractableScoreCounterRadialComponent => entity.InteractableScoreCounterRadialComponent, 
			ComponentType.InteractableSetUnconsciousComponent => entity.InteractableSetUnconsciousComponent, 
			ComponentType.InteractableShowCharacterEditorComponent => entity.InteractableShowCharacterEditorComponent, 
			ComponentType.InteractableShowInviteOverlayComponent => entity.InteractableShowInviteOverlayComponent, 
			ComponentType.InteractableSpawnerComponent => entity.InteractableSpawnerComponent, 
			ComponentType.InteractableSpinComponent => entity.InteractableSpinComponent, 
			ComponentType.InteractableStartDrillerComponent => entity.InteractableStartDrillerComponent, 
			ComponentType.InteractableTeleporterComponent => entity.InteractableTeleporterComponent, 
			ComponentType.InteractableThumperComponent => entity.InteractableThumperComponent, 
			ComponentType.InteractableTrashcanComponent => entity.InteractableTrashcanComponent, 
			ComponentType.InteractableTreasureChestComponent => entity.InteractableTreasureChestComponent, 
			ComponentType.InteractableUnlockDogBallAchievementComponent => entity.InteractableUnlockDogBallAchievementComponent, 
			ComponentType.InteractableVendingMachineComponent => entity.InteractableVendingMachineComponent, 
			ComponentType.InteractableWinComponent => entity.InteractableWinComponent, 
			ComponentType.InteractableZiplineLauncherComponent => entity.InteractableZiplineLauncherComponent, 
			ComponentType.InteractionComponent => entity.InteractionComponent, 
			ComponentType.InventoryComponent => entity.InventoryComponent, 
			ComponentType.InverseExplosionSnakeComponent => entity.InverseExplosionSnakeComponent, 
			ComponentType.KnockbackOnHitComponent => entity.KnockbackOnHitComponent, 
			ComponentType.LifetimeComponent => entity.LifetimeComponent, 
			ComponentType.LightBlinkComponent => entity.LightBlinkComponent, 
			ComponentType.LineComponent => entity.LineComponent, 
			ComponentType.LoadLevelVolumeComponent => entity.LoadLevelVolumeComponent, 
			ComponentType.LootEffectComponent => entity.LootEffectComponent, 
			ComponentType.MeshRandomizerComponent => entity.MeshRandomizerComponent, 
			ComponentType.NetworkComponent => entity.NetworkComponent, 
			ComponentType.NetworkContactComponent => entity.NetworkContactComponent, 
			ComponentType.NetworkEntitySpawnComponent => entity.NetworkEntitySpawnComponent, 
			ComponentType.NetworkGroupComponent => entity.NetworkGroupComponent, 
			ComponentType.NetworkTransformComponent => entity.NetworkTransformComponent, 
			ComponentType.NetworkVoicePlayerComponent => entity.NetworkVoicePlayerComponent, 
			ComponentType.NoFallDamageAreaComponent => entity.NoFallDamageAreaComponent, 
			ComponentType.NodeRandomizerComponent => entity.NodeRandomizerComponent, 
			ComponentType.ParticleComponent => entity.ParticleComponent, 
			ComponentType.PickaxeHittableComponent => entity.PickaxeHittableComponent, 
			ComponentType.PickaxePlayerColorComponent => entity.PickaxePlayerColorComponent, 
			ComponentType.PickupItemOnDeathComponent => entity.PickupItemOnDeathComponent, 
			ComponentType.PingPlayerColorComponent => entity.PingPlayerColorComponent, 
			ComponentType.PlayAudioOnStartComponent => entity.PlayAudioOnStartComponent, 
			ComponentType.PlayerAdvancedModeComponent => entity.PlayerAdvancedModeComponent, 
			ComponentType.PlayerAmbientParticleComponent => entity.PlayerAmbientParticleComponent, 
			ComponentType.PlayerAnimationComponent => entity.PlayerAnimationComponent, 
			ComponentType.PlayerBuffComponent_Armor => entity.PlayerBuffComponent_Armor, 
			ComponentType.PlayerBuffComponent_AutoWalk => entity.PlayerBuffComponent_AutoWalk, 
			ComponentType.PlayerBuffComponent_BouncyPlayer => entity.PlayerBuffComponent_BouncyPlayer, 
			ComponentType.PlayerBuffComponent_DoubleJump => entity.PlayerBuffComponent_DoubleJump, 
			ComponentType.PlayerBuffComponent_FreezePop => entity.PlayerBuffComponent_FreezePop, 
			ComponentType.PlayerBuffComponent_Glow => entity.PlayerBuffComponent_Glow, 
			ComponentType.PlayerBuffComponent_GrapeJuice => entity.PlayerBuffComponent_GrapeJuice, 
			ComponentType.PlayerBuffComponent_HealOverTime => entity.PlayerBuffComponent_HealOverTime, 
			ComponentType.PlayerBuffComponent_HugeFlares => entity.PlayerBuffComponent_HugeFlares, 
			ComponentType.PlayerBuffComponent_KnockbackResistance => entity.PlayerBuffComponent_KnockbackResistance, 
			ComponentType.PlayerBuffComponent_LowGravity => entity.PlayerBuffComponent_LowGravity, 
			ComponentType.PlayerBuffComponent_Pickaxe_HighSpeed => entity.PlayerBuffComponent_Pickaxe_HighSpeed, 
			ComponentType.PlayerBuffComponent_Pickaxe_OneHit => entity.PlayerBuffComponent_Pickaxe_OneHit, 
			ComponentType.PlayerBuffComponent_PoopGold => entity.PlayerBuffComponent_PoopGold, 
			ComponentType.PlayerCameraComponent => entity.PlayerCameraComponent, 
			ComponentType.PlayerCatchComponent => entity.PlayerCatchComponent, 
			ComponentType.PlayerCheckpointComponent => entity.PlayerCheckpointComponent, 
			ComponentType.PlayerCollisionComponent => entity.PlayerCollisionComponent, 
			ComponentType.PlayerContactDamageComponent => entity.PlayerContactDamageComponent, 
			ComponentType.PlayerCosmeticsComponent => entity.PlayerCosmeticsComponent, 
			ComponentType.PlayerCrownComponent => entity.PlayerCrownComponent, 
			ComponentType.PlayerCrumbleBootComponent => entity.PlayerCrumbleBootComponent, 
			ComponentType.PlayerDamageAreaComponent => entity.PlayerDamageAreaComponent, 
			ComponentType.PlayerDistanceLightComponent => entity.PlayerDistanceLightComponent, 
			ComponentType.PlayerDropAdvantageComponent => entity.PlayerDropAdvantageComponent, 
			ComponentType.PlayerEmoteComponent => entity.PlayerEmoteComponent, 
			ComponentType.PlayerFallDamageComponent => entity.PlayerFallDamageComponent, 
			ComponentType.PlayerGoldAttractorComponent => entity.PlayerGoldAttractorComponent, 
			ComponentType.PlayerGumballComponent => entity.PlayerGumballComponent, 
			ComponentType.PlayerHandSlotComponent => entity.PlayerHandSlotComponent, 
			ComponentType.PlayerHealthComponent => entity.PlayerHealthComponent, 
			ComponentType.PlayerHealthDrainComponent => entity.PlayerHealthDrainComponent, 
			ComponentType.PlayerHonkComponent => entity.PlayerHonkComponent, 
			ComponentType.PlayerJourneyRecordComponent => entity.PlayerJourneyRecordComponent, 
			ComponentType.PlayerLateJoinComponent => entity.PlayerLateJoinComponent, 
			ComponentType.PlayerMaterialBootComponent => entity.PlayerMaterialBootComponent, 
			ComponentType.PlayerMeshComponent => entity.PlayerMeshComponent, 
			ComponentType.PlayerMonitorComponent => entity.PlayerMonitorComponent, 
			ComponentType.PlayerMovementSoundComponent => entity.PlayerMovementSoundComponent, 
			ComponentType.PlayerPickaxeComponent => entity.PlayerPickaxeComponent, 
			ComponentType.PlayerPingingComponent => entity.PlayerPingingComponent, 
			ComponentType.PlayerProgressionComponent => entity.PlayerProgressionComponent, 
			ComponentType.PlayerReviveComponent => entity.PlayerReviveComponent, 
			ComponentType.PlayerSkeletonComponent => entity.PlayerSkeletonComponent, 
			ComponentType.PlayerSlideEffectComponent => entity.PlayerSlideEffectComponent, 
			ComponentType.PlayerSpectateOnDeathComponent => entity.PlayerSpectateOnDeathComponent, 
			ComponentType.PlayerTeleportEffectComponent => entity.PlayerTeleportEffectComponent, 
			ComponentType.PlayerToastComponent => entity.PlayerToastComponent, 
			ComponentType.PlayerUnconsciousComponent => entity.PlayerUnconsciousComponent, 
			ComponentType.ProceduralCaveComponent => entity.ProceduralCaveComponent, 
			ComponentType.ProjectileRagdollComponent => entity.ProjectileRagdollComponent, 
			ComponentType.PuppyColorComponent => entity.PuppyColorComponent, 
			ComponentType.RagdollComponent => entity.RagdollComponent, 
			ComponentType.RagdollPoseInterpolator => entity.RagdollPoseInterpolator, 
			ComponentType.RandomBarkComponent => entity.RandomBarkComponent, 
			ComponentType.RandomScaleSeedPositionComponent => entity.RandomScaleSeedPositionComponent, 
			ComponentType.ReviveOnKillComponent => entity.ReviveOnKillComponent, 
			ComponentType.RotateComponent => entity.RotateComponent, 
			ComponentType.RotateHolderComponent => entity.RotateHolderComponent, 
			ComponentType.ScaleOnStartComponent => entity.ScaleOnStartComponent, 
			ComponentType.ScreenshotComponent => entity.ScreenshotComponent, 
			ComponentType.SetShaderParamOnCompatibilityRendererComponent => entity.SetShaderParamOnCompatibilityRendererComponent, 
			ComponentType.ShakeComponent => entity.ShakeComponent, 
			ComponentType.ShowRandomMeshComponent => entity.ShowRandomMeshComponent, 
			ComponentType.SpawnEntityOnDeathComponent => entity.SpawnEntityOnDeathComponent, 
			ComponentType.SpawnGoldOnDeathComponent => entity.SpawnGoldOnDeathComponent, 
			ComponentType.SpawnGrenadesOnExplosionComponent => entity.SpawnGrenadesOnExplosionComponent, 
			ComponentType.SpawnMeshOnBounceComponent => entity.SpawnMeshOnBounceComponent, 
			ComponentType.SpittingEnemyComponent => entity.SpittingEnemyComponent, 
			ComponentType.StatsRuntimeComponent => entity.StatsRuntimeComponent, 
			ComponentType.StickyComponent => entity.StickyComponent, 
			ComponentType.StunAreaComponent => entity.StunAreaComponent, 
			ComponentType.TalkAnimationBlendComponent => entity.TalkAnimationBlendComponent, 
			ComponentType.TestComponent => entity.TestComponent, 
			ComponentType.ThrowFlareComponent => entity.ThrowFlareComponent, 
			ComponentType.TrackerHatNumberComponent => entity.TrackerHatNumberComponent, 
			ComponentType.TrashableComponent => entity.TrashableComponent, 
			ComponentType.TreasureComponent => entity.TreasureComponent, 
			ComponentType.WaterBubbleComponent => entity.WaterBubbleComponent, 
			ComponentType.WinGameOnDeathComponent => entity.WinGameOnDeathComponent, 
			ComponentType.WorldEnvironmentBlendComponent => entity.WorldEnvironmentBlendComponent, 
			ComponentType.WorldEnvironmentSettingsComponent => entity.WorldEnvironmentSettingsComponent, 
			ComponentType.WormMovementComponent => entity.WormMovementComponent, 
			ComponentType.WormSpawnComponent => entity.WormSpawnComponent, 
			ComponentType.ZiplineComponent => entity.ZiplineComponent, 
			ComponentType.ZiplineUserComponent => entity.ZiplineUserComponent, 
			_ => null, 
		};
	}
}
