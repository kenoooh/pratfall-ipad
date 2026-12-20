using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/entity.svg")]
public partial class CustomGameManager : Node, IEntity, ILifecycleHandler
{
	public struct CustomGameSettingsNetworkEvent : INetworkEvent, ISerializationCallbackReceiver
	{
		public Dictionary<CustomGameSettings, int> Settings;

		public string FixedSeedString;

		public override string ToString()
		{
			return $"CustomGameSettingsNetworkEvent, Count: {Settings?.Count}";
		}

		public void Serialize(ByteBufferWriter writer)
		{
			if (Settings == null)
			{
				writer.Write(0u);
			}
			writer.WritePackedUInt32((uint)Settings.Count);
			foreach (KeyValuePair<CustomGameSettings, int> keyValue in Settings)
			{
				writer.WritePackedUInt32((uint)keyValue.Key);
				writer.WritePackedUInt32((uint)keyValue.Value);
			}
			writer.Write(FixedSeedString);
		}

		public void Deserialize(ByteBufferReader reader)
		{
			uint count = reader.ReadPackedUInt32();
			if (Settings == null)
			{
				Settings = new Dictionary<CustomGameSettings, int>();
			}
			for (int i = 0; i < count; i++)
			{
				uint key = reader.ReadPackedUInt32();
				uint value = reader.ReadPackedUInt32();
				Settings[(CustomGameSettings)key] = (int)value;
			}
			FixedSeedString = reader.ReadString();
		}
	}

	public static CustomGameManager Instance;

	[Export(PropertyHint.None, "")]
	public CustomGamePreset[] Presets;

	[Export(PropertyHint.None, "")]
	public DifficultyMode[] DifficultyModes;

	public static float LowGravity = 4.9f;

	public static float HighFrequencyMultiplier = 3f;

	public static float LowFrequencyMultiplier = 0.25f;

	public static float HighSpeedPickaxeCooldownMultiplier = 0.5f;

	public static float HighSpeedPickaxeAnimationSpeedScale = 2f;

	public static float WormFrequencySpawnIntervalLowMultiplier = 3f;

	public static float WormFrequencySpawnIntervalHighMultiplier = 0.5f;

	public static float WormFrequencyChanceLowMultiplier = 0.5f;

	public static float WormFrequencyChanceHighMultiplier = 2f;

	public static float BiomeLengthMultiplierVeryShort = 0.3f;

	public static float BiomeLengthMultiplierShort = 0.5f;

	public static float BiomeLengthMultiplierLong = 1.5f;

	public static float BiomeLengthMultiplierVeryLong = 3f;

	public static float FallDamageLowMultiplier = 0.75f;

	public static float FallDamageHighMultiplier = 1.5f;

	public Dictionary<CustomGameSettings, int> Settings = new Dictionary<CustomGameSettings, int>();

	public Dictionary<CustomGameSettings, int> ProgressionSettings = new Dictionary<CustomGameSettings, int>();

	public string FixedSeedString = "";

	private NetworkVarByteArray _fullFrameSettings = new NetworkVarByteArray();

	private NetworkVarByteArray _fullFrameProgressionSettings = new NetworkVarByteArray();

	private NetworkVarString _fullFrameSeedString = new NetworkVarString();

	public Action OnSettingsChanged;

	public Action OnSingleSettingChanged;

	private bool _networkDirty;

	private static readonly ByteBufferWriter _bufferWriter = new ByteBufferWriter(512);

	private static readonly ByteBufferReader _bufferReader = new ByteBufferReader(512);

	private AlignWithVelocityComponent __internalAlignWithVelocityComponent;

	private AudioPlayerComponent __internalAudioPlayerComponent;

	private BallMachineComponent __internalBallMachineComponent;

	private BallMachineSpawnedComponent __internalBallMachineSpawnedComponent;

	private BatEatComponent __internalBatEatComponent;

	private BatExplodeComponent __internalBatExplodeComponent;

	private BatFlyingMovementComponent __internalBatFlyingMovementComponent;

	private BatKickComponent __internalBatKickComponent;

	private BiomeFlagPoleComponent __internalBiomeFlagPoleComponent;

	private BoneAttachmentSyncComponent __internalBoneAttachmentSyncComponent;

	private BossHealthComponent __internalBossHealthComponent;

	private BuriedMineComponent __internalBuriedMineComponent;

	private CameraShakeComponent __internalCameraShakeComponent;

	private CameraShakeReceiverComponent __internalCameraShakeReceiverComponent;

	private ChangeLightOverTimeComponent __internalChangeLightOverTimeComponent;

	private ChangeMaterialContinuouslyComponent __internalChangeMaterialContinuouslyComponent;

	private CheckpointStatueComponent __internalCheckpointStatueComponent;

	private ChunkEntityComponent __internalChunkEntityComponent;

	private ChunkLoaderComponent __internalChunkLoaderComponent;

	private ChunkPhysicsObjectComponent __internalChunkPhysicsObjectComponent;

	private CloudRotationComponent __internalCloudRotationComponent;

	private CollisionSoundComponent __internalCollisionSoundComponent;

	private ContactListenerComponent __internalContactListenerComponent;

	private CoreDamageCrackComponent __internalCoreDamageCrackComponent;

	private CoreDeathComponent __internalCoreDeathComponent;

	private CosmeticUnlockVisualizerComponent __internalCosmeticUnlockVisualizerComponent;

	private CrownFloatComponent __internalCrownFloatComponent;

	private DeathComponent __internalDeathComponent;

	private DepthScoreComponent __internalDepthScoreComponent;

	private DespawnWhenTooFarAwayComponent __internalDespawnWhenTooFarAwayComponent;

	private DestroyEntityBelowYComponent __internalDestroyEntityBelowYComponent;

	private DestroyOnDeathComponent __internalDestroyOnDeathComponent;

	private DestroyWhenOutOfBoundsComponent __internalDestroyWhenOutOfBoundsComponent;

	private DiggingMineComponent __internalDiggingMineComponent;

	private DisableVisibilityOnCompatibilityRendererComponent __internalDisableVisibilityOnCompatibilityRendererComponent;

	private DistanceLightComponent __internalDistanceLightComponent;

	private DogBarkComponent __internalDogBarkComponent;

	private EmissiveLightComponent __internalEmissiveLightComponent;

	private EmitParticlesOnStartComponent __internalEmitParticlesOnStartComponent;

	private EmoteComponent __internalEmoteComponent;

	private EnableInteractableOnDugOut __internalEnableInteractableOnDugOut;

	private EnemySpawnerComponent __internalEnemySpawnerComponent;

	private ExplosionComponent __internalExplosionComponent;

	private ExplosionInstanceComponent __internalExplosionInstanceComponent;

	private ExplosionReceiverComponent __internalExplosionReceiverComponent;

	private ExtractableComponent __internalExtractableComponent;

	private FirstPersonMovementComponent __internalFirstPersonMovementComponent;

	private FlagPoleItemSpawnComponent __internalFlagPoleItemSpawnComponent;

	private FlickerLightSizeComponent __internalFlickerLightSizeComponent;

	private GameOverOnAllPlayersDeadComponent __internalGameOverOnAllPlayersDeadComponent;

	private GamemodeSignComponent __internalGamemodeSignComponent;

	private GameplayTagComponent __internalGameplayTagComponent;

	private GenerateBlobOnContactComponent __internalGenerateBlobOnContactComponent;

	private GenerateBridgeTrajectoryComponent __internalGenerateBridgeTrajectoryComponent;

	private GenerateSpikeOnBounceComponent __internalGenerateSpikeOnBounceComponent;

	private GoalDetectorComponent __internalGoalDetectorComponent;

	private GoblinMovementComponent __internalGoblinMovementComponent;

	private GoblinSpawnComponent __internalGoblinSpawnComponent;

	private GoldCoinComponent __internalGoldCoinComponent;

	private HalloweenPumpkinGoalComponent __internalHalloweenPumpkinGoalComponent;

	private HalloweenPumpkinHitComponent __internalHalloweenPumpkinHitComponent;

	private HalloweenPumpkinObjectHitComponent __internalHalloweenPumpkinObjectHitComponent;

	private HatFallPropellerComponent __internalHatFallPropellerComponent;

	private HealOnKillComponent __internalHealOnKillComponent;

	private HitPointsComponent __internalHitPointsComponent;

	private HudMarkerComponent __internalHudMarkerComponent;

	private IconComponent __internalIconComponent;

	private ImposterReplaceComponent __internalImposterReplaceComponent;

	private IncreaseLightIntensityOnCompatibilityRendererComponent __internalIncreaseLightIntensityOnCompatibilityRendererComponent;

	private IncreaseParticlesOnCompatibilityRendererComponent __internalIncreaseParticlesOnCompatibilityRendererComponent;

	private InteractableActivateFreezeBootComponent __internalInteractableActivateFreezeBootComponent;

	private InteractableActivatePlayerBuffComponent __internalInteractableActivatePlayerBuffComponent;

	private InteractableAudioPlayerComponent __internalInteractableAudioPlayerComponent;

	private InteractableBatHornComponent __internalInteractableBatHornComponent;

	private InteractableBatteryComponent __internalInteractableBatteryComponent;

	private InteractableBounceComponent __internalInteractableBounceComponent;

	private InteractableBubbleBombComponent __internalInteractableBubbleBombComponent;

	private InteractableCameraComponent __internalInteractableCameraComponent;

	private InteractableChameleonBranchComponent __internalInteractableChameleonBranchComponent;

	private InteractableColliderTrackingComponent __internalInteractableColliderTrackingComponent;

	private InteractableColorBalloonComponent __internalInteractableColorBalloonComponent;

	private InteractableComponent __internalInteractableComponent;

	private InteractableCrownComponent __internalInteractableCrownComponent;

	private InteractableDogHoleComponent __internalInteractableDogHoleComponent;

	private InteractableDogPoopComponent __internalInteractableDogPoopComponent;

	private InteractableDrillLauncherComponent __internalInteractableDrillLauncherComponent;

	private InteractableDrillerComponent __internalInteractableDrillerComponent;

	private InteractableEmissionEnergyCurveComponent __internalInteractableEmissionEnergyCurveComponent;

	private InteractableExplosionComponent __internalInteractableExplosionComponent;

	private InteractableExtractorComponent __internalInteractableExtractorComponent;

	private InteractableFeedFoodToPlayer __internalInteractableFeedFoodToPlayer;

	private InteractableFireworksComponent __internalInteractableFireworksComponent;

	private InteractableFlareComponent __internalInteractableFlareComponent;

