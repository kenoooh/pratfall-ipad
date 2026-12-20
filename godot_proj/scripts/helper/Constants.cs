using Godot;

public static class Constants
{
	public static readonly StringName PositionKey = new StringName("position");

	public static readonly Variant PositionVariantKey = new StringName("position");

	public static readonly StringName NormalKey = new StringName("normal");

	public static readonly StringName RidKey = new StringName("rid");

	public static readonly StringName ColliderKey = new StringName("collider");

	public static readonly StringName ShapeKey = new StringName("shape");

	public static readonly StringName ColorKey = new StringName("color");

	public static readonly StringName EmissionEnergyMultiplierParam = new StringName("emission_energy_multiplier");

	public static readonly StringName EmissionParam = new StringName("emission");

	public static readonly StringName MainAlphaShaderParam = new StringName("MainAlpha");

	public static readonly StringName PanelName = new StringName("panel");

	public static readonly Variant PositionVariant = new StringName("position");

	public static readonly Variant NormalVariant = new StringName("normal");

	public static readonly Variant ColliderVariant = new StringName("collider");

	public static readonly StringName MasterAudioChannelName = new StringName("Master");

	public static readonly StringName MusicAudioChannelName = new StringName("Music");

	public static readonly StringName EnvironmentAudioChannelName = new StringName("Environment");

	public static readonly StringName VoiceAudioChannelName = new StringName("Voice");

	public static readonly StringName EffectsAudioChannelName = new StringName("Effects");

	public static readonly StringName UiAudioChannelName = new StringName("UI");

	public static readonly StringName BusNameGame = new StringName("Game");

	public static readonly StringName BusNameEffects = new StringName("Effects");

	public static readonly StringName BusNameMusic = new StringName("Music");

	public static readonly StringName BusNameEnvironment = new StringName("Environment");

	public static readonly StringName BusNameUI = new StringName("UI");

	public static readonly StringName BusNameVoice = new StringName("Voice");

	public const int NameplateSizeSmall = 12;

	public const int NameplateSizeMedium = 22;

	public const int NameplateSizeBig = 32;

	public const float MeterToFeetRatio = 3.281f;

	public const ushort EventIdInteraction = 100;

	public const ushort EventIdEmote = 101;

	public const ushort EventIdCameraShake = 102;

	public const ushort EventIdRequestLevelLoad = 103;

	public const ushort EventIdStartMission = 104;

	public const ushort EventIdEndMission = 105;

	public const ushort EventIdDebugShowItemTray = 106;

	public const ushort EventIdTakeDamage = 107;

	public const ushort EventIdApplyImpulse = 108;

	public const ushort EventIdShootCannon = 109;

	public const ushort EventIdShovelPosition = 110;

	public const ushort EventIdRequestRevive = 111;

	public const ushort EventIdTookDamage = 112;

	public const ushort EventIdExplode = 113;

	public const ushort EventIdNetworkGroupUnregistered = 114;

	public const ushort EventIdGameOver = 115;

	public const ushort EventIdCloseGameOverUI = 116;

	public const ushort EventIdGameRestart = 117;

	public const ushort EventIdCaughtPlayer = 118;

	public const ushort EventIdLoadedLevel = 119;

	public const ushort EventIdUnloadLevel = 120;

	public const ushort EventIdUnloadLevelAck = 121;

	public const ushort EventIdEquipCosmetic = 122;

	public const ushort EventIdHonk = 123;

	public const ushort EventIdLaserBeamSpawn = 124;

	public const ushort EventIdPickaxeAction = 125;

	public const ushort EventIdEnemySpit = 126;

	public const ushort EventIdGenerateBranch = 127;

	public const ushort EventIdContactDamage = 128;

	public const ushort EventIdJump = 129;

	public const ushort EventIdBootApply = 130;

	public const ushort EventIdPlayHungrySound = 131;

	public const ushort EventIdDigPlayerFree = 132;

	public const ushort EventIdChangeMaterialAt = 133;

	public const ushort EventIdChangeFloorAt = 134;

	public const ushort EventIdSetUnconscious = 135;

