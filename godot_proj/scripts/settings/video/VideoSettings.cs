using System;
using Godot;

public class VideoSettings
{
	private static readonly VideoSettings _defaults = new VideoSettings();

	public static Action OnBrightnessChanged;

	public const float MobileClassifiedByModel = -1f;

	private JobHandle _applyHandle;

	private bool _isInitialApply;

	private bool _isHighFrameRateActive;

	private bool _hasOverridenWindowMode;

	private WindowMode _overridenWindowMode;

	public const int MaxVSyncInterval = 3;

	private static readonly StringName SetVSyncIntervalMethod = new StringName("window_set_vsync_interval");

	private static bool IsMobileRuntime => Game.Platform.IsMobile() || OS.GetName() == "Android" || OS.GetName() == "iOS";

	private static bool? _isVSyncIntervalSupported;

	private const double HighFrameRateMinScale = 0.67;

	private double _defaultDynamicResolutionMinScale = -1.0;

	private static int _appliedShadowQuality = 2;

	private static int _appliedMobileShadowSize = 1024;

	private int _appliedSsaoQuality = -1;

	private Vector2I _appliedFogSize = new Vector2I(-1, -1);

	private int _appliedGlowBicubic = -1;

	public static VideoSettings Defaults => _defaults;

	[Export(PropertyHint.None, "")]
	public WindowMode WindowMode { get; set; }

	[Export(PropertyHint.None, "")]
	public bool VSync { get; set; } = !Game.Platform.IsMobile();

	[Export(PropertyHint.None, "")]
	public int MaxFps { get; set; } = Game.Platform.IsMobile() ? 30 : 60;

	[Export(PropertyHint.None, "")]
	public int VSyncInterval { get; set; } = 1;

	[Export(PropertyHint.None, "")]
	public float ResolutionScaleFactor { get; set; } = Game.Platform.IsMobile() ? 0.4f : 1f;

	[Export(PropertyHint.None, "")]
	public bool DynamicResolution { get; set; } = Game.Platform.UseDynamicResolutionByDefault() || Game.Platform.GetHardwareModel() == GamePlatformHardwareModel.XboxSeriesS;

	[Export(PropertyHint.None, "")]
	public float UIScale { get; set; } = (Game.Platform.IsHandheld() || Game.Platform.IsMobile()) ? 1.3f : 1f;

	[Export(PropertyHint.None, "")]
	public float Brightness { get; set; } = 1f;

	[Export(PropertyHint.None, "")]
	public ShadowQuality ShadowQuality { get; set; } = GetDefaultShadowQuality();

	[Export(PropertyHint.None, "")]
	public Antialiasing Antialiasing { get; set; } = (!Game.Platform.IsMobile()) ? Antialiasing.Fxaa : Antialiasing.None;

	[Export(PropertyHint.None, "")]
	public FoliageDensity FoliageDensity { get; set; } = (Game.Platform.IsHandheld() || Game.Platform.IsMobile()) ? FoliageDensity.Medium : FoliageDensity.High;

	[Export(PropertyHint.None, "")]
	public bool EnableLightForPackages { get; set; }

	[Export(PropertyHint.None, "")]
	public bool AnimationLod { get; set; }

	[Export(PropertyHint.None, "")]
	public bool HighFrameRate { get; set; }

	[Export(PropertyHint.None, "")]
	public int PerformanceOverlayLevel { get; set; }

	[Export(PropertyHint.None, "")]
	public GlowQuality Glow { get; set; } = GlowQuality.High;

	[Export(PropertyHint.None, "")]
	public EffectQuality AmbientOcclusion { get; set; } = EffectQuality.Medium;

	[Export(PropertyHint.None, "")]
	public EffectQuality VolumetricFog { get; set; } = EffectQuality.Medium;

	[Export(PropertyHint.None, "")]
	public PlayerLightShadows PlayerLightShadows { get; set; } = PlayerLightShadows.All;

	[Export(PropertyHint.None, "")]
	public MeshDetail MeshDetail { get; set; } = (!Game.Platform.IsMobile()) ? MeshDetail.Medium : MeshDetail.Low;