	private InteractableFoodVoiceModifierComponent __internalInteractableFoodVoiceModifierComponent;

	private InteractableGrappleHookComponent __internalInteractableGrappleHookComponent;

	private InteractableGravityComponent __internalInteractableGravityComponent;

	private InteractableGravityModifierComponent __internalInteractableGravityModifierComponent;

	private InteractableGrenadeComponent __internalInteractableGrenadeComponent;

	private InteractableGumballComponent __internalInteractableGumballComponent;

	private InteractableGunComponent __internalInteractableGunComponent;

	private InteractableHealthPotionComponent __internalInteractableHealthPotionComponent;

	private InteractableHitscanGunComponent __internalInteractableHitscanGunComponent;

	private InteractableHolderComponent __internalInteractableHolderComponent;

	private InteractableLaserGunComponent __internalInteractableLaserGunComponent;

	private InteractableLoadLevelComponent __internalInteractableLoadLevelComponent;

	private InteractableMegaphoneComponent __internalInteractableMegaphoneComponent;

	private InteractableNodeVisibilityComponent __internalInteractableNodeVisibilityComponent;

	private InteractableParticleComponent __internalInteractableParticleComponent;

	private InteractablePickupItemComponent __internalInteractablePickupItemComponent;

	private InteractablePlaySoundComponent __internalInteractablePlaySoundComponent;

	private InteractableReviveAllComponent __internalInteractableReviveAllComponent;

	private InteractableScaleCurveComponent __internalInteractableScaleCurveComponent;

	private InteractableScoreCounterComponent __internalInteractableScoreCounterComponent;

	private InteractableScoreCounterRadialComponent __internalInteractableScoreCounterRadialComponent;

	private InteractableSetUnconsciousComponent __internalInteractableSetUnconsciousComponent;

	private InteractableShowCharacterEditorComponent __internalInteractableShowCharacterEditorComponent;

	private InteractableShowInviteOverlayComponent __internalInteractableShowInviteOverlayComponent;

	private InteractableSpawnerComponent __internalInteractableSpawnerComponent;

	private InteractableSpinComponent __internalInteractableSpinComponent;

	private InteractableStartDrillerComponent __internalInteractableStartDrillerComponent;

	private InteractableTeleporterComponent __internalInteractableTeleporterComponent;

	private InteractableThumperComponent __internalInteractableThumperComponent;

	private InteractableTrashcanComponent __internalInteractableTrashcanComponent;

	private InteractableTreasureChestComponent __internalInteractableTreasureChestComponent;

	private InteractableUnlockDogBallAchievementComponent __internalInteractableUnlockDogBallAchievementComponent;

	private InteractableVendingMachineComponent __internalInteractableVendingMachineComponent;

	private InteractableWinComponent __internalInteractableWinComponent;

	private InteractableZiplineLauncherComponent __internalInteractableZiplineLauncherComponent;

	private InteractionComponent __internalInteractionComponent;

	private InventoryComponent __internalInventoryComponent;

	private InverseExplosionSnakeComponent __internalInverseExplosionSnakeComponent;

	private KnockbackOnHitComponent __internalKnockbackOnHitComponent;

	private LifetimeComponent __internalLifetimeComponent;

	private LightBlinkComponent __internalLightBlinkComponent;

	private LineComponent __internalLineComponent;

	private LoadLevelVolumeComponent __internalLoadLevelVolumeComponent;

	private LootEffectComponent __internalLootEffectComponent;

	private MeshRandomizerComponent __internalMeshRandomizerComponent;

	private NetworkComponent __internalNetworkComponent;

	private NetworkContactComponent __internalNetworkContactComponent;

	private NetworkEntitySpawnComponent __internalNetworkEntitySpawnComponent;

	private NetworkGroupComponent __internalNetworkGroupComponent;

	private NetworkTransformComponent __internalNetworkTransformComponent;

	private NetworkVoicePlayerComponent __internalNetworkVoicePlayerComponent;

	private NoFallDamageAreaComponent __internalNoFallDamageAreaComponent;

	private NodeRandomizerComponent __internalNodeRandomizerComponent;

	private ParticleComponent __internalParticleComponent;

	private PickaxeHittableComponent __internalPickaxeHittableComponent;

	private PickaxePlayerColorComponent __internalPickaxePlayerColorComponent;

	private PickupItemOnDeathComponent __internalPickupItemOnDeathComponent;

	private PingPlayerColorComponent __internalPingPlayerColorComponent;

	private PlayAudioOnStartComponent __internalPlayAudioOnStartComponent;

	private PlayerAdvancedModeComponent __internalPlayerAdvancedModeComponent;

	private PlayerAmbientParticleComponent __internalPlayerAmbientParticleComponent;

	private PlayerAnimationComponent __internalPlayerAnimationComponent;

	private PlayerBuffComponent_Armor __internalPlayerBuffComponent_Armor;

	private PlayerBuffComponent_AutoWalk __internalPlayerBuffComponent_AutoWalk;

	private PlayerBuffComponent_BouncyPlayer __internalPlayerBuffComponent_BouncyPlayer;

	private PlayerBuffComponent_DoubleJump __internalPlayerBuffComponent_DoubleJump;

	private PlayerBuffComponent_FreezePop __internalPlayerBuffComponent_FreezePop;

	private PlayerBuffComponent_Glow __internalPlayerBuffComponent_Glow;

	private PlayerBuffComponent_GrapeJuice __internalPlayerBuffComponent_GrapeJuice;

	private PlayerBuffComponent_HealOverTime __internalPlayerBuffComponent_HealOverTime;

	private PlayerBuffComponent_HugeFlares __internalPlayerBuffComponent_HugeFlares;

	private PlayerBuffComponent_KnockbackResistance __internalPlayerBuffComponent_KnockbackResistance;

	private PlayerBuffComponent_LowGravity __internalPlayerBuffComponent_LowGravity;

	private PlayerBuffComponent_Pickaxe_HighSpeed __internalPlayerBuffComponent_Pickaxe_HighSpeed;

	private PlayerBuffComponent_Pickaxe_OneHit __internalPlayerBuffComponent_Pickaxe_OneHit;

	private PlayerBuffComponent_PoopGold __internalPlayerBuffComponent_PoopGold;

	private PlayerCameraComponent __internalPlayerCameraComponent;

	private PlayerCatchComponent __internalPlayerCatchComponent;

	private PlayerCheckpointComponent __internalPlayerCheckpointComponent;

	private PlayerCollisionComponent __internalPlayerCollisionComponent;

	private PlayerContactDamageComponent __internalPlayerContactDamageComponent;

	private PlayerCosmeticsComponent __internalPlayerCosmeticsComponent;

	private PlayerCrownComponent __internalPlayerCrownComponent;

	private PlayerCrumbleBootComponent __internalPlayerCrumbleBootComponent;

	private PlayerDamageAreaComponent __internalPlayerDamageAreaComponent;

	private PlayerDistanceLightComponent __internalPlayerDistanceLightComponent;

	private PlayerDropAdvantageComponent __internalPlayerDropAdvantageComponent;

	private PlayerEmoteComponent __internalPlayerEmoteComponent;

	private PlayerFallDamageComponent __internalPlayerFallDamageComponent;

	private PlayerGoldAttractorComponent __internalPlayerGoldAttractorComponent;

	private PlayerGumballComponent __internalPlayerGumballComponent;

	private PlayerHandSlotComponent __internalPlayerHandSlotComponent;

	private PlayerHealthComponent __internalPlayerHealthComponent;

	private PlayerHealthDrainComponent __internalPlayerHealthDrainComponent;

	private PlayerHonkComponent __internalPlayerHonkComponent;

	private PlayerJourneyRecordComponent __internalPlayerJourneyRecordComponent;

	private PlayerLateJoinComponent __internalPlayerLateJoinComponent;

	private PlayerMaterialBootComponent __internalPlayerMaterialBootComponent;

	private PlayerMeshComponent __internalPlayerMeshComponent;

	private PlayerMonitorComponent __internalPlayerMonitorComponent;

	private PlayerMovementSoundComponent __internalPlayerMovementSoundComponent;

	private PlayerPickaxeComponent __internalPlayerPickaxeComponent;

	private PlayerPingingComponent __internalPlayerPingingComponent;

	private PlayerProgressionComponent __internalPlayerProgressionComponent;

	private PlayerReviveComponent __internalPlayerReviveComponent;

	private PlayerSkeletonComponent __internalPlayerSkeletonComponent;

	private PlayerSlideEffectComponent __internalPlayerSlideEffectComponent;

	private PlayerSpectateOnDeathComponent __internalPlayerSpectateOnDeathComponent;

	private PlayerTeleportEffectComponent __internalPlayerTeleportEffectComponent;

	private PlayerToastComponent __internalPlayerToastComponent;

	private PlayerUnconsciousComponent __internalPlayerUnconsciousComponent;

	private ProceduralCaveComponent __internalProceduralCaveComponent;

	private ProjectileRagdollComponent __internalProjectileRagdollComponent;

	private PuppyColorComponent __internalPuppyColorComponent;

	private RagdollComponent __internalRagdollComponent;

	private RagdollPoseInterpolator __internalRagdollPoseInterpolator;

	private RandomBarkComponent __internalRandomBarkComponent;

	private RandomScaleSeedPositionComponent __internalRandomScaleSeedPositionComponent;

	private ReviveOnKillComponent __internalReviveOnKillComponent;

	private RotateComponent __internalRotateComponent;

	private RotateHolderComponent __internalRotateHolderComponent;

	private ScaleOnStartComponent __internalScaleOnStartComponent;

	private ScreenshotComponent __internalScreenshotComponent;

	private SetShaderParamOnCompatibilityRendererComponent __internalSetShaderParamOnCompatibilityRendererComponent;

	private ShakeComponent __internalShakeComponent;

	private ShowRandomMeshComponent __internalShowRandomMeshComponent;

	private SpawnEntityOnDeathComponent __internalSpawnEntityOnDeathComponent;

	private SpawnGoldOnDeathComponent __internalSpawnGoldOnDeathComponent;

	private SpawnGrenadesOnExplosionComponent __internalSpawnGrenadesOnExplosionComponent;

	private SpawnMeshOnBounceComponent __internalSpawnMeshOnBounceComponent;

	private SpittingEnemyComponent __internalSpittingEnemyComponent;

	private StatsRuntimeComponent __internalStatsRuntimeComponent;

	private StickyComponent __internalStickyComponent;

	private StunAreaComponent __internalStunAreaComponent;

