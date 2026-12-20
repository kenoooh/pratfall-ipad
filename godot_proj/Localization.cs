using Godot;

public static class Localization
{
	private const string PlayStationTerms = "PlayStation";

	private const string NintendoTerms = "Nintendo";

	public static string NetworkErrorTitleText => TranslationServer.Translate("Network Error");

	public static string NetworkLobbyCreateFailedText => TranslationServer.Translate("Failed to create lobby");

	public static string NetworkLobbyNotFound => TranslationServer.Translate("Failed to find lobby");

	public static string NetworkLobbyJoinFailedText => TranslationServer.Translate("Failed to join lobby");

	public static string NetworkConnectionFailed => TranslationServer.Translate("Connection failed");

	public static string NetworkCommunicationBlocked => TranslationServer.Translate("You don't have permission to communicate with other players. This may be restricted by your account or family settings.");

	public static string NetworkConnectionFailedInvalidVersion => TranslationServer.Translate("Game version mismatch");

	public static string NetworkConnectionFailedInvalidVersionSteam => TranslationServer.Translate("Game version mismatch. Please restart Steam and update the game.");

	public static string NetworkConnectionFailedJoinNotAllowed => TranslationServer.Translate("Game already in progress");

	public static string LocalUserLeftLobbyErrorMessageText => TranslationServer.Translate("Your connection to the lobby was lost. This can happen due to temporary network issues.");

	public static string NetworkVoiceChatEnabledText => TranslationServer.Translate("Voice Chat Enabled");

	public static string NoiseReductionText => TranslationServer.Translate("Noise Reduction");

	public static string NetworkForceRelaySettingsText => TranslationServer.Translate("Always Use Relay Server");

	public static string DialogOkText => TranslationServer.Translate("OK");

	public static string DialogCancelText => TranslationServer.Translate("CANCEL");

	public static string DialogYesText => TranslationServer.Translate("YES");

	public static string DialogNoText => TranslationServer.Translate("NO");

	public static string DialogAcceptText => TranslationServer.Translate("ACCEPT");

	public static string DialogConfirmText => TranslationServer.Translate("CONFIRM");

	public static string DialogDeclineText => TranslationServer.Translate("DECLINE");

	public static string DialogQuitTitleText => TranslationServer.Translate("Quit");

	public static string DialogQuitText => TranslationServer.Translate("Do you really want to quit the game?");

	public static string AnalyticsTitleText => TranslationServer.Translate("Data Collection");

	public static string AnalyticsDialogText => TranslationServer.Translate("We collect anonymous gameplay data and crash reports.\n\nAnalytics help us improve gameplay.\nCrash reports help us fix technical issues.\n\nAll data is processed on our own servers.\nNo personal data is collected or shared.\n\nYou can change this setting at any time.");

	public static string DialogBackToParkTitleText => TranslationServer.Translate("Go to Park");

	public static string DialogBackToParkDescriptionText => TranslationServer.Translate("This will abort the run and you will not get rewards or gold!");

	public static string DialogBackToMainMenuTitleText => TranslationServer.Translate("Back To Main Menu");

	public static string DialogRescueDogPopupTitleText => TranslationServer.Translate("Finish Rescue");

	public static string DialogRescueDogPopupText => TranslationServer.Translate("Finish rescue and go back to the park?");

	public static string ShowAudioSettingsPopupTitleText => TranslationServer.Translate("Steam In-Game Voice");

	public static string ShowAudioSettingsPopupText => TranslationServer.Translate("Change settings here:");

	public static string KickPlayerTitleText => TranslationServer.Translate("Kick Player \"{0}\"?");

	public static string DialogBackToMainMenuText => TranslationServer.Translate("Return to the main menu?\nThe run will end and all players will be disconnected.");

	public static string DialogLobbyCodeTitleText => TranslationServer.Translate("Lobby not public");

	public static string FriendInvitationGameModeText => TranslationServer.Translate("Search Party");

	public static string DialogLobbyCodeText => TranslationServer.Translate("Lobby codes require a public lobby. Make this lobby public?");

	public static string JoinUITextFieldText => TranslationServer.Translate("Enter Lobby Code");

	public static string ToastCrowdControlEffectText => TranslationServer.Translate("[color=red]{0}[/color] triggered [color=green]{1}[/color]");

	public static string ChaosTricksDisconnectToast => TranslationServer.Translate("Chaos Tricks connection lost or couldn't connect");

	public static string ToastUnlockedStatsText => TranslationServer.Translate("Unlocked achievement \"{0}\"");

	public static string ToastUnlockedStatsText_PS5 => TranslationServer.Translate("Unlocked trophy \"{0}\"");

	public static string ToastUnlockedCreatorCodesText => TranslationServer.Translate("Unlocked Creator Code [color=green]{0}[/color]");

	public static string BlockTitleText => TranslationServer.Translate("Block Player");

	public static string BlockPlayerText => TranslationServer.Translate("Do you want to block this player?");

	public static string UnblockTitleText => TranslationServer.Translate("Unblock Player");

	public static string UnblockPlayerText => TranslationServer.Translate("Do you want to unblock this player?");

	public static string InputRemappingDialogTitleText => TranslationServer.Translate("Listening for input");

	public static string InputRemappingDialogKeyboardText => TranslationServer.Translate("Press any key. Press Escape to cancel.");