	[Export(PropertyHint.None, "")]
	public AnisotropicFiltering AnisotropicFiltering { get; set; } = (!Game.Platform.IsMobile()) ? AnisotropicFiltering.X4 : AnisotropicFiltering.Off;

	[Export(PropertyHint.None, "")]
	public int ItemLightBudget { get; set; } = Game.Platform.IsMobile() ? 4 : 0;

	[Export(PropertyHint.None, "")]
	public float MobileMenuGpuMs { get; set; }

	public static bool IsVSyncIntervalSupported
	{
		get
		{
			bool valueOrDefault = _isVSyncIntervalSupported == true;
			if (!_isVSyncIntervalSupported.HasValue)
			{
				valueOrDefault = DisplayServer.Singleton.HasMethod(SetVSyncIntervalMethod);
				_isVSyncIntervalSupported = valueOrDefault;
				return valueOrDefault;
			}
			return valueOrDefault;
		}
	}

	public bool IsHighFrameRateActive => _isHighFrameRateActive;

	public static bool IsAntialiasingOptionAvailable => false;

	public static bool EffectSettingsAvailable
	{
		get
		{
			if (!Game.Platform.IsConsole())
			{
				return !Game.Platform.IsMobile();
			}
			return false;
		}
	}

	public void Apply(bool isInitialApply = false)
	{
		_isInitialApply = isInitialApply;
		if (_isInitialApply)
		{
			ReadCommandLineArgs();
			if (QualityPresets.IsAvailable && Game.Platform.IsMobile())
			{
				_ = MobileMenuGpuMs;
				_ = 0f;
			}
		}
		UseDefaultsForLockedSettings();
		Job.Cancel(ref _applyHandle);
		_applyHandle = WaitFrameJob.Create(delegate
		{
			if (!Game.Platform.IsConsole())
			{
				ApplyWindowMode();
				ApplyVSync();
				ApplyResolutionScaleFactor();
			}
			ApplyHighFrameRate();
			ApplyDynamicResolution();
			ApplyUIScale();
			ApplyBrightness();
			ApplyAntialiasing();
			ApplyShadowQuality();
			ApplyEffects();
			ApplyItemLightBudget();
			GraphicsProfile.ApplyGlobal(GetViewport());
			if (_isInitialApply && !SystemArguments.HasFlag("--qh-perf-overlay"))
			{
				ApplyPerformanceOverlay();
			}
		}, 1uL);
	}

	private void UseDefaultsForLockedSettings()
	{
		EnableLightForPackages = Defaults.EnableLightForPackages;
		Glow = Defaults.Glow;
		if (!Game.Platform.IsMobile())
		{
			ItemLightBudget = Defaults.ItemLightBudget;
		}
		if (!SettingsManager.ShowTestSettings)
		{
			PerformanceOverlayLevel = Defaults.PerformanceOverlayLevel;
		}
		if (Game.Platform.IsConsole() || Game.Platform.IsMobile())
		{
			DynamicResolution = Defaults.DynamicResolution;
			AnimationLod = Defaults.AnimationLod;
			VSyncInterval = Defaults.VSyncInterval;
			AmbientOcclusion = Defaults.AmbientOcclusion;
			VolumetricFog = Defaults.VolumetricFog;
			PlayerLightShadows = Defaults.PlayerLightShadows;
		}
		if (Game.Platform.IsMobile() && ShadowQuality > ShadowQuality.Medium)
		{
			ShadowQuality = ShadowQuality.Medium;
		}
		if (IsMobileRuntime)
		{
			// Keep sustained GPU load and heat within a conservative mobile budget.
			VSync = false;
			MaxFps = 30;
			ResolutionScaleFactor = Mathf.Min(ResolutionScaleFactor, 0.4f);
			DynamicResolution = true;
			ShadowQuality = ShadowQuality.VeryLow;
			AmbientOcclusion = EffectQuality.Off;
			VolumetricFog = EffectQuality.Off;
			PlayerLightShadows = PlayerLightShadows.Own;
			FoliageDensity = FoliageDensity.Low;
			MeshDetail = MeshDetail.Low;
			AnisotropicFiltering = AnisotropicFiltering.Off;
			ItemLightBudget = Mathf.Min(ItemLightBudget, 2);
		}
		if (Game.Platform.IsConsole())
		{
			ShadowQuality = Defaults.ShadowQuality;
			MeshDetail = Defaults.MeshDetail;
			AnisotropicFiltering = Defaults.AnisotropicFiltering;
		}
		if (!Game.Platform.IsConsole())
		{
			HighFrameRate = Defaults.HighFrameRate;
			return;
		}
		WindowMode = Defaults.WindowMode;
		VSync = Defaults.VSync;
		MaxFps = Defaults.MaxFps;
		ResolutionScaleFactor = Defaults.ResolutionScaleFactor;
		Antialiasing = Defaults.Antialiasing;
		FoliageDensity = Defaults.FoliageDensity;
	}

