using System.Collections.Generic;

public interface IEntity
{
	static int DefaultComponentsDictCapacity = 32;

	Dictionary<int, IComponent> Components { get; }

	AlignWithVelocityComponent AlignWithVelocityComponent { get; }

	AudioPlayerComponent AudioPlayerComponent { get; }

	BallMachineComponent BallMachineComponent { get; }

	BallMachineSpawnedComponent BallMachineSpawnedComponent { get; }

	BatEatComponent BatEatComponent { get; }

	BatExplodeComponent BatExplodeComponent { get; }

	BatFlyingMovementComponent BatFlyingMovementComponent { get; }

	BatKickComponent BatKickComponent { get; }

	BiomeFlagPoleComponent BiomeFlagPoleComponent { get; }

	BoneAttachmentSyncComponent BoneAttachmentSyncComponent { get; }

	BossHealthComponent BossHealthComponent { get; }

	BuriedMineComponent BuriedMineComponent { get; }

	CameraShakeComponent CameraShakeComponent { get; }

	CameraShakeReceiverComponent CameraShakeReceiverComponent { get; }

	ChangeLightOverTimeComponent ChangeLightOverTimeComponent { get; }

	ChangeMaterialContinuouslyComponent ChangeMaterialContinuouslyComponent { get; }

	CheckpointStatueComponent CheckpointStatueComponent { get; }

	ChunkEntityComponent ChunkEntityComponent { get; }

	ChunkLoaderComponent ChunkLoaderComponent { get; }

	ChunkPhysicsObjectComponent ChunkPhysicsObjectComponent { get; }

	CloudRotationComponent CloudRotationComponent { get; }

	CollisionSoundComponent CollisionSoundComponent { get; }

	ContactListenerComponent ContactListenerComponent { get; }

	CoreDamageCrackComponent CoreDamageCrackComponent { get; }

	CoreDeathComponent CoreDeathComponent { get; }

	CosmeticUnlockVisualizerComponent CosmeticUnlockVisualizerComponent { get; }

	CrownFloatComponent CrownFloatComponent { get; }

	DeathComponent DeathComponent { get; }

	DepthScoreComponent DepthScoreComponent { get; }

	DespawnWhenTooFarAwayComponent DespawnWhenTooFarAwayComponent { get; }

	DestroyEntityBelowYComponent DestroyEntityBelowYComponent { get; }

	DestroyOnDeathComponent DestroyOnDeathComponent { get; }

	DestroyWhenOutOfBoundsComponent DestroyWhenOutOfBoundsComponent { get; }

	DiggingMineComponent DiggingMineComponent { get; }

	DisableVisibilityOnCompatibilityRendererComponent DisableVisibilityOnCompatibilityRendererComponent { get; }

	DistanceLightComponent DistanceLightComponent { get; }

	DogBarkComponent DogBarkComponent { get; }

	EmissiveLightComponent EmissiveLightComponent { get; }

	EmitParticlesOnStartComponent EmitParticlesOnStartComponent { get; }

	EmoteComponent EmoteComponent { get; }

	EnableInteractableOnDugOut EnableInteractableOnDugOut { get; }

	EnemySpawnerComponent EnemySpawnerComponent { get; }

	ExplosionComponent ExplosionComponent { get; }

	ExplosionInstanceComponent ExplosionInstanceComponent { get; }

	ExplosionReceiverComponent ExplosionReceiverComponent { get; }

	ExtractableComponent ExtractableComponent { get; }

	FirstPersonMovementComponent FirstPersonMovementComponent { get; }

	FlagPoleItemSpawnComponent FlagPoleItemSpawnComponent { get; }

	FlickerLightSizeComponent FlickerLightSizeComponent { get; }

	GameOverOnAllPlayersDeadComponent GameOverOnAllPlayersDeadComponent { get; }

	GamemodeSignComponent GamemodeSignComponent { get; }

	GameplayTagComponent GameplayTagComponent { get; }

	GenerateBlobOnContactComponent GenerateBlobOnContactComponent { get; }

	GenerateBridgeTrajectoryComponent GenerateBridgeTrajectoryComponent { get; }

	GenerateSpikeOnBounceComponent GenerateSpikeOnBounceComponent { get; }

	GoalDetectorComponent GoalDetectorComponent { get; }

	GoblinMovementComponent GoblinMovementComponent { get; }

	GoblinSpawnComponent GoblinSpawnComponent { get; }

	GoldCoinComponent GoldCoinComponent { get; }

	HalloweenPumpkinGoalComponent HalloweenPumpkinGoalComponent { get; }

	HalloweenPumpkinHitComponent HalloweenPumpkinHitComponent { get; }