	public static string InputRemappingDialogGamepadText => TranslationServer.Translate("Press any button. Press Menu to cancel.");

	public static string InputRemappingDialogGamepadText_PS5 => TranslationServer.Translate("Press any button. Press the OPTIONS button to cancel.");

	public static string InputRemappingDialogDuplicatesTitleText => TranslationServer.Translate("Duplicates found");

	public static string InputRemappingDialogDuplicatesText => TranslationServer.Translate("This input is also mapped in the following actions: ");

	public static StringName LoadingText => TranslationServer.Translate("Going to the park");

	public static string LevelLoadingText => TranslationServer.Translate("Generating new cave");

	public static string LevelLoadingSpeedrunText => TranslationServer.Translate("Loading weekly challenge cave");

	public static string LoadMainMenuText => TranslationServer.Translate("Heading Out. The pup will miss you!");

	public static string HostGameText => TranslationServer.Translate("Creating search party");

	public static string JoinGameText => TranslationServer.Translate("Joining search party");

	public static string CompilingShadersText => TranslationServer.Translate("Compiling shaders");

	public static string PickupText => TranslationServer.Translate("Pick Up");

	public static string ThrowHoldText => TranslationServer.Translate("Throw (hold)");

	public static string UseHoldText => TranslationServer.Translate("Use (hold)");

	public static string YourselfText => TranslationServer.Translate("Yourself");

	public static string EnemyEvilYarnball => TranslationServer.Translate("Bastet's Yarn of Binding");

	public static string EnemyGoblin => TranslationServer.Translate("Goblin");

	public static string NoseColorText => TranslationServer.Translate("Nose Color");

	public static string ShirtColorText => TranslationServer.Translate("Shirt Color");

	public static string UnlockedByText => TranslationServer.Translate("Unlocked by \"{0}\"");

	public static string PresetText => TranslationServer.Translate("Preset {0}");

	public static string UnlockedByVendingMachineText => TranslationServer.Translate("Pulled from Gumball Machine");

	public static string DialogResetSettingsCategoryTitleText => TranslationServer.Translate("Reset All Settings");

	public static string DialogResetSettingsCategoryText => TranslationServer.Translate("All settings in this category will be restored to their default values.");

	public static string EnabledText => TranslationServer.Translate("Enabled");

	public static string DisabledText => TranslationServer.Translate("Disabled");

	public static string OffText => TranslationServer.Translate("Off");

	public static string OnText => TranslationServer.Translate("On");

	public static string UnitsSystemText => TranslationServer.Translate("Depth Units");

	public static string ImperialText => TranslationServer.Translate("Feet");

	public static string MetricText => TranslationServer.Translate("Meters");

	public static string NameTagSizeNone => TranslationServer.Translate("Disabled");

	public static string NameTagSizeSmall => TranslationServer.Translate("Small");

	public static string NameTagSizeMedium => TranslationServer.Translate("Medium");

	public static string NameTagSizeBig => TranslationServer.Translate("Big");

	public static string LanguageText => TranslationServer.Translate("Language");

	public static string LanguageName => TranslationServer.Translate("LanguageName");

	public static string FovText => TranslationServer.Translate("Field of View");

	public static string ScreenshakeIntensityText => TranslationServer.Translate("Screenshake Intensity");

	public static string VibrationText => TranslationServer.Translate("Vibration");

	public static string ShowPlayerNamesText => TranslationServer.Translate("Name Tag Size");

	public static string LobbyVisibilityModeText => TranslationServer.Translate("Lobby Mode");

	public static string CrossplayText => TranslationServer.Translate("Crossplay");

	public static string InviteOnlyText => TranslationServer.Translate("Invite Only");

	public static string OpenFriendsText => TranslationServer.Translate("Open For Friends");

	public static string PublicText => TranslationServer.Translate("Public");

	public static string AnalyticsText => TranslationServer.Translate("Data Collection");

	public static string CrowdControlConnectText => TranslationServer.Translate("Connect");

	public static string CrowdControlConnectingText => TranslationServer.Translate("Connecting");

	public static string CrowdControlDisconnectText => TranslationServer.Translate("Disconnect");

	public static string SpeedrunConnectText => TranslationServer.Translate("Connect");

	public static string SpeedrunDisconnectText => TranslationServer.Translate("Disconnect");

	public static string SpeedrunText => TranslationServer.Translate("Speedrun Timer (LiveSplit)");

	public static string BlockedPlayersText => TranslationServer.Translate("Blocked Players");

	public static string BlockedPlayersManageText => TranslationServer.Translate("Manage");

	public static string OutputDeviceText => TranslationServer.Translate("Output Device");

	public static string MasterVolumeText => TranslationServer.Translate("Master Volume");

	public static string MusicVolumeText => TranslationServer.Translate("Music Volume");

	public static string EnvironmentVolumeText => TranslationServer.Translate("Environment Volume");

	public static string VoiceVolumeText => TranslationServer.Translate("Voice Volume");

	public static string EffectsVolumeText => TranslationServer.Translate("Effects Volume");

	public static string UiVolumeText => TranslationServer.Translate("UI Volume");

	public static string VoiceModifierText => TranslationServer.Translate("Voice Change Effects");

	public static string VoiceMicOpenText => TranslationServer.Translate("Open");

	public static string PushToTalkText => TranslationServer.Translate("Push To Talk");