	private TalkAnimationBlendComponent __internalTalkAnimationBlendComponent;

	private TestComponent __internalTestComponent;

	private ThrowFlareComponent __internalThrowFlareComponent;

	private TrackerHatNumberComponent __internalTrackerHatNumberComponent;

	private TrashableComponent __internalTrashableComponent;

	private TreasureComponent __internalTreasureComponent;

	private WaterBubbleComponent __internalWaterBubbleComponent;

	private WinGameOnDeathComponent __internalWinGameOnDeathComponent;

	private WorldEnvironmentBlendComponent __internalWorldEnvironmentBlendComponent;

	private WorldEnvironmentSettingsComponent __internalWorldEnvironmentSettingsComponent;

	private WormMovementComponent __internalWormMovementComponent;

	private WormSpawnComponent __internalWormSpawnComponent;

	private ZiplineComponent __internalZiplineComponent;

	private ZiplineUserComponent __internalZiplineUserComponent;

	public Dictionary<int, IComponent> Components { get; } = new Dictionary<int, IComponent>(IEntity.DefaultComponentsDictCapacity);

	public AlignWithVelocityComponent AlignWithVelocityComponent => EcsHelper.GetComponentRef(ref __internalAlignWithVelocityComponent, this, ComponentType.AlignWithVelocityComponent);

	public AudioPlayerComponent AudioPlayerComponent => EcsHelper.GetComponentRef(ref __internalAudioPlayerComponent, this, ComponentType.AudioPlayerComponent);

	public BallMachineComponent BallMachineComponent => EcsHelper.GetComponentRef(ref __internalBallMachineComponent, this, ComponentType.BallMachineComponent);

	public BallMachineSpawnedComponent BallMachineSpawnedComponent => EcsHelper.GetComponentRef(ref __internalBallMachineSpawnedComponent, this, ComponentType.BallMachineSpawnedComponent);

	public BatEatComponent BatEatComponent => EcsHelper.GetComponentRef(ref __internalBatEatComponent, this, ComponentType.BatEatComponent);

	public BatExplodeComponent BatExplodeComponent => EcsHelper.GetComponentRef(ref __internalBatExplodeComponent, this, ComponentType.BatExplodeComponent);

	public BatFlyingMovementComponent BatFlyingMovementComponent => EcsHelper.GetComponentRef(ref __internalBatFlyingMovementComponent, this, ComponentType.BatFlyingMovementComponent);

	public BatKickComponent BatKickComponent => EcsHelper.GetComponentRef(ref __internalBatKickComponent, this, ComponentType.BatKickComponent);

	public BiomeFlagPoleComponent BiomeFlagPoleComponent => EcsHelper.GetComponentRef(ref __internalBiomeFlagPoleComponent, this, ComponentType.BiomeFlagPoleComponent);

	public BoneAttachmentSyncComponent BoneAttachmentSyncComponent => EcsHelper.GetComponentRef(ref __internalBoneAttachmentSyncComponent, this, ComponentType.BoneAttachmentSyncComponent);

	public BossHealthComponent BossHealthComponent => EcsHelper.GetComponentRef(ref __internalBossHealthComponent, this, ComponentType.BossHealthComponent);

	public BuriedMineComponent BuriedMineComponent => EcsHelper.GetComponentRef(ref __internalBuriedMineComponent, this, ComponentType.BuriedMineComponent);

	public CameraShakeComponent CameraShakeComponent => EcsHelper.GetComponentRef(ref __internalCameraShakeComponent, this, ComponentType.CameraShakeComponent);

	public CameraShakeReceiverComponent CameraShakeReceiverComponent => EcsHelper.GetComponentRef(ref __internalCameraShakeReceiverComponent, this, ComponentType.CameraShakeReceiverComponent);

	public ChangeLightOverTimeComponent ChangeLightOverTimeComponent => EcsHelper.GetComponentRef(ref __internalChangeLightOverTimeComponent, this, ComponentType.ChangeLightOverTimeComponent);

	public ChangeMaterialContinuouslyComponent ChangeMaterialContinuouslyComponent => EcsHelper.GetComponentRef(ref __internalChangeMaterialContinuouslyComponent, this, ComponentType.ChangeMaterialContinuouslyComponent);

	public CheckpointStatueComponent CheckpointStatueComponent => EcsHelper.GetComponentRef(ref __internalCheckpointStatueComponent, this, ComponentType.CheckpointStatueComponent);

	public ChunkEntityComponent ChunkEntityComponent => EcsHelper.GetComponentRef(ref __internalChunkEntityComponent, this, ComponentType.ChunkEntityComponent);

	public ChunkLoaderComponent ChunkLoaderComponent => EcsHelper.GetComponentRef(ref __internalChunkLoaderComponent, this, ComponentType.ChunkLoaderComponent);

	public ChunkPhysicsObjectComponent ChunkPhysicsObjectComponent => EcsHelper.GetComponentRef(ref __internalChunkPhysicsObjectComponent, this, ComponentType.ChunkPhysicsObjectComponent);

	public CloudRotationComponent CloudRotationComponent => EcsHelper.GetComponentRef(ref __internalCloudRotationComponent, this, ComponentType.CloudRotationComponent);

	public CollisionSoundComponent CollisionSoundComponent => EcsHelper.GetComponentRef(ref __internalCollisionSoundComponent, this, ComponentType.CollisionSoundComponent);

	public ContactListenerComponent ContactListenerComponent => EcsHelper.GetComponentRef(ref __internalContactListenerComponent, this, ComponentType.ContactListenerComponent);

	public CoreDamageCrackComponent CoreDamageCrackComponent => EcsHelper.GetComponentRef(ref __internalCoreDamageCrackComponent, this, ComponentType.CoreDamageCrackComponent);

	public CoreDeathComponent CoreDeathComponent => EcsHelper.GetComponentRef(ref __internalCoreDeathComponent, this, ComponentType.CoreDeathComponent);

	public CosmeticUnlockVisualizerComponent CosmeticUnlockVisualizerComponent => EcsHelper.GetComponentRef(ref __internalCosmeticUnlockVisualizerComponent, this, ComponentType.CosmeticUnlockVisualizerComponent);

	public CrownFloatComponent CrownFloatComponent => EcsHelper.GetComponentRef(ref __internalCrownFloatComponent, this, ComponentType.CrownFloatComponent);

	public DeathComponent DeathComponent => EcsHelper.GetComponentRef(ref __internalDeathComponent, this, ComponentType.DeathComponent);

	public DepthScoreComponent DepthScoreComponent => EcsHelper.GetComponentRef(ref __internalDepthScoreComponent, this, ComponentType.DepthScoreComponent);

	public DespawnWhenTooFarAwayComponent DespawnWhenTooFarAwayComponent => EcsHelper.GetComponentRef(ref __internalDespawnWhenTooFarAwayComponent, this, ComponentType.DespawnWhenTooFarAwayComponent);

	public DestroyEntityBelowYComponent DestroyEntityBelowYComponent => EcsHelper.GetComponentRef(ref __internalDestroyEntityBelowYComponent, this, ComponentType.DestroyEntityBelowYComponent);

	public DestroyOnDeathComponent DestroyOnDeathComponent => EcsHelper.GetComponentRef(ref __internalDestroyOnDeathComponent, this, ComponentType.DestroyOnDeathComponent);

	public DestroyWhenOutOfBoundsComponent DestroyWhenOutOfBoundsComponent => EcsHelper.GetComponentRef(ref __internalDestroyWhenOutOfBoundsComponent, this, ComponentType.DestroyWhenOutOfBoundsComponent);

	public DiggingMineComponent DiggingMineComponent => EcsHelper.GetComponentRef(ref __internalDiggingMineComponent, this, ComponentType.DiggingMineComponent);

	public DisableVisibilityOnCompatibilityRendererComponent DisableVisibilityOnCompatibilityRendererComponent => EcsHelper.GetComponentRef(ref __internalDisableVisibilityOnCompatibilityRendererComponent, this, ComponentType.DisableVisibilityOnCompatibilityRendererComponent);

	public DistanceLightComponent DistanceLightComponent => EcsHelper.GetComponentRef(ref __internalDistanceLightComponent, this, ComponentType.DistanceLightComponent);

	public DogBarkComponent DogBarkComponent => EcsHelper.GetComponentRef(ref __internalDogBarkComponent, this, ComponentType.DogBarkComponent);

	public EmissiveLightComponent EmissiveLightComponent => EcsHelper.GetComponentRef(ref __internalEmissiveLightComponent, this, ComponentType.EmissiveLightComponent);

	public EmitParticlesOnStartComponent EmitParticlesOnStartComponent => EcsHelper.GetComponentRef(ref __internalEmitParticlesOnStartComponent, this, ComponentType.EmitParticlesOnStartComponent);

	public EmoteComponent EmoteComponent => EcsHelper.GetComponentRef(ref __internalEmoteComponent, this, ComponentType.EmoteComponent);

	public EnableInteractableOnDugOut EnableInteractableOnDugOut => EcsHelper.GetComponentRef(ref __internalEnableInteractableOnDugOut, this, ComponentType.EnableInteractableOnDugOut);

	public EnemySpawnerComponent EnemySpawnerComponent => EcsHelper.GetComponentRef(ref __internalEnemySpawnerComponent, this, ComponentType.EnemySpawnerComponent);

	public ExplosionComponent ExplosionComponent => EcsHelper.GetComponentRef(ref __internalExplosionComponent, this, ComponentType.ExplosionComponent);

	public ExplosionInstanceComponent ExplosionInstanceComponent => EcsHelper.GetComponentRef(ref __internalExplosionInstanceComponent, this, ComponentType.ExplosionInstanceComponent);

	public ExplosionReceiverComponent ExplosionReceiverComponent => EcsHelper.GetComponentRef(ref __internalExplosionReceiverComponent, this, ComponentType.ExplosionReceiverComponent);

	public ExtractableComponent ExtractableComponent => EcsHelper.GetComponentRef(ref __internalExtractableComponent, this, ComponentType.ExtractableComponent);

	public FirstPersonMovementComponent FirstPersonMovementComponent => EcsHelper.GetComponentRef(ref __internalFirstPersonMovementComponent, this, ComponentType.FirstPersonMovementComponent);

	public FlagPoleItemSpawnComponent FlagPoleItemSpawnComponent => EcsHelper.GetComponentRef(ref __internalFlagPoleItemSpawnComponent, this, ComponentType.FlagPoleItemSpawnComponent);

