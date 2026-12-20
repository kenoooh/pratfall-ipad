using Godot;

public static class QualityPresets
{
	private struct MobileValues
	{
		public float ResolutionScale;

		public int MaxFps;

		public ShadowQuality ShadowQuality;

		public int ItemLightBudget;

		public MeshDetail MeshDetail;

		public AnisotropicFiltering AnisotropicFiltering;

		public FoliageDensity FoliageDensity;
	}

	private struct EffectValues
	{
		public EffectQuality AmbientOcclusion;

		public EffectQuality VolumetricFog;

		public PlayerLightShadows PlayerLightShadows;

		public MeshDetail MeshDetail;

		public AnisotropicFiltering AnisotropicFiltering;
	}

	public static bool IsAvailable => !Game.Platform.IsConsole();

	public static QualityPreset GetRecommended(out string reason)
	{
		HardwarePerformanceClass performanceClass = Game.Platform.GetPerformanceClass(out var classReason);
		reason = classReason;
		if (PcHardwareDetection.Current.IsSteamDeck)
		{
			reason = "Steam Deck";
			return QualityPreset.Medium;
		}
		return performanceClass switch
		{
			HardwarePerformanceClass.Low => QualityPreset.Low, 
			HardwarePerformanceClass.High => QualityPreset.High, 
			_ => QualityPreset.Medium, 
		};
	}

	public static void Apply(VideoSettings settings, QualityPreset preset)
	{
		if (preset == QualityPreset.Custom)
		{
			return;
		}
		if (Game.Platform.IsMobile())
		{
			ApplyMobile(settings, preset);
			return;
		}
		settings.ResolutionScaleFactor = 1f;
		settings.Antialiasing = Antialiasing.Fxaa;
		switch (preset)
		{
		case QualityPreset.Low:
			settings.DynamicResolution = true;
			settings.ShadowQuality = ShadowQuality.Low;
			settings.FoliageDensity = FoliageDensity.Medium;
			settings.AnimationLod = true;
			break;
		case QualityPreset.High:
			settings.DynamicResolution = false;
			settings.ShadowQuality = ShadowQuality.High;
			settings.FoliageDensity = FoliageDensity.High;
			settings.AnimationLod = false;
			break;
		default:
			settings.DynamicResolution = IsSteamDeck();
			settings.ShadowQuality = ShadowQuality.Medium;
			settings.FoliageDensity = FoliageDensity.High;
			settings.AnimationLod = false;
			break;
		}
		SetEffects(settings, preset);
	}

	public static void ApplyRecommendedOnFirstStart(VideoSettings settings)
	{
		if (IsAvailable && !Game.Platform.IsMobile())
		{
			QualityPreset preset = GetRecommended(out var _);
			Apply(settings, preset);
		}
	}

	private static bool IsSteamDeck()
	{
		return PcHardwareDetection.Current.IsSteamDeck;
	}

	public static QualityPreset GetMatching(VideoSettings settings)
	{
		if (Game.Platform.IsMobile())
		{
			return GetMatchingMobile(settings);
		}
		if (!Mathf.IsEqualApprox(settings.ResolutionScaleFactor, 1f) || settings.Antialiasing != Antialiasing.Fxaa)
		{
			return QualityPreset.Custom;
		}
		if (settings.ShadowQuality == ShadowQuality.Low && settings.FoliageDensity == FoliageDensity.Medium && settings.AnimationLod && HasEffects(settings, QualityPreset.Low))
		{
			return QualityPreset.Low;
		}
		if (settings.ShadowQuality == ShadowQuality.Medium && settings.FoliageDensity == FoliageDensity.High && !settings.AnimationLod && HasEffects(settings, QualityPreset.Medium))
		{
			return QualityPreset.Medium;
		}
		if (settings.ShadowQuality == ShadowQuality.High && settings.FoliageDensity == FoliageDensity.High && !settings.AnimationLod && HasEffects(settings, QualityPreset.High))
		{
			return QualityPreset.High;
		}
		return QualityPreset.Custom;
	}

	public static void RestoreMobileMeasurement(VideoSettings settings)
	{
	}

	public static void MeasureMobileHardware(Viewport viewport)
	{
	}