	public static string PushToTalkMute => TranslationServer.Translate("Push To Mute");

	public static string VoiceTypeText => TranslationServer.Translate("Voice Chat");

	public static string VoiceSettingsText => TranslationServer.Translate("Voice Settings");

	public static string OpenSteamVoiceSettingsText => TranslationServer.Translate("Open Steam Voice Settings");

	public static string WindowModeText => TranslationServer.Translate("Window Mode");

	public static string FullscreenText => TranslationServer.Translate("Fullscreen");

	public static string BorderlessText => TranslationServer.Translate("Borderless");

	public static string WindowText => TranslationServer.Translate("Window");

	public static string VSyncText => TranslationServer.Translate("VSync");

	public static string MaxFpsText => TranslationServer.Translate("Max FPS");

	public static string ResolutionScaleText => TranslationServer.Translate("Resolution Scale");

	public static string UiScaleText => TranslationServer.Translate("UI Scale");

	public static string BrightnessText => TranslationServer.Translate("Brightness");

	public static string AntialiasingText => TranslationServer.Translate("Antialiasing");

	public static string NoneText => TranslationServer.Translate("None");

	public static string FoliageDensityText => TranslationServer.Translate("Foliage Density");

	public static string PackagesLightsText => TranslationServer.Translate("Package Lights");

	public static string FoliageDensityVeryLow => TranslationServer.Translate("Low");

	public static string FoliageDensityLow => TranslationServer.Translate("Low");

	public static string FoliageDensityMedium => TranslationServer.Translate("Medium");

	public static string FoliageDensityHigh => TranslationServer.Translate("High");

	public static string FoliageDensityVeryHigh => TranslationServer.Translate("Very High");

	public static string ShadowQualityText => TranslationServer.Translate("Shadow Quality");

	public static string AmbientOcclusionText => TranslationServer.Translate("Ambient Occlusion");

	public static string VolumetricFogText => TranslationServer.Translate("Volumetric Fog");

	public static string PlayerLightShadowsText => TranslationServer.Translate("Player Light Shadows");

	public static string OwnOnlyText => TranslationServer.Translate("Own Only");

	public static string AllText => TranslationServer.Translate("All");

	public static string MeshDetailText => TranslationServer.Translate("Mesh Detail");

	public static string AnisotropicFilteringText => TranslationServer.Translate("Anisotropic Filtering");

	public static string DynamicResolutionText => TranslationServer.Translate("Dynamic Resolution");

	public static string MouseSensitivityText => TranslationServer.Translate("Mouse Sensitivity");

	public static string GamepadCameraSensitivityText => TranslationServer.Translate("Controller Camera Sensitivity");

	public static string VerticalCameraSensitivityText => PlatformTerm("Controller Vertical Sensitivity", TranslationServer.Translate("Controller Vertical Sensitivity"), TranslationServer.Translate("Controller Vertical Sensitivity", "PlayStation"), TranslationServer.Translate("Controller Vertical Sensitivity", "Nintendo"));

	public static string CameraResponseCurveText => PlatformTerm("Controller Response Curve", TranslationServer.Translate("Controller Response Curve"), TranslationServer.Translate("Controller Response Curve", "PlayStation"), TranslationServer.Translate("Controller Response Curve", "Nintendo"));

	public static string LinearText => PlatformTerm("Linear", TranslationServer.Translate("Linear"), TranslationServer.Translate("Linear", "PlayStation"), TranslationServer.Translate("Linear", "Nintendo"));

	public static string ExponentialText => PlatformTerm("Exponential", TranslationServer.Translate("Exponential"), TranslationServer.Translate("Exponential", "PlayStation"), TranslationServer.Translate("Exponential", "Nintendo"));

	public static string CameraAccelerationText => PlatformTerm("Controller Acceleration", TranslationServer.Translate("Controller Acceleration"), TranslationServer.Translate("Controller Acceleration", "PlayStation"), TranslationServer.Translate("Controller Acceleration", "Nintendo"));

	public static string StickDeadzoneText => PlatformTerm("Stick Deadzone", TranslationServer.Translate("Stick Deadzone"), TranslationServer.Translate("Stick Deadzone", "PlayStation"), TranslationServer.Translate("Stick Deadzone", "Nintendo"));

	public static string TouchCameraSensitivityText => TranslationServer.Translate("Touch Camera Sensitivity");

	public static string JoyConMouseText => TranslationServer.Translate("Joy-Con\u00a02 Mouse Controls");

	public static string JoyConMouseRightText => TranslationServer.Translate("Joy-Con\u00a02 (R)");

	public static string JoyConMouseLeftText => TranslationServer.Translate("Joy-Con\u00a02 (L)");

	public static string JoyConMouseSensitivityText => TranslationServer.Translate("Joy-Con\u00a02 Mouse Sensitivity");

	public static string InvertXAxisText => TranslationServer.Translate("Invert X Axis");

	public static string InvertYAxisText => TranslationServer.Translate("Invert Y Axis");

	public static string AutoOpenChestsText => TranslationServer.Translate("Auto Open Packages");

	public static string CustomLayoutText => TranslationServer.Translate("Custom Layout");

	public static string ScaleText => TranslationServer.Translate("Scale");

	public static string OpacityText => TranslationServer.Translate("Opacity");