	HalloweenPumpkinObjectHitComponent HalloweenPumpkinObjectHitComponent { get; }

	HatFallPropellerComponent HatFallPropellerComponent { get; }

	HealOnKillComponent HealOnKillComponent { get; }

	HitPointsComponent HitPointsComponent { get; }

	HudMarkerComponent HudMarkerComponent { get; }

	IconComponent IconComponent { get; }

	ImposterReplaceComponent ImposterReplaceComponent { get; }

	IncreaseLightIntensityOnCompatibilityRendererComponent IncreaseLightIntensityOnCompatibilityRendererComponent { get; }

	IncreaseParticlesOnCompatibilityRendererComponent IncreaseParticlesOnCompatibilityRendererComponent { get; }

	InteractableActivateFreezeBootComponent InteractableActivateFreezeBootComponent { get; }

	InteractableActivatePlayerBuffComponent InteractableActivatePlayerBuffComponent { get; }

	InteractableAudioPlayerComponent InteractableAudioPlayerComponent { get; }

	InteractableBatHornComponent InteractableBatHornComponent { get; }

	InteractableBatteryComponent InteractableBatteryComponent { get; }

	InteractableBounceComponent InteractableBounceComponent { get; }

	InteractableBubbleBombComponent InteractableBubbleBombComponent { get; }

	InteractableCameraComponent InteractableCameraComponent { get; }

	InteractableChameleonBranchComponent InteractableChameleonBranchComponent { get; }

	InteractableColliderTrackingComponent InteractableColliderTrackingComponent { get; }

	InteractableColorBalloonComponent InteractableColorBalloonComponent { get; }

	InteractableComponent InteractableComponent { get; }

	InteractableCrownComponent InteractableCrownComponent { get; }

	InteractableDogHoleComponent InteractableDogHoleComponent { get; }

	InteractableDogPoopComponent InteractableDogPoopComponent { get; }

	InteractableDrillLauncherComponent InteractableDrillLauncherComponent { get; }

	InteractableDrillerComponent InteractableDrillerComponent { get; }

	InteractableEmissionEnergyCurveComponent InteractableEmissionEnergyCurveComponent { get; }

	InteractableExplosionComponent InteractableExplosionComponent { get; }

	InteractableExtractorComponent InteractableExtractorComponent { get; }

	InteractableFeedFoodToPlayer InteractableFeedFoodToPlayer { get; }

	InteractableFireworksComponent InteractableFireworksComponent { get; }

	InteractableFlareComponent InteractableFlareComponent { get; }

	InteractableFoodVoiceModifierComponent InteractableFoodVoiceModifierComponent { get; }

	InteractableGrappleHookComponent InteractableGrappleHookComponent { get; }

	InteractableGravityComponent InteractableGravityComponent { get; }

	InteractableGravityModifierComponent InteractableGravityModifierComponent { get; }

	InteractableGrenadeComponent InteractableGrenadeComponent { get; }

	InteractableGumballComponent InteractableGumballComponent { get; }

	InteractableGunComponent InteractableGunComponent { get; }

	InteractableHealthPotionComponent InteractableHealthPotionComponent { get; }

	InteractableHitscanGunComponent InteractableHitscanGunComponent { get; }

	InteractableHolderComponent InteractableHolderComponent { get; }

	InteractableLaserGunComponent InteractableLaserGunComponent { get; }

	InteractableLoadLevelComponent InteractableLoadLevelComponent { get; }

	InteractableMegaphoneComponent InteractableMegaphoneComponent { get; }

	InteractableNodeVisibilityComponent InteractableNodeVisibilityComponent { get; }

	InteractableParticleComponent InteractableParticleComponent { get; }

	InteractablePickupItemComponent InteractablePickupItemComponent { get; }

	InteractablePlaySoundComponent InteractablePlaySoundComponent { get; }

	InteractableReviveAllComponent InteractableReviveAllComponent { get; }

	InteractableScaleCurveComponent InteractableScaleCurveComponent { get; }

	InteractableScoreCounterComponent InteractableScoreCounterComponent { get; }

	InteractableScoreCounterRadialComponent InteractableScoreCounterRadialComponent { get; }

	InteractableSetUnconsciousComponent InteractableSetUnconsciousComponent { get; }

	InteractableShowCharacterEditorComponent InteractableShowCharacterEditorComponent { get; }

	InteractableShowInviteOverlayComponent InteractableShowInviteOverlayComponent { get; }

	InteractableSpawnerComponent InteractableSpawnerComponent { get; }

	InteractableSpinComponent InteractableSpinComponent { get; }