	public FlickerLightSizeComponent FlickerLightSizeComponent => EcsHelper.GetComponentRef(ref __internalFlickerLightSizeComponent, this, ComponentType.FlickerLightSizeComponent);

	public GameOverOnAllPlayersDeadComponent GameOverOnAllPlayersDeadComponent => EcsHelper.GetComponentRef(ref __internalGameOverOnAllPlayersDeadComponent, this, ComponentType.GameOverOnAllPlayersDeadComponent);

	public GamemodeSignComponent GamemodeSignComponent => EcsHelper.GetComponentRef(ref __internalGamemodeSignComponent, this, ComponentType.GamemodeSignComponent);

	public GameplayTagComponent GameplayTagComponent => EcsHelper.GetComponentRef(ref __internalGameplayTagComponent, this, ComponentType.GameplayTagComponent);

	public GenerateBlobOnContactComponent GenerateBlobOnContactComponent => EcsHelper.GetComponentRef(ref __internalGenerateBlobOnContactComponent, this, ComponentType.GenerateBlobOnContactComponent);

	public GenerateBridgeTrajectoryComponent GenerateBridgeTrajectoryComponent => EcsHelper.GetComponentRef(ref __internalGenerateBridgeTrajectoryComponent, this, ComponentType.GenerateBridgeTrajectoryComponent);

	public GenerateSpikeOnBounceComponent GenerateSpikeOnBounceComponent => EcsHelper.GetComponentRef(ref __internalGenerateSpikeOnBounceComponent, this, ComponentType.GenerateSpikeOnBounceComponent);

	public GoalDetectorComponent GoalDetectorComponent => EcsHelper.GetComponentRef(ref __internalGoalDetectorComponent, this, ComponentType.GoalDetectorComponent);

	public GoblinMovementComponent GoblinMovementComponent => EcsHelper.GetComponentRef(ref __internalGoblinMovementComponent, this, ComponentType.GoblinMovementComponent);

	public GoblinSpawnComponent GoblinSpawnComponent => EcsHelper.GetComponentRef(ref __internalGoblinSpawnComponent, this, ComponentType.GoblinSpawnComponent);

	public GoldCoinComponent GoldCoinComponent => EcsHelper.GetComponentRef(ref __internalGoldCoinComponent, this, ComponentType.GoldCoinComponent);

	public HalloweenPumpkinGoalComponent HalloweenPumpkinGoalComponent => EcsHelper.GetComponentRef(ref __internalHalloweenPumpkinGoalComponent, this, ComponentType.HalloweenPumpkinGoalComponent);

	public HalloweenPumpkinHitComponent HalloweenPumpkinHitComponent => EcsHelper.GetComponentRef(ref __internalHalloweenPumpkinHitComponent, this, ComponentType.HalloweenPumpkinHitComponent);

	public HalloweenPumpkinObjectHitComponent HalloweenPumpkinObjectHitComponent => EcsHelper.GetComponentRef(ref __internalHalloweenPumpkinObjectHitComponent, this, ComponentType.HalloweenPumpkinObjectHitComponent);

	public HatFallPropellerComponent HatFallPropellerComponent => EcsHelper.GetComponentRef(ref __internalHatFallPropellerComponent, this, ComponentType.HatFallPropellerComponent);

	public HealOnKillComponent HealOnKillComponent => EcsHelper.GetComponentRef(ref __internalHealOnKillComponent, this, ComponentType.HealOnKillComponent);

	public HitPointsComponent HitPointsComponent => EcsHelper.GetComponentRef(ref __internalHitPointsComponent, this, ComponentType.HitPointsComponent);

	public HudMarkerComponent HudMarkerComponent => EcsHelper.GetComponentRef(ref __internalHudMarkerComponent, this, ComponentType.HudMarkerComponent);

	public IconComponent IconComponent => EcsHelper.GetComponentRef(ref __internalIconComponent, this, ComponentType.IconComponent);

	public ImposterReplaceComponent ImposterReplaceComponent => EcsHelper.GetComponentRef(ref __internalImposterReplaceComponent, this, ComponentType.ImposterReplaceComponent);

	public IncreaseLightIntensityOnCompatibilityRendererComponent IncreaseLightIntensityOnCompatibilityRendererComponent => EcsHelper.GetComponentRef(ref __internalIncreaseLightIntensityOnCompatibilityRendererComponent, this, ComponentType.IncreaseLightIntensityOnCompatibilityRendererComponent);

	public IncreaseParticlesOnCompatibilityRendererComponent IncreaseParticlesOnCompatibilityRendererComponent => EcsHelper.GetComponentRef(ref __internalIncreaseParticlesOnCompatibilityRendererComponent, this, ComponentType.IncreaseParticlesOnCompatibilityRendererComponent);

	public InteractableActivateFreezeBootComponent InteractableActivateFreezeBootComponent => EcsHelper.GetComponentRef(ref __internalInteractableActivateFreezeBootComponent, this, ComponentType.InteractableActivateFreezeBootComponent);

	public InteractableActivatePlayerBuffComponent InteractableActivatePlayerBuffComponent => EcsHelper.GetComponentRef(ref __internalInteractableActivatePlayerBuffComponent, this, ComponentType.InteractableActivatePlayerBuffComponent);

	public InteractableAudioPlayerComponent InteractableAudioPlayerComponent => EcsHelper.GetComponentRef(ref __internalInteractableAudioPlayerComponent, this, ComponentType.InteractableAudioPlayerComponent);

	public InteractableBatHornComponent InteractableBatHornComponent => EcsHelper.GetComponentRef(ref __internalInteractableBatHornComponent, this, ComponentType.InteractableBatHornComponent);

	public InteractableBatteryComponent InteractableBatteryComponent => EcsHelper.GetComponentRef(ref __internalInteractableBatteryComponent, this, ComponentType.InteractableBatteryComponent);

	public InteractableBounceComponent InteractableBounceComponent => EcsHelper.GetComponentRef(ref __internalInteractableBounceComponent, this, ComponentType.InteractableBounceComponent);

	public InteractableBubbleBombComponent InteractableBubbleBombComponent => EcsHelper.GetComponentRef(ref __internalInteractableBubbleBombComponent, this, ComponentType.InteractableBubbleBombComponent);

	public InteractableCameraComponent InteractableCameraComponent => EcsHelper.GetComponentRef(ref __internalInteractableCameraComponent, this, ComponentType.InteractableCameraComponent);

	public InteractableChameleonBranchComponent InteractableChameleonBranchComponent => EcsHelper.GetComponentRef(ref __internalInteractableChameleonBranchComponent, this, ComponentType.InteractableChameleonBranchComponent);

	public InteractableColliderTrackingComponent InteractableColliderTrackingComponent => EcsHelper.GetComponentRef(ref __internalInteractableColliderTrackingComponent, this, ComponentType.InteractableColliderTrackingComponent);

	public InteractableColorBalloonComponent InteractableColorBalloonComponent => EcsHelper.GetComponentRef(ref __internalInteractableColorBalloonComponent, this, ComponentType.InteractableColorBalloonComponent);

	public InteractableComponent InteractableComponent => EcsHelper.GetComponentRef(ref __internalInteractableComponent, this, ComponentType.InteractableComponent);

	public InteractableCrownComponent InteractableCrownComponent => EcsHelper.GetComponentRef(ref __internalInteractableCrownComponent, this, ComponentType.InteractableCrownComponent);

	public InteractableDogHoleComponent InteractableDogHoleComponent => EcsHelper.GetComponentRef(ref __internalInteractableDogHoleComponent, this, ComponentType.InteractableDogHoleComponent);

	public InteractableDogPoopComponent InteractableDogPoopComponent => EcsHelper.GetComponentRef(ref __internalInteractableDogPoopComponent, this, ComponentType.InteractableDogPoopComponent);

	public InteractableDrillLauncherComponent InteractableDrillLauncherComponent => EcsHelper.GetComponentRef(ref __internalInteractableDrillLauncherComponent, this, ComponentType.InteractableDrillLauncherComponent);

	public InteractableDrillerComponent InteractableDrillerComponent => EcsHelper.GetComponentRef(ref __internalInteractableDrillerComponent, this, ComponentType.InteractableDrillerComponent);

	public InteractableEmissionEnergyCurveComponent InteractableEmissionEnergyCurveComponent => EcsHelper.GetComponentRef(ref __internalInteractableEmissionEnergyCurveComponent, this, ComponentType.InteractableEmissionEnergyCurveComponent);

	public InteractableExplosionComponent InteractableExplosionComponent => EcsHelper.GetComponentRef(ref __internalInteractableExplosionComponent, this, ComponentType.InteractableExplosionComponent);

	public InteractableExtractorComponent InteractableExtractorComponent => EcsHelper.GetComponentRef(ref __internalInteractableExtractorComponent, this, ComponentType.InteractableExtractorComponent);

	public InteractableFeedFoodToPlayer InteractableFeedFoodToPlayer => EcsHelper.GetComponentRef(ref __internalInteractableFeedFoodToPlayer, this, ComponentType.InteractableFeedFoodToPlayer);

	public InteractableFireworksComponent InteractableFireworksComponent => EcsHelper.GetComponentRef(ref __internalInteractableFireworksComponent, this, ComponentType.InteractableFireworksComponent);

	public InteractableFlareComponent InteractableFlareComponent => EcsHelper.GetComponentRef(ref __internalInteractableFlareComponent, this, ComponentType.InteractableFlareComponent);

	public InteractableFoodVoiceModifierComponent InteractableFoodVoiceModifierComponent => EcsHelper.GetComponentRef(ref __internalInteractableFoodVoiceModifierComponent, this, ComponentType.InteractableFoodVoiceModifierComponent);

	public InteractableGrappleHookComponent InteractableGrappleHookComponent => EcsHelper.GetComponentRef(ref __internalInteractableGrappleHookComponent, this, ComponentType.InteractableGrappleHookComponent);

	public InteractableGravityComponent InteractableGravityComponent => EcsHelper.GetComponentRef(ref __internalInteractableGravityComponent, this, ComponentType.InteractableGravityComponent);

	public InteractableGravityModifierComponent InteractableGravityModifierComponent => EcsHelper.GetComponentRef(ref __internalInteractableGravityModifierComponent, this, ComponentType.InteractableGravityModifierComponent);

	public InteractableGrenadeComponent InteractableGrenadeComponent => EcsHelper.GetComponentRef(ref __internalInteractableGrenadeComponent, this, ComponentType.InteractableGrenadeComponent);

	public InteractableGumballComponent InteractableGumballComponent => EcsHelper.GetComponentRef(ref __internalInteractableGumballComponent, this, ComponentType.InteractableGumballComponent);