	public static string VisibleText => TranslationServer.Translate("Visible");

	public static string DoubleTapModeText => TranslationServer.Translate("Double Tap Mode");

	public static string DoubleTapSprintModeText => TranslationServer.Translate("Sprint");

	public static string DoubleTapJumpModeText => TranslationServer.Translate("Jump");

	public static string DoubleTapFlareModeText => TranslationServer.Translate("Throw Glowstick");

	public static string EmoteDabText => TranslationServer.Translate("Dab");

	public static string EmoteCryText => TranslationServer.Translate("Cry");

	public static string EmoteDanceText => TranslationServer.Translate("Dance");

	public static string EmoteRudeText => TranslationServer.Translate("Rude");

	public static string EmotePartyText => TranslationServer.Translate("Party");

	public static string EmoteNoText => TranslationServer.Translate("No");

	public static string EmoteYesText => TranslationServer.Translate("Yes");

	public static string EmoteGreetText => TranslationServer.Translate("Greet");

	public static string EmoteSitText => TranslationServer.Translate("Sit");

	public static string ItemMegaphoneText => TranslationServer.Translate("Megaphone");

	public static string ItemSqueakersText => TranslationServer.Translate("Squeakers");

	public static string ItemDeepDishPizzaText => TranslationServer.Translate("Deep Dish Pizza");

	public static string ModeNameStandardText => TranslationServer.Translate("Standard");

	public static string ModeNameChallengeText => TranslationServer.Translate("Weekly Challenge");

	public static string SteamWorkshopText => TranslationServer.Translate("Steam Workshop");

	public static string StorePageAbout => TranslationServer.Translate("[p]Pratfall is a game where you fall, dig, explode and rescue your dog! Navigate deadly caves solo or with friends in this chaotic co-op adventure. Team up with friends and watch your step on this journey full of traps, hazards, and the most deadly force of all: gravity. Will you jump into the unknown to rescue your dog?[\\/p][p][img src=&quot;{STEAM_APP_IMAGE}\\/extras\\/pratfall_descr_01&quot;][\\/img][\\/p][p][b]RESCUE YOUR DOG[\\/b][\\/p][p]Wait, why is there even a construction site in this dog park? Your best friend fell down a hole and needs your help! Grab a helmet, a pickaxe, and some friends to head after your buddy.[\\/p][p][img src=&quot;{STEAM_APP_IMAGE}\\/extras\\/pratfall_descr_04&quot;][\\/img][\\/p][p][\\/p][p][b]DON'T FALL (TOO MUCH)[\\/b][\\/p][p]There’s a huge system of caves down there, and this rescue mission might be tougher than expected! Luckily,\u00a0[i]someone[\\/i] ordered a bunch of items that are scattered and buried all over the place. Find food to recover from injuries, use ziplines to cross crevasses, or create your own path with your pickaxe, drill, and magic beans. Don't forget to light the way with flares, it's dark down there![\\/p][p][img src=&quot;{STEAM_APP_IMAGE}\\/extras\\/pratfall_descr_02&quot;][\\/img][\\/p][p][\\/p][p][b]GO DOWN TOGETHER[\\/b][\\/p][p]Turns out, it's not only you who is missing their best bud! All the dogs are gone! Watch out for your friends, catch them if they fall. Too clumsy to catch? Revive them if they're down. Or don't. Feed them weird stuff, toss them a bomb, and see what happens.[\\/p][p][img src=&quot;{STEAM_APP_IMAGE}\\/extras\\/pratfall_descr_03&quot;][\\/img][\\/p][p][\\/p][p][b]FEATURES[\\/b][\\/p][list][*][p]Online co-op for up to 4 friends or offline singleplayer (4 players tested, but more is possible, try it out!)[\\/p][\\/*][*][p]Voice proximity chat[\\/p][\\/*][*][p]Dogs[\\/p][\\/*][*][p]Every run is different with 3 procedurally generated biomes[\\/p][\\/*][*][p]Destructible terrain, interactive items, and explosive chaos[\\/p][\\/*][*][p]Cosmetics[\\/p][\\/*][*][p]Full key remapping and gamepad support[\\/p][\\/*][*][p]Fall damage is included[\\/p][\\/*][*][p]Mistakenly spelled as &quot;Prattfall&quot;[\\/p][\\/*][\\/list]");

	public static string StorePageShortDescription => TranslationServer.Translate("A co-op game where you fall, dig, and explode your way down a dangerous cave system to find your lost dog.\\r\\nCatch your friends and watch your step on this journey full of traps, hazards, and the most deadly force of all: gravity.\\r\\nWill you jump into the unknown to rescue your dog?");

	public static string SupporterPackStorePageAbout => TranslationServer.Translate("[p]The [b]Pratfall - Supporter Pack[\\/b] is for those who wish to [b]support us[\\/b] even more in developing our games and also show it off to their friends.\\r\\n[\\/p][p][img src=&quot;{STEAM_APP_IMAGE}\\/extras\\/timeline_1&quot;][\\/img][\\/p][p]It includes:[\\/p][p]- Fan #1 Hat (jiggly)[\\/p][p]- Fan #1 Shirt[\\/p][p]- Tracker Hat (Players Caught)[\\/p][p]- Tracker Hat (Deaths)[\\/p][p]- Tracker Hat (Dog Rescues)[\\/p][p]- This Is Fine Shirt\\r\\n[\\/p][p][\\/p][p]These are purely cosmetic additions.[\\/p][p][\\/p][p][b]Thank you very much! &lt;3[\\/b][\\/p]");