	InteractableStartDrillerComponent InteractableStartDrillerComponent { get; }

	InteractableTeleporterComponent InteractableTeleporterComponent { get; }

	InteractableThumperComponent InteractableThumperComponent { get; }

	InteractableTrashcanComponent InteractableTrashcanComponent { get; }

	InteractableTreasureChestComponent InteractableTreasureChestComponent { get; }

	InteractableUnlockDogBallAchievementComponent InteractableUnlockDogBallAchievementComponent { get; }

	InteractableVendingMachineComponent InteractableVendingMachineComponent { get; }

	InteractableWinComponent InteractableWinComponent { get; }

	InteractableZiplineLauncherComponent InteractableZiplineLauncherComponent { get; }

	InteractionComponent InteractionComponent { get; }

	InventoryComponent InventoryComponent { get; }

	InverseExplosionSnakeComponent InverseExplosionSnakeComponent { get; }

	KnockbackOnHitComponent KnockbackOnHitComponent { get; }

	LifetimeComponent LifetimeComponent { get; }

	LightBlinkComponent LightBlinkComponent { get; }

	LineComponent LineComponent { get; }

	LoadLevelVolumeComponent LoadLevelVolumeComponent { get; }

	LootEffectComponent LootEffectComponent { get; }

	MeshRandomizerComponent MeshRandomizerComponent { get; }

	NetworkComponent NetworkComponent { get; }

	NetworkContactComponent NetworkContactComponent { get; }

	NetworkEntitySpawnComponent NetworkEntitySpawnComponent { get; }

	NetworkGroupComponent NetworkGroupComponent { get; }

	NetworkTransformComponent NetworkTransformComponent { get; }

	NetworkVoicePlayerComponent NetworkVoicePlayerComponent { get; }

	NoFallDamageAreaComponent NoFallDamageAreaComponent { get; }

	NodeRandomizerComponent NodeRandomizerComponent { get; }

	ParticleComponent ParticleComponent { get; }

	PickaxeHittableComponent PickaxeHittableComponent { get; }

	PickaxePlayerColorComponent PickaxePlayerColorComponent { get; }

	PickupItemOnDeathComponent PickupItemOnDeathComponent { get; }

	PingPlayerColorComponent PingPlayerColorComponent { get; }

	PlayAudioOnStartComponent PlayAudioOnStartComponent { get; }

	PlayerAdvancedModeComponent PlayerAdvancedModeComponent { get; }

	PlayerAmbientParticleComponent PlayerAmbientParticleComponent { get; }

	PlayerAnimationComponent PlayerAnimationComponent { get; }

	PlayerBuffComponent_Armor PlayerBuffComponent_Armor { get; }

	PlayerBuffComponent_AutoWalk PlayerBuffComponent_AutoWalk { get; }

	PlayerBuffComponent_BouncyPlayer PlayerBuffComponent_BouncyPlayer { get; }

	PlayerBuffComponent_DoubleJump PlayerBuffComponent_DoubleJump { get; }

	PlayerBuffComponent_FreezePop PlayerBuffComponent_FreezePop { get; }

	PlayerBuffComponent_Glow PlayerBuffComponent_Glow { get; }

	PlayerBuffComponent_GrapeJuice PlayerBuffComponent_GrapeJuice { get; }

	PlayerBuffComponent_HealOverTime PlayerBuffComponent_HealOverTime { get; }

	PlayerBuffComponent_HugeFlares PlayerBuffComponent_HugeFlares { get; }

	PlayerBuffComponent_KnockbackResistance PlayerBuffComponent_KnockbackResistance { get; }

	PlayerBuffComponent_LowGravity PlayerBuffComponent_LowGravity { get; }

	PlayerBuffComponent_Pickaxe_HighSpeed PlayerBuffComponent_Pickaxe_HighSpeed { get; }

	PlayerBuffComponent_Pickaxe_OneHit PlayerBuffComponent_Pickaxe_OneHit { get; }

	PlayerBuffComponent_PoopGold PlayerBuffComponent_PoopGold { get; }

	PlayerCameraComponent PlayerCameraComponent { get; }

	PlayerCatchComponent PlayerCatchComponent { get; }

	PlayerCheckpointComponent PlayerCheckpointComponent { get; }

	PlayerCollisionComponent PlayerCollisionComponent { get; }

	PlayerContactDamageComponent PlayerContactDamageComponent { get; }

	PlayerCosmeticsComponent PlayerCosmeticsComponent { get; }

	PlayerCrownComponent PlayerCrownComponent { get; }

	PlayerCrumbleBootComponent PlayerCrumbleBootComponent { get; }