	public InteractableGunComponent InteractableGunComponent => EcsHelper.GetComponentRef(ref __internalInteractableGunComponent, this, ComponentType.InteractableGunComponent);

	public InteractableHealthPotionComponent InteractableHealthPotionComponent => EcsHelper.GetComponentRef(ref __internalInteractableHealthPotionComponent, this, ComponentType.InteractableHealthPotionComponent);

	public InteractableHitscanGunComponent InteractableHitscanGunComponent => EcsHelper.GetComponentRef(ref __internalInteractableHitscanGunComponent, this, ComponentType.InteractableHitscanGunComponent);

	public InteractableHolderComponent InteractableHolderComponent => EcsHelper.GetComponentRef(ref __internalInteractableHolderComponent, this, ComponentType.InteractableHolderComponent);

	public InteractableLaserGunComponent InteractableLaserGunComponent => EcsHelper.GetComponentRef(ref __internalInteractableLaserGunComponent, this, ComponentType.InteractableLaserGunComponent);

	public InteractableLoadLevelComponent InteractableLoadLevelComponent => EcsHelper.GetComponentRef(ref __internalInteractableLoadLevelComponent, this, ComponentType.InteractableLoadLevelComponent);

	public InteractableMegaphoneComponent InteractableMegaphoneComponent => EcsHelper.GetComponentRef(ref __internalInteractableMegaphoneComponent, this, ComponentType.InteractableMegaphoneComponent);

	public InteractableNodeVisibilityComponent InteractableNodeVisibilityComponent => EcsHelper.GetComponentRef(ref __internalInteractableNodeVisibilityComponent, this, ComponentType.InteractableNodeVisibilityComponent);

	public InteractableParticleComponent InteractableParticleComponent => EcsHelper.GetComponentRef(ref __internalInteractableParticleComponent, this, ComponentType.InteractableParticleComponent);

	public InteractablePickupItemComponent InteractablePickupItemComponent => EcsHelper.GetComponentRef(ref __internalInteractablePickupItemComponent, this, ComponentType.InteractablePickupItemComponent);

	public InteractablePlaySoundComponent InteractablePlaySoundComponent => EcsHelper.GetComponentRef(ref __internalInteractablePlaySoundComponent, this, ComponentType.InteractablePlaySoundComponent);

	public InteractableReviveAllComponent InteractableReviveAllComponent => EcsHelper.GetComponentRef(ref __internalInteractableReviveAllComponent, this, ComponentType.InteractableReviveAllComponent);

	public InteractableScaleCurveComponent InteractableScaleCurveComponent => EcsHelper.GetComponentRef(ref __internalInteractableScaleCurveComponent, this, ComponentType.InteractableScaleCurveComponent);

	public InteractableScoreCounterComponent InteractableScoreCounterComponent => EcsHelper.GetComponentRef(ref __internalInteractableScoreCounterComponent, this, ComponentType.InteractableScoreCounterComponent);

	public InteractableScoreCounterRadialComponent InteractableScoreCounterRadialComponent => EcsHelper.GetComponentRef(ref __internalInteractableScoreCounterRadialComponent, this, ComponentType.InteractableScoreCounterRadialComponent);

	public InteractableSetUnconsciousComponent InteractableSetUnconsciousComponent => EcsHelper.GetComponentRef(ref __internalInteractableSetUnconsciousComponent, this, ComponentType.InteractableSetUnconsciousComponent);

	public InteractableShowCharacterEditorComponent InteractableShowCharacterEditorComponent => EcsHelper.GetComponentRef(ref __internalInteractableShowCharacterEditorComponent, this, ComponentType.InteractableShowCharacterEditorComponent);

	public InteractableShowInviteOverlayComponent InteractableShowInviteOverlayComponent => EcsHelper.GetComponentRef(ref __internalInteractableShowInviteOverlayComponent, this, ComponentType.InteractableShowInviteOverlayComponent);

	public InteractableSpawnerComponent InteractableSpawnerComponent => EcsHelper.GetComponentRef(ref __internalInteractableSpawnerComponent, this, ComponentType.InteractableSpawnerComponent);

	public InteractableSpinComponent InteractableSpinComponent => EcsHelper.GetComponentRef(ref __internalInteractableSpinComponent, this, ComponentType.InteractableSpinComponent);

	public InteractableStartDrillerComponent InteractableStartDrillerComponent => EcsHelper.GetComponentRef(ref __internalInteractableStartDrillerComponent, this, ComponentType.InteractableStartDrillerComponent);

	public InteractableTeleporterComponent InteractableTeleporterComponent => EcsHelper.GetComponentRef(ref __internalInteractableTeleporterComponent, this, ComponentType.InteractableTeleporterComponent);

	public InteractableThumperComponent InteractableThumperComponent => EcsHelper.GetComponentRef(ref __internalInteractableThumperComponent, this, ComponentType.InteractableThumperComponent);

	public InteractableTrashcanComponent InteractableTrashcanComponent => EcsHelper.GetComponentRef(ref __internalInteractableTrashcanComponent, this, ComponentType.InteractableTrashcanComponent);

	public InteractableTreasureChestComponent InteractableTreasureChestComponent => EcsHelper.GetComponentRef(ref __internalInteractableTreasureChestComponent, this, ComponentType.InteractableTreasureChestComponent);

	public InteractableUnlockDogBallAchievementComponent InteractableUnlockDogBallAchievementComponent => EcsHelper.GetComponentRef(ref __internalInteractableUnlockDogBallAchievementComponent, this, ComponentType.InteractableUnlockDogBallAchievementComponent);

	public InteractableVendingMachineComponent InteractableVendingMachineComponent => EcsHelper.GetComponentRef(ref __internalInteractableVendingMachineComponent, this, ComponentType.InteractableVendingMachineComponent);

	public InteractableWinComponent InteractableWinComponent => EcsHelper.GetComponentRef(ref __internalInteractableWinComponent, this, ComponentType.InteractableWinComponent);

	public InteractableZiplineLauncherComponent InteractableZiplineLauncherComponent => EcsHelper.GetComponentRef(ref __internalInteractableZiplineLauncherComponent, this, ComponentType.InteractableZiplineLauncherComponent);

	public InteractionComponent InteractionComponent => EcsHelper.GetComponentRef(ref __internalInteractionComponent, this, ComponentType.InteractionComponent);

	public InventoryComponent InventoryComponent => EcsHelper.GetComponentRef(ref __internalInventoryComponent, this, ComponentType.InventoryComponent);

	public InverseExplosionSnakeComponent InverseExplosionSnakeComponent => EcsHelper.GetComponentRef(ref __internalInverseExplosionSnakeComponent, this, ComponentType.InverseExplosionSnakeComponent);

	public KnockbackOnHitComponent KnockbackOnHitComponent => EcsHelper.GetComponentRef(ref __internalKnockbackOnHitComponent, this, ComponentType.KnockbackOnHitComponent);

	public LifetimeComponent LifetimeComponent => EcsHelper.GetComponentRef(ref __internalLifetimeComponent, this, ComponentType.LifetimeComponent);

	public LightBlinkComponent LightBlinkComponent => EcsHelper.GetComponentRef(ref __internalLightBlinkComponent, this, ComponentType.LightBlinkComponent);

	public LineComponent LineComponent => EcsHelper.GetComponentRef(ref __internalLineComponent, this, ComponentType.LineComponent);

	public LoadLevelVolumeComponent LoadLevelVolumeComponent => EcsHelper.GetComponentRef(ref __internalLoadLevelVolumeComponent, this, ComponentType.LoadLevelVolumeComponent);

	public LootEffectComponent LootEffectComponent => EcsHelper.GetComponentRef(ref __internalLootEffectComponent, this, ComponentType.LootEffectComponent);

	public MeshRandomizerComponent MeshRandomizerComponent => EcsHelper.GetComponentRef(ref __internalMeshRandomizerComponent, this, ComponentType.MeshRandomizerComponent);

	public NetworkComponent NetworkComponent => EcsHelper.GetComponentRef(ref __internalNetworkComponent, this, ComponentType.NetworkComponent);

	public NetworkContactComponent NetworkContactComponent => EcsHelper.GetComponentRef(ref __internalNetworkContactComponent, this, ComponentType.NetworkContactComponent);

	public NetworkEntitySpawnComponent NetworkEntitySpawnComponent => EcsHelper.GetComponentRef(ref __internalNetworkEntitySpawnComponent, this, ComponentType.NetworkEntitySpawnComponent);

	public NetworkGroupComponent NetworkGroupComponent => EcsHelper.GetComponentRef(ref __internalNetworkGroupComponent, this, ComponentType.NetworkGroupComponent);

	public NetworkTransformComponent NetworkTransformComponent => EcsHelper.GetComponentRef(ref __internalNetworkTransformComponent, this, ComponentType.NetworkTransformComponent);

	public NetworkVoicePlayerComponent NetworkVoicePlayerComponent => EcsHelper.GetComponentRef(ref __internalNetworkVoicePlayerComponent, this, ComponentType.NetworkVoicePlayerComponent);

	public NoFallDamageAreaComponent NoFallDamageAreaComponent => EcsHelper.GetComponentRef(ref __internalNoFallDamageAreaComponent, this, ComponentType.NoFallDamageAreaComponent);

	public NodeRandomizerComponent NodeRandomizerComponent => EcsHelper.GetComponentRef(ref __internalNodeRandomizerComponent, this, ComponentType.NodeRandomizerComponent);

	public ParticleComponent ParticleComponent => EcsHelper.GetComponentRef(ref __internalParticleComponent, this, ComponentType.ParticleComponent);

	public PickaxeHittableComponent PickaxeHittableComponent => EcsHelper.GetComponentRef(ref __internalPickaxeHittableComponent, this, ComponentType.PickaxeHittableComponent);

	public PickaxePlayerColorComponent PickaxePlayerColorComponent => EcsHelper.GetComponentRef(ref __internalPickaxePlayerColorComponent, this, ComponentType.PickaxePlayerColorComponent);

	public PickupItemOnDeathComponent PickupItemOnDeathComponent => EcsHelper.GetComponentRef(ref __internalPickupItemOnDeathComponent, this, ComponentType.PickupItemOnDeathComponent);

	public PingPlayerColorComponent PingPlayerColorComponent => EcsHelper.GetComponentRef(ref __internalPingPlayerColorComponent, this, ComponentType.PingPlayerColorComponent);