	public static string SupporterPackStorePageShortDescription => TranslationServer.Translate("The Pratfall - Supporter Pack is for those who wish to support us even more in developing our games and also show it off to their friends.");

	public static string GameModePreset => TranslationServer.Translate("Preset");

	public static string GameModeCustom => TranslationServer.Translate("Custom");

	public static string CustomPresetDefault => TranslationServer.Translate("Default");

	public static string CustomPresetMoon => TranslationServer.Translate("Moon");

	public static string CustomPresetHardcore => TranslationServer.Translate("Hardcore");

	public static string CustomPresetPeaceful => TranslationServer.Translate("Peaceful");

	public static string CustomPresetEasy => TranslationServer.Translate("Easy");

	public static string CustomPresetInfinite => TranslationServer.Translate("Infinite");

	public static string CustomPresetSurvival => TranslationServer.Translate("Survival");

	public static string CustomPresetWildWest => TranslationServer.Translate("Wild West");

	public static string CustomPresetVolcano => TranslationServer.Translate("Volcano");

	public static string CustomPresetBouncyCastle => TranslationServer.Translate("Bouncy Castle");

	public static string CustomPresetSummit => TranslationServer.Translate("Summit");

	public static string CustomPresetCustom => TranslationServer.Translate("Custom");

	public static string CustomModeGeneral => TranslationServer.Translate("General");

	public static string CustomModePlayer => TranslationServer.Translate("Player");

	public static string CustomModeItems => TranslationServer.Translate("Items");

	public static string CustomModeEnemies => TranslationServer.Translate("Enemies");

	public static string CustomModeCave => TranslationServer.Translate("Cave");

	public static string CustomModeCaveGeneration => TranslationServer.Translate("Cave Generation");

	public static string CustomModeCaveGenerationAllBiomes => TranslationServer.Translate("All Biomes");

	public static string CustomModeCaveGenerationDirtBiome => TranslationServer.Translate("Dirt Biome");

	public static string CustomModeCaveGenerationIceBiome => TranslationServer.Translate("Ice Biome");

	public static string CustomModeCaveGenerationLavaBiome => TranslationServer.Translate("Lava Biome");

	public static string CustomModeBiomeLength => TranslationServer.Translate("Biome Length");

	public static string CustomModeBiomeLengthVeryShort => TranslationServer.Translate("Very Short");

	public static string CustomModeBiomeLengthShort => TranslationServer.Translate("Short");

	public static string CustomModeBiomeLengthDefault => TranslationServer.Translate("Default");

	public static string CustomModeBiomeLengthLong => TranslationServer.Translate("Long");

	public static string CustomModeBiomeLengthVeryLong => TranslationServer.Translate("Very Long");

	public static string CustomModeBiomeLengthInfinite => TranslationServer.Translate("Infinite");

	public static string CustomModeFixedSeed => TranslationServer.Translate("Fixed Seed");

	public static string CustomModeSeed => TranslationServer.Translate("Seed");

	public static string CustomModeInverted => TranslationServer.Translate("Inverted");

	public static string CustomModeReverse => TranslationServer.Translate("Reverse");

	public static string CustomModeBottomUp => TranslationServer.Translate("Bottom-Up");

	public static string CustomModeHydrantRetries => TranslationServer.Translate("Hydrant Retries");

	public static string CustomModeHydrantRetriesOff => TranslationServer.Translate("Off");

	public static string CustomModeHydrantRetriesInfinite => TranslationServer.Translate("Infinite");

	public static string CustomModeDisableDirectRevive => TranslationServer.Translate("Disable Direct Revive");

	public static string CustomModeDisableHydrantRevive => TranslationServer.Translate("Disable Hydrant Revive/Checkpoint");

	public static string CustomModeExplosionRadius => TranslationServer.Translate("Explosion Radius");

	public static string CustomModeExplosionDamage => TranslationServer.Translate("Explosion Damage");

	public static string CustomModeExplosionDamageOff => TranslationServer.Translate("Off");

	public static string CustomModeLowGravity => TranslationServer.Translate("Low Gravity");

	public static string CustomModeFallDamage => TranslationServer.Translate("Fall Damage");

	public static string CustomModeFallDamageOff => TranslationServer.Translate("Off");

	public static string CustomModeLow => TranslationServer.Translate("Low");

	public static string CustomModeDefault => TranslationServer.Translate("Default");

	public static string CustomModeHigh => TranslationServer.Translate("High");

	public static string CustomModeFallRagdoll => TranslationServer.Translate("Fall Ragdoll");

	public static string CustomModeHealthDrain => TranslationServer.Translate("Health Drain");

	public static string CustomModeDisableRagdollWhenHitByItems => TranslationServer.Translate("Disable Ragdoll When Hit by Items");

	public static string CustomModeDisableJump => TranslationServer.Translate("Disable Jump");

	public static string CustomModeDisableGlowsticks => TranslationServer.Translate("Disable Glowsticks");

	public static string CustomModeDisablePickaxe => TranslationServer.Translate("Disable Pickaxe");

	public static string CustomModeHighSpeedPickaxe => TranslationServer.Translate("High Speed Pickaxe");