	private static ShadowQuality GetDefaultShadowQuality()
	{
		if (!Game.Platform.IsMobile())
		{
			return ShadowQuality.Medium;
		}
		return ShadowQuality.VeryLow;
	}

	public void ApplyWindowMode()
	{
		if (!Game.Platform.IsConsole() && !Game.Platform.IsMobile())
		{
			WindowMode windowMode = (_hasOverridenWindowMode ? _overridenWindowMode : WindowMode);
			Window window = SettingsManager.RootWindow;
			int primaryScreen = DisplayServer.GetPrimaryScreen();
			Vector2I primaryScreenPosition = DisplayServer.ScreenGetPosition(primaryScreen);
			Vector2I primaryScreenSize = DisplayServer.ScreenGetSize(primaryScreen);
			switch (windowMode)
			{
			case WindowMode.Borderless:
				window.Borderless = true;
				window.Size = primaryScreenSize;
				window.Position = primaryScreenPosition;
				DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
				break;
			case WindowMode.Window:
				window.Borderless = false;
				window.Size = new Vector2I(primaryScreenSize.X - 200, primaryScreenSize.Y - 200);
				window.Position = new Vector2I(primaryScreenPosition.X + 100, primaryScreenPosition.Y + 100);
				DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
				break;
			default:
				window.Position = primaryScreenPosition;
				window.Size = primaryScreenSize;
				DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
				break;
			}
		}
	}

	public int GetVSyncInterval()
	{
		if (!VSync || !IsVSyncIntervalSupported)
		{
			return 1;
		}
		return Mathf.Clamp(VSyncInterval, 1, 3);
	}