	public PlayAudioOnStartComponent PlayAudioOnStartComponent => EcsHelper.GetComponentRef(ref __internalPlayAudioOnStartComponent, this, ComponentType.PlayAudioOnStartComponent);

	public PlayerAdvancedModeComponent PlayerAdvancedModeComponent => EcsHelper.GetComponentRef(ref __internalPlayerAdvancedModeComponent, this, ComponentType.PlayerAdvancedModeComponent);

	public PlayerAmbientParticleComponent PlayerAmbientParticleComponent => EcsHelper.GetComponentRef(ref __internalPlayerAmbientParticleComponent, this, ComponentType.PlayerAmbientParticleComponent);

	public PlayerAnimationComponent PlayerAnimationComponent => EcsHelper.GetComponentRef(ref __internalPlayerAnimationComponent, this, ComponentType.PlayerAnimationComponent);

	public PlayerBuffComponent_Armor PlayerBuffComponent_Armor => EcsHelper.GetComponentRef(ref __internalPlayerBuffComponent_Armor, this, ComponentType.PlayerBuffComponent_Armor);

	public PlayerBuffComponent_AutoWalk PlayerBuffComponent_AutoWalk => EcsHelper.GetComponentRef(ref __internalPlayerBuffComponent_AutoWalk, this, ComponentType.PlayerBuffComponent_AutoWalk);

	public PlayerBuffComponent_BouncyPlayer PlayerBuffComponent_BouncyPlayer => EcsHelper.GetComponentRef(ref __internalPlayerBuffComponent_BouncyPlayer, this, ComponentType.PlayerBuffComponent_BouncyPlayer);

	public PlayerBuffComponent_DoubleJump PlayerBuffComponent_DoubleJump => EcsHelper.GetComponentRef(ref __internalPlayerBuffComponent_DoubleJump, this, ComponentType.PlayerBuffComponent_DoubleJump);

	public PlayerBuffComponent_FreezePop PlayerBuffComponent_FreezePop => EcsHelper.GetComponentRef(ref __internalPlayerBuffComponent_FreezePop, this, ComponentType.PlayerBuffComponent_FreezePop);

	public PlayerBuffComponent_Glow PlayerBuffComponent_Glow => EcsHelper.GetComponentRef(ref __internalPlayerBuffComponent_Glow, this, ComponentType.PlayerBuffComponent_Glow);

	public PlayerBuffComponent_GrapeJuice PlayerBuffComponent_GrapeJuice => EcsHelper.GetComponentRef(ref __internalPlayerBuffComponent_GrapeJuice, this, ComponentType.PlayerBuffComponent_GrapeJuice);

	public PlayerBuffComponent_HealOverTime PlayerBuffComponent_HealOverTime => EcsHelper.GetComponentRef(ref __internalPlayerBuffComponent_HealOverTime, this, ComponentType.PlayerBuffComponent_HealOverTime);

	public PlayerBuffComponent_HugeFlares PlayerBuffComponent_HugeFlares => EcsHelper.GetComponentRef(ref __internalPlayerBuffComponent_HugeFlares, this, ComponentType.PlayerBuffComponent_HugeFlares);

	public PlayerBuffComponent_KnockbackResistance PlayerBuffComponent_KnockbackResistance => EcsHelper.GetComponentRef(ref __internalPlayerBuffComponent_KnockbackResistance, this, ComponentType.PlayerBuffComponent_KnockbackResistance);

	public PlayerBuffComponent_LowGravity PlayerBuffComponent_LowGravity => EcsHelper.GetComponentRef(ref __internalPlayerBuffComponent_LowGravity, this, ComponentType.PlayerBuffComponent_LowGravity);

	public PlayerBuffComponent_Pickaxe_HighSpeed PlayerBuffComponent_Pickaxe_HighSpeed => EcsHelper.GetComponentRef(ref __internalPlayerBuffComponent_Pickaxe_HighSpeed, this, ComponentType.PlayerBuffComponent_Pickaxe_HighSpeed);

	public PlayerBuffComponent_Pickaxe_OneHit PlayerBuffComponent_Pickaxe_OneHit => EcsHelper.GetComponentRef(ref __internalPlayerBuffComponent_Pickaxe_OneHit, this, ComponentType.PlayerBuffComponent_Pickaxe_OneHit);

	public PlayerBuffComponent_PoopGold PlayerBuffComponent_PoopGold => EcsHelper.GetComponentRef(ref __internalPlayerBuffComponent_PoopGold, this, ComponentType.PlayerBuffComponent_PoopGold);

	public PlayerCameraComponent PlayerCameraComponent => EcsHelper.GetComponentRef(ref __internalPlayerCameraComponent, this, ComponentType.PlayerCameraComponent);

	public PlayerCatchComponent PlayerCatchComponent => EcsHelper.GetComponentRef(ref __internalPlayerCatchComponent, this, ComponentType.PlayerCatchComponent);

	public PlayerCheckpointComponent PlayerCheckpointComponent => EcsHelper.GetComponentRef(ref __internalPlayerCheckpointComponent, this, ComponentType.PlayerCheckpointComponent);

	public PlayerCollisionComponent PlayerCollisionComponent => EcsHelper.GetComponentRef(ref __internalPlayerCollisionComponent, this, ComponentType.PlayerCollisionComponent);

	public PlayerContactDamageComponent PlayerContactDamageComponent => EcsHelper.GetComponentRef(ref __internalPlayerContactDamageComponent, this, ComponentType.PlayerContactDamageComponent);

	public PlayerCosmeticsComponent PlayerCosmeticsComponent => EcsHelper.GetComponentRef(ref __internalPlayerCosmeticsComponent, this, ComponentType.PlayerCosmeticsComponent);

	public PlayerCrownComponent PlayerCrownComponent => EcsHelper.GetComponentRef(ref __internalPlayerCrownComponent, this, ComponentType.PlayerCrownComponent);

	public PlayerCrumbleBootComponent PlayerCrumbleBootComponent => EcsHelper.GetComponentRef(ref __internalPlayerCrumbleBootComponent, this, ComponentType.PlayerCrumbleBootComponent);

	public PlayerDamageAreaComponent PlayerDamageAreaComponent => EcsHelper.GetComponentRef(ref __internalPlayerDamageAreaComponent, this, ComponentType.PlayerDamageAreaComponent);

	public PlayerDistanceLightComponent PlayerDistanceLightComponent => EcsHelper.GetComponentRef(ref __internalPlayerDistanceLightComponent, this, ComponentType.PlayerDistanceLightComponent);

	public PlayerDropAdvantageComponent PlayerDropAdvantageComponent => EcsHelper.GetComponentRef(ref __internalPlayerDropAdvantageComponent, this, ComponentType.PlayerDropAdvantageComponent);

	public PlayerEmoteComponent PlayerEmoteComponent => EcsHelper.GetComponentRef(ref __internalPlayerEmoteComponent, this, ComponentType.PlayerEmoteComponent);

	public PlayerFallDamageComponent PlayerFallDamageComponent => EcsHelper.GetComponentRef(ref __internalPlayerFallDamageComponent, this, ComponentType.PlayerFallDamageComponent);

	public PlayerGoldAttractorComponent PlayerGoldAttractorComponent => EcsHelper.GetComponentRef(ref __internalPlayerGoldAttractorComponent, this, ComponentType.PlayerGoldAttractorComponent);

	public PlayerGumballComponent PlayerGumballComponent => EcsHelper.GetComponentRef(ref __internalPlayerGumballComponent, this, ComponentType.PlayerGumballComponent);

	public PlayerHandSlotComponent PlayerHandSlotComponent => EcsHelper.GetComponentRef(ref __internalPlayerHandSlotComponent, this, ComponentType.PlayerHandSlotComponent);

	public PlayerHealthComponent PlayerHealthComponent => EcsHelper.GetComponentRef(ref __internalPlayerHealthComponent, this, ComponentType.PlayerHealthComponent);

	public PlayerHealthDrainComponent PlayerHealthDrainComponent => EcsHelper.GetComponentRef(ref __internalPlayerHealthDrainComponent, this, ComponentType.PlayerHealthDrainComponent);

	public PlayerHonkComponent PlayerHonkComponent => EcsHelper.GetComponentRef(ref __internalPlayerHonkComponent, this, ComponentType.PlayerHonkComponent);

	public PlayerJourneyRecordComponent PlayerJourneyRecordComponent => EcsHelper.GetComponentRef(ref __internalPlayerJourneyRecordComponent, this, ComponentType.PlayerJourneyRecordComponent);

	public PlayerLateJoinComponent PlayerLateJoinComponent => EcsHelper.GetComponentRef(ref __internalPlayerLateJoinComponent, this, ComponentType.PlayerLateJoinComponent);

	public PlayerMaterialBootComponent PlayerMaterialBootComponent => EcsHelper.GetComponentRef(ref __internalPlayerMaterialBootComponent, this, ComponentType.PlayerMaterialBootComponent);

	public PlayerMeshComponent PlayerMeshComponent => EcsHelper.GetComponentRef(ref __internalPlayerMeshComponent, this, ComponentType.PlayerMeshComponent);

	public PlayerMonitorComponent PlayerMonitorComponent => EcsHelper.GetComponentRef(ref __internalPlayerMonitorComponent, this, ComponentType.PlayerMonitorComponent);

	public PlayerMovementSoundComponent PlayerMovementSoundComponent => EcsHelper.GetComponentRef(ref __internalPlayerMovementSoundComponent, this, ComponentType.PlayerMovementSoundComponent);

	public PlayerPickaxeComponent PlayerPickaxeComponent => EcsHelper.GetComponentRef(ref __internalPlayerPickaxeComponent, this, ComponentType.PlayerPickaxeComponent);

	public PlayerPingingComponent PlayerPingingComponent => EcsHelper.GetComponentRef(ref __internalPlayerPingingComponent, this, ComponentType.PlayerPingingComponent);

	public PlayerProgressionComponent PlayerProgressionComponent => EcsHelper.GetComponentRef(ref __internalPlayerProgressionComponent, this, ComponentType.PlayerProgressionComponent);

	public PlayerReviveComponent PlayerReviveComponent => EcsHelper.GetComponentRef(ref __internalPlayerReviveComponent, this, ComponentType.PlayerReviveComponent);

	public PlayerSkeletonComponent PlayerSkeletonComponent => EcsHelper.GetComponentRef(ref __internalPlayerSkeletonComponent, this, ComponentType.PlayerSkeletonComponent);

	public PlayerSlideEffectComponent PlayerSlideEffectComponent => EcsHelper.GetComponentRef(ref __internalPlayerSlideEffectComponent, this, ComponentType.PlayerSlideEffectComponent);