	public static string CustomModePickaxeStrength => TranslationServer.Translate("Pickaxe Strength");

	public static string CustomModePackageAmount => TranslationServer.Translate("Package Amount");

	public static string CustomModeSnackBoxAmount => TranslationServer.Translate("Snack Box Amount");

	public static string CustomModeBeanBoxAmount => TranslationServer.Translate("Silly Beans Pack Amount");

	public static string CustomModeReviveIdolAmount => TranslationServer.Translate("Revive/Checkpoint Idol Amount");

	public static string CustomModeInfiniteAmmo => TranslationServer.Translate("Infinite Ammo");

	public static string CustomModeActiveItems => TranslationServer.Translate("Active Items");

	public static string CustomModeDisableAll => TranslationServer.Translate("Disable All");

	public static string CustomModeEnableAll => TranslationServer.Translate("Enable All");

	public static string CustomModeActiveFood => TranslationServer.Translate("Active Food");

	public static string CustomModeEnemyAmount => TranslationServer.Translate("Enemy Amount");

	public static string CustomModeWorm => TranslationServer.Translate("Worm");

	public static string CustomModeBonkBat => TranslationServer.Translate("Bonk Bat");

	public static string CustomModeBoomBat => TranslationServer.Translate("Boom Bat");

	public static string CustomModeBiteBat => TranslationServer.Translate("Bite Bat");

	public static string CustomModeSwapMaterials => TranslationServer.Translate("Swap Materials");

	public static string CustomModeMaterialDirt => TranslationServer.Translate("Dirt");

	public static string CustomModeMaterialConcrete => TranslationServer.Translate("Concrete");

	public static string CustomModeMaterialHardRock => TranslationServer.Translate("Hard Rock");

	public static string CustomModeMaterialIce => TranslationServer.Translate("Ice");

	public static string CustomModeMaterialSnow => TranslationServer.Translate("Snow");

	public static string CustomModeMaterialHardIce => TranslationServer.Translate("Hard Ice");

	public static string CustomModeMaterialLava => TranslationServer.Translate("Lava");

	public static string CustomModeMaterialObsidian => TranslationServer.Translate("Obsidian");

	public static string CustomModeMaterialCrust => TranslationServer.Translate("Crust");

	public static string CustomModeMaterialAshCrust => TranslationServer.Translate("Ash Crust");

	public static string CustomModeMaterialVine => TranslationServer.Translate("Vine");

	public static string CustomModeMaterialFoam => TranslationServer.Translate("Foam");

	public static string CustomModeMaterialCheese => TranslationServer.Translate("Cheese");

	public static string CustomModeMaterialPop => TranslationServer.Translate("Pop");

	public static string CustomModeMaterialCloud => TranslationServer.Translate("Cloud");

	public static string CustomModeCarpet => TranslationServer.Translate("Carpet");

	public static string CustomModeActiveHazards => TranslationServer.Translate("Active Hazards");

	public static string CustomModeBonkShroom => TranslationServer.Translate("Bonk Shroom");

	public static string CustomModeMineTrap => TranslationServer.Translate("Mine Trap");

	public static string CustomModeDrillTrap => TranslationServer.Translate("Drill Trap");

	public static string CustomModeLavaBubble => TranslationServer.Translate("Lava Bubble");

	public static string CustomModeActivePlants => TranslationServer.Translate("Active Plants");

	public static string CustomModePlantsCucumber => TranslationServer.Translate("Cucumber");

	public static string CustomModePlantsWildMint => TranslationServer.Translate("Wild Mint");

	public static string CustomModePlantsSplashberry => TranslationServer.Translate("Splash Berry");

	public static string CustomModeClodChance => TranslationServer.Translate("Clod Chance");

	public static string CustomModeCustomize => TranslationServer.Translate("Customize");

	public static string CustomModeView => TranslationServer.Translate("View");

	public static string CustomModeOnlyHost => TranslationServer.Translate("Only the host can customize");

	public static string CustomModeOn => TranslationServer.Translate("On");

	public static string CustomModeOff => TranslationServer.Translate("Off");

	public static string CustomModeDescription => TranslationServer.Translate("Play how you like.\nAchievements are disabled.");

	public static string CustomModeDescription_PS5 => TranslationServer.Translate("Play how you like.\nTrophies are disabled.");

	public static string TrophiesText => TranslationServer.Translate("Trophies");

	public static string QualityPresetText => TranslationServer.Translate("Quality Preset");

	public static string AutoDetectQualityText => TranslationServer.Translate("Auto-detect");

	public static string HighFrameRateText => TranslationServer.Translate("Uncapped Framerate");

	public static string PerformanceOverlayText => TranslationServer.Translate("Performance Overlay");

	public static string PerformanceOverlayDetailedText => TranslationServer.Translate("Detailed");

	public static string SessionEndedHostLeftText => PlatformTerm("The session has ended. The host left or the connection to the host was lost.", TranslationServer.Translate("The session has ended. The host left or the connection to the host was lost."), TranslationServer.Translate("The session has ended. The host left or the connection to the host was lost.", "PlayStation"), TranslationServer.Translate("The session has ended. The host left or the connection to the host was lost.", "Nintendo"));