	PlayerDamageAreaComponent PlayerDamageAreaComponent { get; }

	PlayerDistanceLightComponent PlayerDistanceLightComponent { get; }

	PlayerDropAdvantageComponent PlayerDropAdvantageComponent { get; }

	PlayerEmoteComponent PlayerEmoteComponent { get; }

	PlayerFallDamageComponent PlayerFallDamageComponent { get; }

	PlayerGoldAttractorComponent PlayerGoldAttractorComponent { get; }

	PlayerGumballComponent PlayerGumballComponent { get; }

	PlayerHandSlotComponent PlayerHandSlotComponent { get; }

	PlayerHealthComponent PlayerHealthComponent { get; }

	PlayerHealthDrainComponent PlayerHealthDrainComponent { get; }

	PlayerHonkComponent PlayerHonkComponent { get; }

	PlayerJourneyRecordComponent PlayerJourneyRecordComponent { get; }

	PlayerLateJoinComponent PlayerLateJoinComponent { get; }

	PlayerMaterialBootComponent PlayerMaterialBootComponent { get; }

	PlayerMeshComponent PlayerMeshComponent { get; }

	PlayerMonitorComponent PlayerMonitorComponent { get; }

	PlayerMovementSoundComponent PlayerMovementSoundComponent { get; }

	PlayerPickaxeComponent PlayerPickaxeComponent { get; }

	PlayerPingingComponent PlayerPingingComponent { get; }

	PlayerProgressionComponent PlayerProgressionComponent { get; }

	PlayerReviveComponent PlayerReviveComponent { get; }

	PlayerSkeletonComponent PlayerSkeletonComponent { get; }

	PlayerSlideEffectComponent PlayerSlideEffectComponent { get; }

	PlayerSpectateOnDeathComponent PlayerSpectateOnDeathComponent { get; }

	PlayerTeleportEffectComponent PlayerTeleportEffectComponent { get; }

	PlayerToastComponent PlayerToastComponent { get; }

	PlayerUnconsciousComponent PlayerUnconsciousComponent { get; }

	ProceduralCaveComponent ProceduralCaveComponent { get; }

	ProjectileRagdollComponent ProjectileRagdollComponent { get; }

	PuppyColorComponent PuppyColorComponent { get; }

	RagdollComponent RagdollComponent { get; }

	RagdollPoseInterpolator RagdollPoseInterpolator { get; }

	RandomBarkComponent RandomBarkComponent { get; }

	RandomScaleSeedPositionComponent RandomScaleSeedPositionComponent { get; }

	ReviveOnKillComponent ReviveOnKillComponent { get; }

	RotateComponent RotateComponent { get; }

	RotateHolderComponent RotateHolderComponent { get; }

	ScaleOnStartComponent ScaleOnStartComponent { get; }

	ScreenshotComponent ScreenshotComponent { get; }

	SetShaderParamOnCompatibilityRendererComponent SetShaderParamOnCompatibilityRendererComponent { get; }

	ShakeComponent ShakeComponent { get; }

	ShowRandomMeshComponent ShowRandomMeshComponent { get; }

	SpawnEntityOnDeathComponent SpawnEntityOnDeathComponent { get; }

	SpawnGoldOnDeathComponent SpawnGoldOnDeathComponent { get; }

	SpawnGrenadesOnExplosionComponent SpawnGrenadesOnExplosionComponent { get; }

	SpawnMeshOnBounceComponent SpawnMeshOnBounceComponent { get; }

	SpittingEnemyComponent SpittingEnemyComponent { get; }

	StatsRuntimeComponent StatsRuntimeComponent { get; }

	StickyComponent StickyComponent { get; }

	StunAreaComponent StunAreaComponent { get; }

	TalkAnimationBlendComponent TalkAnimationBlendComponent { get; }

	TestComponent TestComponent { get; }

	ThrowFlareComponent ThrowFlareComponent { get; }

	TrackerHatNumberComponent TrackerHatNumberComponent { get; }

	TrashableComponent TrashableComponent { get; }

	TreasureComponent TreasureComponent { get; }

	WaterBubbleComponent WaterBubbleComponent { get; }

	WinGameOnDeathComponent WinGameOnDeathComponent { get; }

	WorldEnvironmentBlendComponent WorldEnvironmentBlendComponent { get; }

	WorldEnvironmentSettingsComponent WorldEnvironmentSettingsComponent { get; }

	WormMovementComponent WormMovementComponent { get; }

	WormSpawnComponent WormSpawnComponent { get; }

	ZiplineComponent ZiplineComponent { get; }

	ZiplineUserComponent ZiplineUserComponent { get; }
}