	public const ushort EventIdDropInventory = 136;

	public const ushort EventIdBootApplyStart = 137;

	public const ushort EventIdShowToast = 138;

	public const ushort EventIdPlayEmote = 139;

	public const ushort EventIdBatEat = 140;

	public const ushort EventIdTriggerContact = 141;

	public const ushort EventIdTeleport = 142;

	public const ushort EventIdKnockBat = 143;

	public const ushort EventIdRequestStartTeleportEffect = 144;

	public const ushort EventIdTriggerGameEnd = 145;

	public const ushort EventIdTriggerExtractorMaterial = 146;

	public const ushort EventIdQuickRestart = 147;

	public const ushort EventIdSetLevelActive = 148;

	public const ushort EventIdNotifyFlareStick = 149;

	public const ushort EventIdBatHitWithObject = 150;

	public const ushort EventIdUpdateCustomGameSettings = 151;

	public const ushort EventIdResetRagdoll = 152;

	public const ushort EventIdUpdateProgressionGameSettings = 153;

	public const ushort EventIdRequestMarkLateJoin = 154;

	public const ushort EventIdSpawnGoldCoin = 155;

	public const ushort EventIdCollectGoldCoin = 156;

	public const ushort EventIdLoadGameplayLevel = 157;

	public const ushort EventIdApplyGold = 158;

	public const ushort EventIdKnockbackAndKillBat = 159;

	public const ushort EventIdDropInteractable = 160;

	public const ushort EventIdVendingMachineAnimation = 161;

	public const ushort EventIdGenerateSmallBranchBlob = 162;

	public const ushort EventIdKnockbackPlayer = 163;

	public const ushort EventIdNotifyWormClumpDeath = 164;

	public const ushort EventIdExplodePoop = 165;

	public const ushort EventIdApplyDifficulty = 166;

	public const ushort EventIdUseAirHorn = 167;

	public const ushort EventIdRequestVendingMachine = 168;

	public const ushort EventIdAnswerVendingMachine = 169;

	public const ushort EventIdTrashcanUsed = 170;

	public const ushort EventIdCrumbleDestroyStart = 171;

	public const ushort EventIdCrumbleDestroyEnd = 172;

	public const ushort EventIdGumballPop = 173;

	public const ushort EventIdFlagUpdate = 174;

	public const ushort EventIdApplyForceFromPickaxe = 175;

	public const ushort EventIdPlayerBuffStart = 176;

	public const ushort EventIdHitscanHit = 177;

	public const ushort EventIdHitscanImpulse = 178;

	public const ushort EventIdTriggerExtractorGeneric = 179;

	public const ushort EventIdDoubleJump = 180;

	public const ushort EventIdTriggerEffect = 181;

	public const ushort EventIdDigOutInstancedObject = 182;

	public const ushort FoodChangeNetworkEventId = 200;

	public const ushort FoodConsumerChangeStateNetworkEventId = 201;

	public const ushort FoodRechargerChangeStateNetworkEventId = 202;

	public const ushort FoodMaxChangeNetworkEventId = 203;

	public const ushort FuelChangeNetworkEventId = 210;

	public const ushort FuelConsumerChangeStateNetworkEventId = 211;

	public const ushort FuelRechargerChangeStateNetworkEventId = 212;

	public const ushort PlayerRackChangeStateNetworkEventId = 220;

	public const ushort EventIdGameModeChanged = 230;

	public const ushort EventIdSubmitSpeedrunTime = 231;

	public const ushort EventIdTrailerReloadCave = 240;

	public const ushort EventIdTrailerHidePlayer = 241;

	public const ushort EventIdTrailerShowPlayer = 242;

	public const byte GcTagPreloader = 1;

	public const byte GcTagSceneManager = 2;

	public const byte GcTagShaderCompiler = 3;

	public const string DISCORD_URL = "discord://-/invite/cFMHztJXDJ";

	public const string DISCORD_URL2 = "discord://-/invite/VprKvUQHKq";

	public const string WEEKLY_LEADERBOARD_NAME = "Weekly_";
}