	public static string SessionEndedKickedText => PlatformTerm("You have been removed from the session by the host.", TranslationServer.Translate("You have been removed from the session by the host."), TranslationServer.Translate("You have been removed from the session by the host.", "PlayStation"), TranslationServer.Translate("You have been removed from the session by the host.", "Nintendo"));

	public static string PlatinumTrophyTitle => TranslationServer.Translate("Top Dog");

	public static string PlatinumTrophyDescription => TranslationServer.Translate("Your dog is your everything.");

	public static string CustomModeShowTimer => TranslationServer.Translate("Show Timer");

	public static string CustomModeRemoveAllRagdolling => TranslationServer.Translate("Remove all ragdolling");

	public static string DisableCameraMovementOnRagdoll => TranslationServer.Translate("Disable camera movement on ragdoll");

	public static string CustomModePermanentFreezePopEffect => TranslationServer.Translate("Permanent Freeze Pop Effect");

	public static string CustomModePermanentFreezePopEffect2 => TranslationServer.Translate("Swap Material Around Player");

	public static string CustomModeStartingHealth => TranslationServer.Translate("Starting Health");

	public static string CustomModeDisableLavaDamage => TranslationServer.Translate("Disable Damage From Lava");

	public static string CustomModeDisableEnemyDamage => TranslationServer.Translate("Disable Damage From Enemies");

	public static string CustomModeDisableAllDamage => TranslationServer.Translate("Disable All Damage");

	public static string CustomModePlayerLightIntensity => TranslationServer.Translate("Player Light Intensity");

	public static string CustomModeDoubleJump => TranslationServer.Translate("Double Jump");

	public static string CustomModePickaxeRange => TranslationServer.Translate("Pickaxe Range");

	public static string CustomModeGlowstickLightIntensity => TranslationServer.Translate("Glowstick Light Intensity");

	public static string CustomModeDisableFallRagdoll => TranslationServer.Translate("Disable Ragdoll On Fall");

	public static string CustomModeDisableHitRagdoll => TranslationServer.Translate("Disable Ragdoll On Item Hit");

	public static string CustomModeDisableExplosionRagdoll => TranslationServer.Translate("Disable Ragdoll On Explosion");

	public static string CustomModeDisableAllRagdoll => TranslationServer.Translate("Disable All Ragdoll");

	public static string CustomModeMusic => TranslationServer.Translate("Music");

	public static string MultiplayerRoomCode => TranslationServer.Translate("Room Code");

	public static string MultiplayerNatTypeOpen => TranslationServer.Translate("Open");

	public static string MultiplayerNatTypeModerate => TranslationServer.Translate("Moderate");

	public static string MultiplayerNatTypeStrict => TranslationServer.Translate("Strict");

	public static string MultiplayerMaxPlayers => TranslationServer.Translate("Max Players");

	public static string MultiplayerShowRoomCode => TranslationServer.Translate("Show Room Code");

	public static string MultiplayerRoomCodeErrorMaxPlayers => TranslationServer.Translate("Lobby is full");

	public static string MultiplayerNotConnected => TranslationServer.Translate("Server unreachable");

	public static string DoneText => TranslationServer.Translate("Done");

	public static string MidGameJoinAlert => TranslationServer.Translate("A player wants to join the game.");

	public static string MidGameJoinAlertAccept => TranslationServer.Translate("Accept");

	public static string MidGameJoinAlertDecline => TranslationServer.Translate("Decline");

	public static string MidGameJoinPopupTitle => TranslationServer.Translate("Accept join");

	public static string MidGameJoinPopupDescription => TranslationServer.Translate("This will reload the cave at the last hydrant.");

	public static string MidGameJoinPopupAccept => TranslationServer.Translate("Accept");

	public static string MidGameJoinPopupCancel => TranslationServer.Translate("Cancel");

	public static string GoldSingleplayerBonusText => TranslationServer.Translate("Singleplayer Bonus");

	public static string SupporterPackPickaxe => TranslationServer.Translate("- Fan #1 Pickaxe");

	public static string SupporterPackDogHat => "- " + TranslationServer.Translate("Dog Plushie Hat");

	public static string OnlyHostGameStartTooltip => TranslationServer.Translate("Only the host can start the game");

	public static string FlagShirtDescriptionText => TranslationServer.Translate("Input a country code to change the flag\n(e.g. USA = US, Brazil = BR, Germany = DE)");

	public static string NetworkSelectSteamText => TranslationServer.Translate("Play only with Steam players");

	public static string NetworkSelectEosTitle => TranslationServer.Translate("Crossplay");

	public static string NetworkSelectEosText => TranslationServer.Translate("Play with players on Steam and other platforms");

	public static string RichPresenceHub => TranslationServer.Translate("Walking their dog");

	public static string RichPresenceMenu => TranslationServer.Translate("In menu");

	public static string RichPresenceCave => TranslationServer.Translate("Rescuing their dog");

	public static string RichPresenceCaveSteam => TranslationServer.Translate("Rescuing their dog depth: %depth%");

	public static string MobileMicrophoneUsageText => PlatformTerm("Pratfall uses the microphone for voice chat with other players.", TranslationServer.Translate("Pratfall uses the microphone for voice chat with other players."), TranslationServer.Translate("Pratfall uses the microphone for voice chat with other players.", "PlayStation"), TranslationServer.Translate("Pratfall uses the microphone for voice chat with other players.", "Nintendo"));

