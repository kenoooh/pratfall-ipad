using Godot;

[GlobalClass]
public partial class GameModeCustomConfig : GameModeBaseConfig
{
	[Export(PropertyHint.None, "")]
	public BiomeGenerationConfig BiomeGenerationConfig;

	[Export(PropertyHint.None, "")]
	public BiomeGenerationConfig BiomeDemoGenerationConfig;

	public override void OnRunStart()
	{
		if (CustomGameManager.Instance.IsValid() && CustomGameManager.Instance.Settings != null)
		{
			Analytics.Track("CustomGameStartNew", GetAnalyticsPackage());
		}
	}

	public override void OnRunEnd(bool success)
	{
	}

	public override int GetWorldSeed()
	{
		int seed = GD.RandRange(-10000, 10000);
		if (CustomGameManager.GetGameSettings(CustomGameSettings.UseFixedSeed, defaultValue: false))
		{
			seed = CustomGameManager.GetGameSettings(CustomGameSettings.FixedSeed, seed);
		}
		return seed;
	}

	public override BiomeGenerationConfig GetBiomeGenerationConfig()
	{
		return BiomeGenerationConfig;
	}

	public override bool GetAllowCrowdControl()
	{
		return true;
	}

	public override bool GetIsSingleBiomeRun()
	{
		return CustomGameManager.GetGameSettings(CustomGameSettings.SingleBiome, CustomGameSettingsSingleBiome.AllBiomes) != CustomGameSettingsSingleBiome.AllBiomes;
	}

	public override string ToString()
	{
		return "Custom";
	}

	private AnalyticsCustomGameStart GetAnalyticsPackage()
	{
		AnalyticsCustomGameStart package = new AnalyticsCustomGameStart
		{
			SeedString = CustomGameManager.Instance.FixedSeedString
		};
		if (PlayerManager.Instance.IsValid())
		{
			package.PlayerNum = PlayerManager.Instance.GetAllPlayer().Count;
		}
		if (GameController.Instance.IsValid())
		{
			package.GameplayId = GameController.Instance.SessionId_Gameplay;
		}
		if (GameController.Instance.IsValid())
		{
			package.RunId = GameController.Instance.SessionId_Run;
		}
		package.S1 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.BiomeLength, 2);
		package.S2 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.Reverse, 0);
		package.S3 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.LowGravity, 0);
		package.S4 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.CheckpointAtHydrant, 0);
		package.S5 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.DisableDirectRevive, 0);
		package.S6 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.DisableHydrantRevive, 0);
		package.S7 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ExplosionRadius, 100);
		package.S8 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ExplosionDamage, 100);
		package.S9 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.SingleBiome, 0);
		package.S10 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.FixedSeed, 0);
		package.S11 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.FallDamage, 2);
		package.S12 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.FallRagdoll, 1);
		package.S13 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.HighSpeedPickaxe, 0);
		package.S14 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.DiggingStrength, 100);
		package.S15 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.PackageSpawnRate, 2);
		package.S16 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.SnackBoxSpawnRate, 2);
		package.S17 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ReviveSpawnRate, 2);
		package.S18 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.InfiniteAmmo, 0);
		package.S19 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.WormSpawnFrequency, 2);
		package.S20 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.BatKickSpawnFrequency, 2);
		package.S21 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.BatBombSpawnFrequency, 2);
		package.S22 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.BatEatSpawnFrequency, 2);
		package.S23 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.HealthDrain, 0);
		package.S24 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.DisableRagdollWhenHitByItems, 0);
		package.S25 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.DisableJump, 0);
		package.S26 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.DisableGlowsticks, 0);
		package.S27 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.DisablePickaxe, 0);
		package.S28 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.UseFixedSeed, 0);
		package.S29 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.SelectedPreset, 0);
		package.S30 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.SelectedDifficulty, 2);
		package.S31 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ClodChance, 1);
		package.S101 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.HazardMine, 0);
		package.S102 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.HazardDiggingTrap, 0);
		package.S103 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.HazardBonkShroom, 0);
		package.S104 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.HazardLavaBubble, 0);
		package.S105 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.PlantCucumber, 0);
		package.S106 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.PlantWildMint, 0);
		package.S107 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.PlantSplashberry, 0);
		package.S200 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemFoodHam, 0);
		package.S201 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemFoodCannedTuna, 0);
		package.S202 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemFoodMilk, 0);
		package.S203 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemFoodFreezePop, 0);
		package.S204 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemFoodGrapeJuice, 0);
		package.S205 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemFoodDeepDishPizza, 0);
		package.S206 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemFoodSqueakers, 0);
		package.S300 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemDingus, 0);
		package.S301 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemArchBean, 0);
		package.S302 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemTrineBean, 0);
		package.S303 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemSproutPod, 0);
		package.S304 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemFoamJar, 0);
		package.S305 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemCheeseBomb, 0);
		package.S306 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemCloudBomb, 0);
		package.S307 = 0;
		package.S308 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemBomb, 0);
		package.S309 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemBeachBomb, 0);
		package.S310 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemBoomStick, 0);
		package.S311 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemTimeBomb, 0);
		package.S312 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemPopFrog, 0);
		package.S313 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemLongRangeWarp, 0);
		package.S314 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemExtractor, 0);
		package.S315 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemMegaphone, 0);
		package.S316 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemFlareGun, 0);
		package.S317 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemDrillLauncher, 0);
		package.S318 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemFoamCannon, 0);
		package.S319 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemBeamBlaster, 0);
		package.S320 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemZiplineLauncher, 0);
		package.S321 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemThumper, 0);
		package.S322 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.ItemBatHorn, 0);
		package.S400 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialStone, 0);
		package.S401 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialCrystals, 1);
		package.S402 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialRockHard, 2);
		package.S403 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialRockSoft, 3);
		package.S404 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialIce, 4);
		package.S405 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialFoam, 5);
		package.S406 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialRubber, 6);
		package.S407 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialBridge, 7);
		package.S408 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialLava, 8);
		package.S409 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialObsidian, 9);
		package.S410 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialTasty, 10);
		package.S411 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialExplosive, 11);
		package.S412 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialSnow, 12);
		package.S413 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialClouds, 13);
		package.S414 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialCarpet, 14);
		package.S415 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialIceHard, 15);
		package.S416 = CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.MaterialRockAsh, 16);
		package.Hash = package.GetHash();
		return package;
	}
}