	public PlayerSpectateOnDeathComponent PlayerSpectateOnDeathComponent => EcsHelper.GetComponentRef(ref __internalPlayerSpectateOnDeathComponent, this, ComponentType.PlayerSpectateOnDeathComponent);

	public PlayerTeleportEffectComponent PlayerTeleportEffectComponent => EcsHelper.GetComponentRef(ref __internalPlayerTeleportEffectComponent, this, ComponentType.PlayerTeleportEffectComponent);

	public PlayerToastComponent PlayerToastComponent => EcsHelper.GetComponentRef(ref __internalPlayerToastComponent, this, ComponentType.PlayerToastComponent);

	public PlayerUnconsciousComponent PlayerUnconsciousComponent => EcsHelper.GetComponentRef(ref __internalPlayerUnconsciousComponent, this, ComponentType.PlayerUnconsciousComponent);

	public ProceduralCaveComponent ProceduralCaveComponent => EcsHelper.GetComponentRef(ref __internalProceduralCaveComponent, this, ComponentType.ProceduralCaveComponent);

	public ProjectileRagdollComponent ProjectileRagdollComponent => EcsHelper.GetComponentRef(ref __internalProjectileRagdollComponent, this, ComponentType.ProjectileRagdollComponent);

	public PuppyColorComponent PuppyColorComponent => EcsHelper.GetComponentRef(ref __internalPuppyColorComponent, this, ComponentType.PuppyColorComponent);

	public RagdollComponent RagdollComponent => EcsHelper.GetComponentRef(ref __internalRagdollComponent, this, ComponentType.RagdollComponent);

	public RagdollPoseInterpolator RagdollPoseInterpolator => EcsHelper.GetComponentRef(ref __internalRagdollPoseInterpolator, this, ComponentType.RagdollPoseInterpolator);

	public RandomBarkComponent RandomBarkComponent => EcsHelper.GetComponentRef(ref __internalRandomBarkComponent, this, ComponentType.RandomBarkComponent);

	public RandomScaleSeedPositionComponent RandomScaleSeedPositionComponent => EcsHelper.GetComponentRef(ref __internalRandomScaleSeedPositionComponent, this, ComponentType.RandomScaleSeedPositionComponent);

	public ReviveOnKillComponent ReviveOnKillComponent => EcsHelper.GetComponentRef(ref __internalReviveOnKillComponent, this, ComponentType.ReviveOnKillComponent);

	public RotateComponent RotateComponent => EcsHelper.GetComponentRef(ref __internalRotateComponent, this, ComponentType.RotateComponent);

	public RotateHolderComponent RotateHolderComponent => EcsHelper.GetComponentRef(ref __internalRotateHolderComponent, this, ComponentType.RotateHolderComponent);

	public ScaleOnStartComponent ScaleOnStartComponent => EcsHelper.GetComponentRef(ref __internalScaleOnStartComponent, this, ComponentType.ScaleOnStartComponent);

	public ScreenshotComponent ScreenshotComponent => EcsHelper.GetComponentRef(ref __internalScreenshotComponent, this, ComponentType.ScreenshotComponent);

	public SetShaderParamOnCompatibilityRendererComponent SetShaderParamOnCompatibilityRendererComponent => EcsHelper.GetComponentRef(ref __internalSetShaderParamOnCompatibilityRendererComponent, this, ComponentType.SetShaderParamOnCompatibilityRendererComponent);

	public ShakeComponent ShakeComponent => EcsHelper.GetComponentRef(ref __internalShakeComponent, this, ComponentType.ShakeComponent);

	public ShowRandomMeshComponent ShowRandomMeshComponent => EcsHelper.GetComponentRef(ref __internalShowRandomMeshComponent, this, ComponentType.ShowRandomMeshComponent);

	public SpawnEntityOnDeathComponent SpawnEntityOnDeathComponent => EcsHelper.GetComponentRef(ref __internalSpawnEntityOnDeathComponent, this, ComponentType.SpawnEntityOnDeathComponent);

	public SpawnGoldOnDeathComponent SpawnGoldOnDeathComponent => EcsHelper.GetComponentRef(ref __internalSpawnGoldOnDeathComponent, this, ComponentType.SpawnGoldOnDeathComponent);

	public SpawnGrenadesOnExplosionComponent SpawnGrenadesOnExplosionComponent => EcsHelper.GetComponentRef(ref __internalSpawnGrenadesOnExplosionComponent, this, ComponentType.SpawnGrenadesOnExplosionComponent);

	public SpawnMeshOnBounceComponent SpawnMeshOnBounceComponent => EcsHelper.GetComponentRef(ref __internalSpawnMeshOnBounceComponent, this, ComponentType.SpawnMeshOnBounceComponent);

	public SpittingEnemyComponent SpittingEnemyComponent => EcsHelper.GetComponentRef(ref __internalSpittingEnemyComponent, this, ComponentType.SpittingEnemyComponent);

	public StatsRuntimeComponent StatsRuntimeComponent => EcsHelper.GetComponentRef(ref __internalStatsRuntimeComponent, this, ComponentType.StatsRuntimeComponent);

	public StickyComponent StickyComponent => EcsHelper.GetComponentRef(ref __internalStickyComponent, this, ComponentType.StickyComponent);

	public StunAreaComponent StunAreaComponent => EcsHelper.GetComponentRef(ref __internalStunAreaComponent, this, ComponentType.StunAreaComponent);

	public TalkAnimationBlendComponent TalkAnimationBlendComponent => EcsHelper.GetComponentRef(ref __internalTalkAnimationBlendComponent, this, ComponentType.TalkAnimationBlendComponent);

	public TestComponent TestComponent => EcsHelper.GetComponentRef(ref __internalTestComponent, this, ComponentType.TestComponent);

	public ThrowFlareComponent ThrowFlareComponent => EcsHelper.GetComponentRef(ref __internalThrowFlareComponent, this, ComponentType.ThrowFlareComponent);

	public TrackerHatNumberComponent TrackerHatNumberComponent => EcsHelper.GetComponentRef(ref __internalTrackerHatNumberComponent, this, ComponentType.TrackerHatNumberComponent);

	public TrashableComponent TrashableComponent => EcsHelper.GetComponentRef(ref __internalTrashableComponent, this, ComponentType.TrashableComponent);

	public TreasureComponent TreasureComponent => EcsHelper.GetComponentRef(ref __internalTreasureComponent, this, ComponentType.TreasureComponent);

	public WaterBubbleComponent WaterBubbleComponent => EcsHelper.GetComponentRef(ref __internalWaterBubbleComponent, this, ComponentType.WaterBubbleComponent);

	public WinGameOnDeathComponent WinGameOnDeathComponent => EcsHelper.GetComponentRef(ref __internalWinGameOnDeathComponent, this, ComponentType.WinGameOnDeathComponent);

	public WorldEnvironmentBlendComponent WorldEnvironmentBlendComponent => EcsHelper.GetComponentRef(ref __internalWorldEnvironmentBlendComponent, this, ComponentType.WorldEnvironmentBlendComponent);

	public WorldEnvironmentSettingsComponent WorldEnvironmentSettingsComponent => EcsHelper.GetComponentRef(ref __internalWorldEnvironmentSettingsComponent, this, ComponentType.WorldEnvironmentSettingsComponent);

	public WormMovementComponent WormMovementComponent => EcsHelper.GetComponentRef(ref __internalWormMovementComponent, this, ComponentType.WormMovementComponent);

	public WormSpawnComponent WormSpawnComponent => EcsHelper.GetComponentRef(ref __internalWormSpawnComponent, this, ComponentType.WormSpawnComponent);

	public ZiplineComponent ZiplineComponent => EcsHelper.GetComponentRef(ref __internalZiplineComponent, this, ComponentType.ZiplineComponent);

	public ZiplineUserComponent ZiplineUserComponent => EcsHelper.GetComponentRef(ref __internalZiplineUserComponent, this, ComponentType.ZiplineUserComponent);

	public void OnReady()
	{
		NetworkComponent.RegisterVar(_fullFrameSettings);
		NetworkComponent.RegisterVar(_fullFrameProgressionSettings);
		NetworkComponent.RegisterVar(_fullFrameSeedString);
		NetworkUpdateManager.OnNetworkFrameBegin = (Action<bool>)Delegate.Combine(NetworkUpdateManager.OnNetworkFrameBegin, new Action<bool>(OnNetworkFrameBegin));
		_fullFrameSettings.OnValueChanged += delegate(byte[] bytes)
		{
			_bufferReader.SeekZero();
			_bufferReader.Replace(bytes);
			int num = _bufferReader.ReadInt32();
			Settings.Clear();
			for (int i = 0; i < num; i++)
			{
				Settings[(CustomGameSettings)_bufferReader.ReadUInt32()] = _bufferReader.ReadInt32();
			}
		};
		_fullFrameProgressionSettings.OnValueChanged += delegate(byte[] bytes)
		{
			_bufferReader.SeekZero();
			_bufferReader.Replace(bytes);
			int num = _bufferReader.ReadInt32();
			ProgressionSettings.Clear();
			for (int i = 0; i < num; i++)
			{
				ProgressionSettings[(CustomGameSettings)_bufferReader.ReadUInt32()] = _bufferReader.ReadInt32();
			}
		};
		_fullFrameSeedString.OnValueChanged += delegate(string str)
		{
			FixedSeedString = str;
		};
	}

	public void OnEnterTree()
	{
		Instance = this;
		Settings = new Dictionary<CustomGameSettings, int>();
		FixedSeedString = "";
		LoadFromDictionary(SavegameManager.CurrentSavegame.CustomGameSettings);
	}

	public void OnStart()
	{
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Combine(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
		PlayerManager.OnPlayerJoined = (Action<Player>)Delegate.Combine(PlayerManager.OnPlayerJoined, new Action<Player>(OnPlayerJoined));
		NetworkComponent networkComponent = NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(EventManagerOnOnNetworkEventReceived));
		OnPostLevelLoad();
	}

	public void OnDestroy()
	{
		NetworkUpdateManager.OnNetworkFrameBegin = (Action<bool>)Delegate.Remove(NetworkUpdateManager.OnNetworkFrameBegin, new Action<bool>(OnNetworkFrameBegin));
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Remove(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
		PlayerManager.OnPlayerJoined = (Action<Player>)Delegate.Remove(PlayerManager.OnPlayerJoined, new Action<Player>(OnPlayerJoined));
		NetworkComponent networkComponent = NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(EventManagerOnOnNetworkEventReceived));
	}