	public static string MobileMicrophoneDeniedText => PlatformTerm("Microphone access was denied. You can allow it in your device settings to use voice chat.", TranslationServer.Translate("Microphone access was denied. You can allow it in your device settings to use voice chat."), TranslationServer.Translate("Microphone access was denied. You can allow it in your device settings to use voice chat.", "PlayStation"), TranslationServer.Translate("Microphone access was denied. You can allow it in your device settings to use voice chat.", "Nintendo"));

	public static string MobileSignInLeaderboardText => TranslationServer.Translate("Sign in to {0} to see the leaderboard.");

	public static string MobileSignInText => TranslationServer.Translate("Sign in");

	public static string MobileSignInFailedText => TranslationServer.Translate("Couldn't sign in to {0}. Achievements and the leaderboard are unavailable.");

	public static string MobileCloudSaveRestoredText => PlatformTerm("Your progress was restored from the cloud.", TranslationServer.Translate("Your progress was restored from the cloud."), TranslationServer.Translate("Your progress was restored from the cloud.", "PlayStation"), TranslationServer.Translate("Your progress was restored from the cloud.", "Nintendo"));

	public static string StoreBuyText => PlatformTerm("Buy", TranslationServer.Translate("Buy"), TranslationServer.Translate("Buy", "PlayStation"), TranslationServer.Translate("Buy", "Nintendo"));

	public static string StoreRestorePurchasesText => PlatformTerm("Restore Purchases", TranslationServer.Translate("Restore Purchases"), TranslationServer.Translate("Restore Purchases", "PlayStation"), TranslationServer.Translate("Restore Purchases", "Nintendo"));

	public static string StorePurchaseFailedText => PlatformTerm("Purchase failed. Please try again.", TranslationServer.Translate("Purchase failed. Please try again."), TranslationServer.Translate("Purchase failed. Please try again.", "PlayStation"), TranslationServer.Translate("Purchase failed. Please try again.", "Nintendo"));

	public static string StorePurchasePendingText => PlatformTerm("Purchase pending", TranslationServer.Translate("Purchase pending"), TranslationServer.Translate("Purchase pending", "PlayStation"), TranslationServer.Translate("Purchase pending", "Nintendo"));

	public static string StorePurchaseThanksText => TranslationServer.Translate("Thank you for your support!");

	public static string TouchControlsText => PlatformTerm("Touch Controls", TranslationServer.Translate("Touch Controls"), TranslationServer.Translate("Touch Controls", "PlayStation"), TranslationServer.Translate("Touch Controls", "Nintendo"));

	public static string TouchButtonSizeText => PlatformTerm("Button Size", TranslationServer.Translate("Button Size"), TranslationServer.Translate("Button Size", "PlayStation"), TranslationServer.Translate("Button Size", "Nintendo"));

	public static string TouchButtonOpacityText => PlatformTerm("Button Opacity", TranslationServer.Translate("Button Opacity"), TranslationServer.Translate("Button Opacity", "PlayStation"), TranslationServer.Translate("Button Opacity", "Nintendo"));

	public static string TouchEditLayoutText => TranslationServer.Translate("Edit Layout");

	public static string TouchResetLayoutText => TranslationServer.Translate("Reset Layout");

	public static string TouchPickaxeText => TranslationServer.Translate("Pickaxe");

	public static string TouchPauseText => TranslationServer.Translate("Pause");

	public static string TouchDropText => TranslationServer.Translate("Drop / Throw (hold)");

	public static string TouchCatchText => TranslationServer.Translate("Catch (hold)");

	public static string TouchPingText => TranslationServer.Translate("Ping A Point");

	public static string TouchJumpText => TranslationServer.Translate("Jump");

	public static string TouchFlareText => TranslationServer.Translate("Flare");

	public static string TouchInteractText => TranslationServer.Translate("Interact");

	public static string TouchSprintText => TranslationServer.Translate("Sprint");

	public static string TouchUseText => TranslationServer.Translate("Use");

	public static string TouchEmoteText => TranslationServer.Translate("Emote");

	public static string TouchNextItemText => TranslationServer.Translate("Next Item");

	public static string TouchSpectatePreviousText => TranslationServer.Translate("Spectate Previous Player");

	public static string TouchSpectateNextText => TranslationServer.Translate("Spectate Next Player");

	public static string TouchConfirmText => TranslationServer.Translate("CONFIRM");

	public static string TouchHideButtonText => PlatformTerm("Hide Button", TranslationServer.Translate("Hide Button"), TranslationServer.Translate("Hide Button", "PlayStation"), TranslationServer.Translate("Hide Button", "Nintendo"));

	public static string TouchDiscardChangesTitleText => TranslationServer.Translate("Discard Changes?");

	public static string TouchDiscardChangesText => TranslationServer.Translate("Your changes to the layout will be lost.");

	public static string MobileGraphicsHeatHintText => TranslationServer.Translate("Higher settings can make your device warm and drain the battery faster.");

	public static string GetUnlockedBySeasonalEventText(SeasonalEvent seasonalEvent)
	{
		if (seasonalEvent == SeasonalEvent.Halloween)
		{
			return TranslationServer.Translate("Unlocked during the Halloween event");
		}
		return "";
	}

	private static string PlatformTerm(string source, string plain, string playStation, string nintendo)
	{
		return plain;
	}
}