	private static MobileValues GetMobileValues(QualityPreset preset)
	{
		return preset switch
		{
			QualityPreset.Low => new MobileValues
			{
				ResolutionScale = 0.4f,
				MaxFps = 30,
				ShadowQuality = ShadowQuality.VeryLow,
				ItemLightBudget = 4,
				MeshDetail = MeshDetail.Low,
				AnisotropicFiltering = AnisotropicFiltering.Off,
				FoliageDensity = FoliageDensity.Medium
			}, 
			QualityPreset.High => new MobileValues
			{
				ResolutionScale = 0.85f,
				MaxFps = 60,
				ShadowQuality = ShadowQuality.Medium,
				ItemLightBudget = 0,
				MeshDetail = MeshDetail.High,
				AnisotropicFiltering = AnisotropicFiltering.X4,
				FoliageDensity = FoliageDensity.High
			}, 
			_ => new MobileValues
			{
				ResolutionScale = 0.7f,
				MaxFps = 30,
				ShadowQuality = ShadowQuality.Low,
				ItemLightBudget = 6,
				MeshDetail = MeshDetail.Medium,
				AnisotropicFiltering = AnisotropicFiltering.X2,
				FoliageDensity = FoliageDensity.Medium
			}, 
		};
	}

	private static void ApplyMobile(VideoSettings settings, QualityPreset preset)
	{
		MobileValues values = GetMobileValues(preset);
		settings.ResolutionScaleFactor = values.ResolutionScale;
		settings.MaxFps = values.MaxFps;
		settings.ShadowQuality = values.ShadowQuality;
		settings.ItemLightBudget = values.ItemLightBudget;
		settings.MeshDetail = values.MeshDetail;
		settings.AnisotropicFiltering = values.AnisotropicFiltering;
		settings.FoliageDensity = values.FoliageDensity;
	}

	private static QualityPreset GetMatchingMobile(VideoSettings settings)
	{
		for (int index = 0; index <= 2; index++)
		{
			QualityPreset preset = (QualityPreset)index;
			MobileValues values = GetMobileValues(preset);
			if (Mathf.IsEqualApprox(settings.ResolutionScaleFactor, values.ResolutionScale) && settings.MaxFps == values.MaxFps && settings.ShadowQuality == values.ShadowQuality && settings.ItemLightBudget == values.ItemLightBudget && settings.MeshDetail == values.MeshDetail && settings.AnisotropicFiltering == values.AnisotropicFiltering && settings.FoliageDensity == values.FoliageDensity)
			{
				return preset;
			}
		}
		return QualityPreset.Custom;
	}

	private static void SetEffects(VideoSettings settings, QualityPreset preset)
	{
		EffectValues effects = GetEffects(preset);
		settings.AmbientOcclusion = effects.AmbientOcclusion;
		settings.VolumetricFog = effects.VolumetricFog;
		settings.PlayerLightShadows = effects.PlayerLightShadows;
		settings.MeshDetail = effects.MeshDetail;
		settings.AnisotropicFiltering = effects.AnisotropicFiltering;
	}

	private static bool HasEffects(VideoSettings settings, QualityPreset preset)
	{
		EffectValues effects = GetEffects(preset);
		if (settings.AmbientOcclusion == effects.AmbientOcclusion && settings.VolumetricFog == effects.VolumetricFog && settings.PlayerLightShadows == effects.PlayerLightShadows && settings.MeshDetail == effects.MeshDetail)
		{
			return settings.AnisotropicFiltering == effects.AnisotropicFiltering;
		}
		return false;
	}

	private static EffectValues GetEffects(QualityPreset preset)
	{
		EffectValues effects = new EffectValues
		{
			AmbientOcclusion = EffectQuality.Medium,
			VolumetricFog = EffectQuality.Medium,
			PlayerLightShadows = PlayerLightShadows.All,
			MeshDetail = MeshDetail.Medium,
			AnisotropicFiltering = AnisotropicFiltering.X4
		};
		switch (preset)
		{
		case QualityPreset.Low:
			effects.AmbientOcclusion = EffectQuality.Off;
			effects.VolumetricFog = EffectQuality.Low;
			effects.PlayerLightShadows = PlayerLightShadows.Own;
			effects.MeshDetail = MeshDetail.Low;
			effects.AnisotropicFiltering = AnisotropicFiltering.X2;
			break;
		case QualityPreset.High:
			effects.AmbientOcclusion = EffectQuality.High;
			effects.VolumetricFog = EffectQuality.High;
			effects.MeshDetail = MeshDetail.High;
			effects.AnisotropicFiltering = AnisotropicFiltering.X16;
			break;
		}
		return effects;
	}
}