	public void ApplyVSync()
	{
		if (VSync)
		{
			DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Enabled);
			Engine.MaxFps = 0;
		}
		else
		{
			DisplayServer.WindowSetVsyncMode(DisplayServer.VSyncMode.Disabled);
			Engine.MaxFps = IsMobileRuntime ? Mathf.Clamp(MaxFps, 1, 30) : MaxFps;
		}
		if (IsVSyncIntervalSupported)
		{
			DisplayServer.Singleton.Call(SetVSyncIntervalMethod, GetVSyncInterval());
		}
		if (DynamicResolution)
		{
			UpdateDynamicResolutionTargetFrameMs();
		}
	}

	public void ApplyResolutionScaleFactor()
	{
		if (DynamicResolutionManager.Instance.IsValid() && DynamicResolutionManager.Instance.IsEnabled())
		{
			DynamicResolutionManager.Instance.SetMaxScale(ResolutionScaleFactor);
			return;
		}
		GetViewport().Scaling3DScale = ResolutionScaleFactor;
		if (Game.Platform.IsMobile())
		{
			Viewport.Scaling3DModeEnum upscaler = (Viewport.Scaling3DModeEnum)((OS.GetName() == "iOS") ? 3 : 1);
			GetViewport().Scaling3DMode = ((ResolutionScaleFactor < 0.999f) ? upscaler : Viewport.Scaling3DModeEnum.Bilinear);
		}
	}

	public void ApplyHighFrameRate()
	{
		if (Game.Platform.IsConsole())
		{
			bool num = HighFrameRate || GraphicsProfile.GetBool("hfr", defaultValue: false);
			bool isSupported = Game.Platform.IsHighFrameRateSupported();
			bool enable = num & isSupported;
			if (num)
			{
			}
			if (enable || _isHighFrameRateActive)
			{
				_isHighFrameRateActive = Game.Platform.SetHighFrameRate(enable);
			}
		}
	}

	public void ApplyDynamicResolution()
	{
		if (DynamicResolutionManager.Instance.IsValid())
		{
			DynamicResolutionManager manager = DynamicResolutionManager.Instance;
			if (_defaultDynamicResolutionMinScale < 0.0)
			{
				_defaultDynamicResolutionMinScale = manager.MinScale;
			}
			if (DynamicResolution || _isHighFrameRateActive)
			{
				manager.MinScale = IsMobileRuntime ? 0.3 : (_isHighFrameRateActive ? 0.67 : _defaultDynamicResolutionMinScale);
				UpdateDynamicResolutionTargetFrameMs();
				manager.Enable(ResolutionScaleFactor, GetViewport());
			}
			else
			{
				DynamicResolutionManager.Instance.Disable();
			}
		}
	}

	public void ApplyUIScale()
	{
		Window window = SettingsManager.RootWindow;
		if (window.IsValid())
		{
			window.ContentScaleFactor = UIScale;
		}
	}

	public void ApplyBrightness()
	{
		OnBrightnessChanged?.Invoke();
	}

	public void ApplyPerformanceOverlay()
	{
	}

	public void ApplyAntialiasing()
	{
		Viewport viewport = GetViewport();
		if (GodotHelper.GetRenderer() == GodotRenderer.Compatibility)
		{
			viewport.SetMsaa3D(Viewport.Msaa.Disabled);
			viewport.UseTaa = false;
			viewport.SetScreenSpaceAA(Viewport.ScreenSpaceAAEnum.Disabled);
			return;
		}
		if (!Game.Platform.IsMobile() && !IsAntialiasingOptionAvailable)
		{
			Antialiasing = Antialiasing.Fxaa;
		}
		switch (Antialiasing)
		{
		case Antialiasing.Fxaa:
			viewport.SetMsaa3D(Viewport.Msaa.Disabled);
			viewport.UseTaa = false;
			viewport.SetScreenSpaceAA(Viewport.ScreenSpaceAAEnum.Fxaa);
			break;
		case Antialiasing.Msaa2X:
			viewport.SetMsaa3D(Viewport.Msaa.Msaa2X);
			viewport.UseTaa = false;
			viewport.SetScreenSpaceAA(Viewport.ScreenSpaceAAEnum.Disabled);
			break;
		case Antialiasing.Msaa4X:
			viewport.SetMsaa3D(Viewport.Msaa.Msaa4X);
			viewport.UseTaa = false;
			viewport.SetScreenSpaceAA(Viewport.ScreenSpaceAAEnum.Disabled);
			break;
		case Antialiasing.Msaa8X:
			viewport.SetMsaa3D(Viewport.Msaa.Msaa8X);
			viewport.UseTaa = false;
			viewport.SetScreenSpaceAA(Viewport.ScreenSpaceAAEnum.Disabled);
			break;
		case Antialiasing.Taa:
			viewport.SetMsaa3D(Viewport.Msaa.Disabled);
			viewport.UseTaa = true;
			viewport.SetScreenSpaceAA(Viewport.ScreenSpaceAAEnum.Disabled);
			break;
		case Antialiasing.Snaa:
			viewport.SetMsaa3D(Viewport.Msaa.Disabled);
			viewport.UseTaa = false;
			viewport.SetScreenSpaceAA(Viewport.ScreenSpaceAAEnum.Smaa);
			break;
		default:
			viewport.SetMsaa3D(Viewport.Msaa.Disabled);
			viewport.UseTaa = false;
			viewport.SetScreenSpaceAA(Viewport.ScreenSpaceAAEnum.Disabled);
			break;
		}
	}

	public void ApplyShadowQuality()
	{
		Viewport viewport = GetViewport();
		SunShadowSettings.Apply(viewport.GetTree(), ShadowQuality);
		if (Game.Platform.IsMobile())
		{
			ApplyMobileShadowQuality(viewport);
		}
		else if (!Game.Platform.IsConsole() && _appliedShadowQuality != (int)ShadowQuality)
		{
			_appliedShadowQuality = (int)ShadowQuality;
			switch (ShadowQuality)
			{
			case ShadowQuality.VeryLow:
				RenderingServer.Singleton.DirectionalShadowAtlasSetSize(1024, is16Bits: true);
				RenderingServer.Singleton.DirectionalSoftShadowFilterSetQuality(RenderingServer.ShadowQuality.Hard);
				viewport.SetPositionalShadowAtlasSize(1024);
				break;
			case ShadowQuality.Low:
				RenderingServer.Singleton.DirectionalShadowAtlasSetSize(2048, is16Bits: true);
				RenderingServer.Singleton.DirectionalSoftShadowFilterSetQuality(RenderingServer.ShadowQuality.SoftVeryLow);
				viewport.SetPositionalShadowAtlasSize(2048);
				break;
			case ShadowQuality.Medium:
				RenderingServer.Singleton.DirectionalShadowAtlasSetSize(4096, is16Bits: true);
				RenderingServer.Singleton.DirectionalSoftShadowFilterSetQuality(RenderingServer.ShadowQuality.SoftLow);
				viewport.SetPositionalShadowAtlasSize(4096);
				break;
			case ShadowQuality.High:
				RenderingServer.Singleton.DirectionalShadowAtlasSetSize(4096, is16Bits: true);
				RenderingServer.Singleton.DirectionalSoftShadowFilterSetQuality(RenderingServer.ShadowQuality.SoftMedium);
				viewport.SetPositionalShadowAtlasSize(4096);
				break;
			case ShadowQuality.VeryHigh:
				RenderingServer.Singleton.DirectionalShadowAtlasSetSize(4096, is16Bits: true);
				RenderingServer.Singleton.DirectionalSoftShadowFilterSetQuality(RenderingServer.ShadowQuality.SoftHigh);
				viewport.SetPositionalShadowAtlasSize(4096);
				break;
			case ShadowQuality.Ultra:
				RenderingServer.Singleton.DirectionalShadowAtlasSetSize(4096, is16Bits: true);
				RenderingServer.Singleton.DirectionalSoftShadowFilterSetQuality(RenderingServer.ShadowQuality.SoftUltra);
				viewport.SetPositionalShadowAtlasSize(4096);
				break;
			}
		}
	}

	private void ApplyMobileShadowQuality(Viewport viewport)
	{
		int size = 1024;
		if (ShadowQuality == ShadowQuality.Low)
		{
			size = 2048;
		}
		if (ShadowQuality >= ShadowQuality.Medium)
		{
			size = 4096;
		}
		if (size != _appliedMobileShadowSize)
		{
			_appliedMobileShadowSize = size;
			RenderingServer.Singleton.DirectionalShadowAtlasSetSize(size, is16Bits: true);
			viewport.SetPositionalShadowAtlasSize(size);
		}
	}

	public void ApplyEffects()
	{
		if (!EffectSettingsAvailable)
		{
			if (Game.Platform.IsMobile())
			{
				ApplyMeshDetailAndAnisotropicFiltering(GetViewport());
			}
			return;
		}
		Viewport viewport = GetViewport();
		int ssaoQuality = (int)ProjectSettings.GetSetting("rendering/environment/ssao/quality");
		if (AmbientOcclusion == EffectQuality.Low)
		{
			ssaoQuality = 1;
		}
		if (AmbientOcclusion == EffectQuality.High)
		{
			ssaoQuality = 3;
		}
		if (ssaoQuality != _appliedSsaoQuality)
		{
			_appliedSsaoQuality = ssaoQuality;
			RenderingServer.EnvironmentSetSsaoQuality((RenderingServer.EnvironmentSsaoQuality)ssaoQuality, (bool)ProjectSettings.GetSetting("rendering/environment/ssao/half_size"), (float)ProjectSettings.GetSetting("rendering/environment/ssao/adaptive_target"), (int)ProjectSettings.GetSetting("rendering/environment/ssao/blur_passes"), (float)ProjectSettings.GetSetting("rendering/environment/ssao/fadeout_from"), (float)ProjectSettings.GetSetting("rendering/environment/ssao/fadeout_to"));
		}
		Vector2I fogSize = new Vector2I((int)ProjectSettings.GetSetting("rendering/environment/volumetric_fog/volume_size"), (int)ProjectSettings.GetSetting("rendering/environment/volumetric_fog/volume_depth"));
		if (VolumetricFog == EffectQuality.Low)
		{
			fogSize = new Vector2I(32, 32);
		}
		if (VolumetricFog == EffectQuality.High)
		{
			fogSize = new Vector2I(96, 96);
		}
		if (fogSize.X != _appliedFogSize.X || fogSize.Y != _appliedFogSize.Y)
		{
			_appliedFogSize = fogSize;
			RenderingServer.EnvironmentSetVolumetricFogVolumeSize(fogSize.X, fogSize.Y);
		}
		int glowBicubic = ((Glow == GlowQuality.High && (int)ProjectSettings.GetSetting("rendering/environment/glow/upscale_mode") == 1) ? 1 : 0);
		if (glowBicubic != _appliedGlowBicubic)
		{
			_appliedGlowBicubic = glowBicubic;
			RenderingServer.EnvironmentGlowSetUseBicubicUpscale(glowBicubic == 1);
		}
		ApplyMeshDetailAndAnisotropicFiltering(viewport);
		GraphicsProfile.ApplyToEnvironments(viewport.GetTree()?.Root);
		GraphicsProfile.ApplyHelmetShadows();
	}

	private void ApplyMeshDetailAndAnisotropicFiltering(Viewport viewport)
	{
		float lodThreshold = 1f;
		if (MeshDetail == MeshDetail.Low)
		{
			lodThreshold = 3f;
		}
		if (MeshDetail == MeshDetail.High)
		{
			lodThreshold = 0.5f;
		}
		viewport.MeshLodThreshold = lodThreshold;
		viewport.AnisotropicFilteringLevel = (Viewport.AnisotropicFiltering)AnisotropicFiltering;
	}

	public void ApplyItemLightBudget()
	{
		if (Game.Platform.IsMobile())
		{
			GraphicsProfile.SetItemLightBudget(ItemLightBudget);
		}
	}

	public bool AllowsHelmetShadow(bool isLocalPlayer)
	{
		if (!EffectSettingsAvailable)
		{
			return true;
		}
		if (PlayerLightShadows == PlayerLightShadows.Off)
		{
			return false;
		}
		return (PlayerLightShadows == PlayerLightShadows.All) | isLocalPlayer;
	}

	public void UpdateDynamicResolutionTargetFrameMs()
	{
		if (DynamicResolutionManager.Instance.IsValid())
		{
			DynamicResolutionManager.Instance.TargetFrameMs = IsMobileRuntime
				? 25.0
				: (_isHighFrameRateActive ? 8.333333333333334 : ((double)(1000f / GetCurrentTargetFramerate())));
		}
	}

	public float GetCurrentTargetFramerate()
	{
		float value = MaxFps;
		if (VSync)
		{
			value = DisplayServer.ScreenGetRefreshRate(SettingsManager.RootWindow.CurrentScreen) / (float)GetVSyncInterval();
		}
		if (value <= 0f)
		{
			value = 60f;
		}
		return value;
	}

	public Vector2I GetRenderResolution()
	{
		Vector2I viewportSize = DisplayServer.WindowGetSize();
		return new Vector2I(Mathf.RoundToInt((float)viewportSize.X * ResolutionScaleFactor), Mathf.RoundToInt((float)viewportSize.Y * ResolutionScaleFactor));
	}

	private static Viewport GetViewport()
	{
		return SettingsManager.RootWindow.GetViewport();
	}

	private void ReadCommandLineArgs()
	{
		string[] all = SystemArguments.All;
		foreach (string arg in all)
		{
			if (arg == "-f")
			{
				_hasOverridenWindowMode = true;
				_overridenWindowMode = WindowMode.Fullscreen;
			}
			else if (arg == "-w")
			{
				_hasOverridenWindowMode = true;
				_overridenWindowMode = WindowMode.Window;
			}
		}
	}
}