	private void EventManagerOnOnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		switch (eventId)
		{
		case 151:
		{
			CustomGameSettingsNetworkEvent e = eventData.GetEvent<CustomGameSettingsNetworkEvent>();
			if (e.Settings != null)
			{
				Settings = e.Settings;
				FixedSeedString = e.FixedSeedString;
				OnSettingsChanged?.Invoke();
			}
			break;
		}
		case 153:
		{
			CustomGameSettingsNetworkEvent e2 = eventData.GetEvent<CustomGameSettingsNetworkEvent>();
			if (e2.Settings != null)
			{
				ProgressionSettings = e2.Settings;
			}
			break;
		}
		case 166:
			if (NetworkComponent.HasAuthority())
			{
				ApplyDifficulty((DifficultyLevel)eventData.GetEvent<NetworkEventInt>().Value);
			}
			break;
		}
	}

	private void OnPlayerJoined(Player obj)
	{
		if (obj != Player.LocalPlayer && LevelManager.Instance.IsValid() && LevelManager.Instance.NetworkComponent.HasAuthority())
		{
			SendNetworkUpdate();
		}
	}

	private void OnPostLevelLoad()
	{
		if (this.IsValid() && WorldEntity.Instance.IsValid())
		{
			float gravity = (GetGameSettings(CustomGameSettings.LowGravity, defaultValue: false) ? LowGravity : 9.8f);
			PhysicsServer3D.AreaSetParam(WorldEntity.Instance.GetWorld3D().Space, PhysicsServer3D.AreaParameter.Gravity, gravity);
			if (PlayerHudController.Instance.IsValid())
			{
				PlayerHudController.Instance.UpdateModeIcon();
			}
		}
	}

	public static bool IsActive()
	{
		if (!WorldEntity.Instance.IsValid() || WorldEntity.Instance.IsHub)
		{
			return false;
		}
		if (!GameModeManager.Instance.IsValid())
		{
			return false;
		}
		GameModeBaseConfig mode = GameModeManager.Instance.GetCurrentMode();
		if (mode.IsValid())
		{
			if (mode.ModeType != GameModeType.Custom)
			{
				return mode.ModeType == GameModeType.Progression;
			}
			return true;
		}
		return false;
	}

	public static bool IsCustomMode()
	{
		if (WorldEntity.Instance.IsValid() && !WorldEntity.Instance.IsHub && GameModeManager.Instance.IsValid())
		{
			GameModeBaseConfig mode = GameModeManager.Instance.GetCurrentMode();
			if (mode.IsValid() && mode.ModeType == GameModeType.Custom)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsProgressionMode()
	{
		if (WorldEntity.Instance.IsValid() && !WorldEntity.Instance.IsHub && GameModeManager.Instance.IsValid())
		{
			GameModeBaseConfig mode = GameModeManager.Instance.GetCurrentMode();
			if (mode.IsValid() && mode.ModeType == GameModeType.Progression)
			{
				return true;
			}
		}
		return false;
	}

	public void SetSetting(CustomGameSettings setting, int value, bool notify = true)
	{
		Settings[setting] = value;
		if (notify)
		{
			OnSingleSettingChanged?.Invoke();
		}
		_networkDirty = true;
	}

	public void ClearSetting(CustomGameSettings setting)
	{
		Settings.Remove(setting);
		OnSingleSettingChanged?.Invoke();
		_networkDirty = true;
	}

	public void ClearSettings(bool notify = true)
	{
		Settings.Clear();
		if (notify)
		{
			OnSettingsChanged?.Invoke();
		}
		_networkDirty = true;
	}

	public void ApplyPreset(CustomGamePreset preset)
	{
		ClearSettings(notify: false);
		if (!preset.Settings.IsNullOrEmpty())
		{
			CustomGamePresetEntry[] settings = preset.Settings;
			foreach (CustomGamePresetEntry setting in settings)
			{
				Settings[setting.Setting] = setting.Value;
			}
		}
		FixedSeedString = "";
		OnSettingsChanged?.Invoke();
		_networkDirty = true;
	}

	private void ApplyDifficultyIndex(int index)
	{
		DifficultyMode preset = DifficultyModes[index];
		if (!preset.Settings.IsNullOrEmpty())
		{
			CustomGamePresetEntry[] settings = preset.Settings;
			foreach (CustomGamePresetEntry setting in settings)
			{
				ProgressionSettings[setting.Setting] = setting.Value;
			}
		}
	}

	public void ApplyDifficulty(DifficultyLevel difficultyLevel)
	{
		if (!NetworkComponent.HasAuthority())
		{
			NetworkComponent.SendEvent(166, new NetworkEventInt((int)difficultyLevel), NetworkMessageSendOption.Reliable, "Constants.EventIdApplyDifficulty");
			return;
		}
		ProgressionSettings.Clear();
		switch (difficultyLevel)
		{
		case DifficultyLevel.Easy:
			ApplyDifficultyIndex(0);
			break;
		case DifficultyLevel.Peaceful:
			ApplyDifficultyIndex(1);
			break;
		default:
		{
			for (int i = (int)difficultyLevel; i >= 2; i--)
			{
				ApplyDifficultyIndex(i);
			}
			break;
		}
		}
		ProgressionSettings[CustomGameSettings.SelectedDifficulty] = (int)difficultyLevel;
		_networkDirty = true;
	}

	private static Dictionary<CustomGameSettings, int> GetTargetSettings()
	{
		if (WorldEntity.Instance.IsValid() && WorldEntity.Instance.IsHub)
		{
			return Instance.Settings;
		}
		if (GameModeManager.Instance.IsValid())
		{
			GameModeBaseConfig mode = GameModeManager.Instance.GetCurrentMode();
			if (mode.IsValid() && mode.ModeType == GameModeType.Progression)
			{
				return Instance.ProgressionSettings;
			}
		}
		return Instance.Settings;
	}

	public static T GetGameSettings<T>(CustomGameSettings settings, T defaultValue)
	{
		if (!Instance.IsValid())
		{
			return defaultValue;
		}
		if (!IsActive())
		{
			return defaultValue;
		}
		if (GetTargetSettings().TryGetValue(settings, out var value))
		{
			Type targetType = typeof(T);
			if (targetType.IsEnum)
			{
				return (T)Enum.ToObject(targetType, value);
			}
			if (targetType == typeof(float))
			{
				return (T)(object)((float)value / 100f);
			}
			if (targetType == typeof(double))
			{
				return (T)(object)value;
			}
			if (targetType == typeof(bool))
			{
				return (T)(object)(value == 1);
			}
			if (targetType == typeof(int))
			{
				return (T)(object)value;
			}
		}
		return defaultValue;
	}

	public static int GetGameSettingsIntRaw(CustomGameSettings settings, int defaultValue)
	{
		if (!Instance.IsValid())
		{
			return defaultValue;
		}
		if (GetTargetSettings().TryGetValue(settings, out var value))
		{
			return value;
		}
		return defaultValue;
	}

	public static CustomGameSettings GetGameSettingsForMaterial(byte materialId)
	{
		return (CustomGameSettings)(400 + materialId);
	}

	public static byte ConvertMaterial(byte materialId)
	{
		if (!Instance.IsValid())
		{
			return materialId;
		}
		if (!IsActive())
		{
			return materialId;
		}
		if (GetTargetSettings().TryGetValue(GetGameSettingsForMaterial(materialId), out var value))
		{
			return (byte)value;
		}
		return materialId;
	}

	public override void _Process(double delta)
	{
		if (LevelManager.Instance.IsValid() && LevelManager.Instance.NetworkComponent.HasAuthority() && _networkDirty)
		{
			SendNetworkUpdate();
			_networkDirty = false;
		}
	}

	private void SendNetworkUpdate()
	{
		if (LevelManager.Instance.IsValid() && LevelManager.Instance.NetworkComponent.HasAuthority())
		{
			CustomGameSettingsNetworkEvent e = new CustomGameSettingsNetworkEvent
			{
				Settings = Settings,
				FixedSeedString = FixedSeedString
			};
			NetworkComponent.SendEvent(151, e, NetworkMessageSendOption.Reliable, "Constants.EventIdUpdateCustomGameSettings");
			CustomGameSettingsNetworkEvent e2 = new CustomGameSettingsNetworkEvent
			{
				Settings = ProgressionSettings
			};
			NetworkComponent.SendEvent(153, e2, NetworkMessageSendOption.Reliable, "Constants.EventIdUpdateProgressionGameSettings");
		}
	}

	private void OnNetworkFrameBegin(bool isFullFrame)
	{
		if (!isFullFrame || !NetworkComponent.HasAuthority())
		{
			return;
		}
		_bufferWriter.SeekZero();
		_bufferWriter.Write(Settings.Count);
		foreach (KeyValuePair<CustomGameSettings, int> item in Settings)
		{
			_bufferWriter.Write((uint)item.Key);
			_bufferWriter.Write((uint)item.Value);
		}
		_fullFrameSettings.Value = _bufferWriter.Buffer.ToMemory().ToArray();
		_bufferWriter.SeekZero();
		_bufferWriter.Write(ProgressionSettings.Count);
		foreach (KeyValuePair<CustomGameSettings, int> item2 in ProgressionSettings)
		{
			_bufferWriter.Write((uint)item2.Key);
			_bufferWriter.Write((uint)item2.Value);
		}
		_fullFrameProgressionSettings.Value = _bufferWriter.Buffer.ToMemory().ToArray();
		_fullFrameSeedString.Value = FixedSeedString;
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	public Dictionary<string, string> ToDictionary()
	{
		Dictionary<string, string> dict = new Dictionary<string, string>();
		dict["FixedSeedString"] = FixedSeedString;
		foreach (KeyValuePair<CustomGameSettings, int> setting in Settings)
		{
			dict[((int)setting.Key).ToString(CultureInfo.InvariantCulture)] = setting.Value.ToString(CultureInfo.InvariantCulture);
		}
		return dict;
	}

	public void LoadFromDictionary(Dictionary<string, string> dict)
	{
		if (dict.TryGetValue("FixedSeedString", out var fixedSeedString))
		{
			FixedSeedString = fixedSeedString;
		}
		foreach (KeyValuePair<string, string> keyValuePair in dict)
		{
			if (keyValuePair.Key != "FixedSeedString")
			{
				int i = int.Parse(keyValuePair.Key, CultureInfo.InvariantCulture);
				Settings[(CustomGameSettings)i] = int.Parse(keyValuePair.Value, CultureInfo.InvariantCulture);
			}
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
