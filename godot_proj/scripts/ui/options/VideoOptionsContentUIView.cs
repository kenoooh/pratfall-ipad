using System;
using Godot;
using Godot.Collections;

public partial class VideoOptionsContentUIView : OptionsContentUIViewBase
{
	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public CarouselUIControl WindowModeCarousel;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl VSyncCarousel;

	[Export(PropertyHint.None, "")]
	public SliderUIControl MaxFpsSlider;

	[Export(PropertyHint.None, "")]
	public SliderUIControl ResolutionScaleSlider;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl DynamicResolutionCarousel;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl UIScaleCarousel;

	[Export(PropertyHint.None, "")]
	public SliderUIControl BrightnessSlider;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl AntialiasingCarousel;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl ShadowQualityCarousel;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl AmbientOcclusionCarousel;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl VolumetricFogCarousel;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl PlayerLightShadowsCarousel;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl MeshDetailCarousel;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl AnisotropicFilteringCarousel;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl FoliageDensityCarousel;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl AnimationLodCarousel;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl PerformanceOverlayCarousel;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl QualityPresetCarousel;

	[Export(PropertyHint.None, "")]
	public ButtonUIControl AutoDetectQualityButton;

	[Export(PropertyHint.None, "")]
	public Label ResolutionLabel;

	[Export(PropertyHint.None, "")]
	public Control WindowModePanel;

	[Export(PropertyHint.None, "")]
	public Control ResolutionPanel;

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public bool HideBackground;

	[Export(PropertyHint.None, "")]
	public double BackgroundFadeDuration = 0.2;

	[Export(PropertyHint.None, "")]
	public double BackgroundAlpha = 0.4;

	private readonly TaskQueue _tasks = new TaskQueue();

	private bool _isVsyncDirty;

	private bool _useHighFrameRateOption;

	private double _passedTime;

	private static readonly Antialiasing[] AntialiasingOptions = CreateAntialiasingOptions();

	public override void _Ready()
	{
		_useHighFrameRateOption = Game.IsRunningOnConsole && Game.Platform.HasHighFrameRateOption();
		base._Ready();
		VideoSettings defaults = GetOptionDefaults();
		WindowModeCarousel.SetCurrentValue((int)SettingsManager.Current.Video.WindowMode);
		WindowModeCarousel.SetDefaultValue((int)defaults.WindowMode);
		CarouselUIControl windowModeCarousel = WindowModeCarousel;
		windowModeCarousel.OnValueChanged = (Action<int>)Delegate.Combine(windowModeCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			SettingsManager.Current.Video.WindowMode = (WindowMode)index;
			SettingsManager.Current.Video.ApplyWindowMode();
			SettingsManager.SaveSettings();
		});
		VideoSettings video = SettingsManager.Current.Video;
		if (_useHighFrameRateOption)
		{
			VSyncCarousel.SetCurrentValue(video.HighFrameRate ? 1 : 0);
			VSyncCarousel.SetDefaultValue(defaults.HighFrameRate ? 1 : 0);
			CarouselUIControl vSyncCarousel = VSyncCarousel;
			vSyncCarousel.OnValueChanged = (Action<int>)Delegate.Combine(vSyncCarousel.OnValueChanged, (Action<int>)delegate(int index)
			{
				SettingsManager.Current.Video.HighFrameRate = index == 1;
				SettingsManager.Current.Video.ApplyHighFrameRate();
				SettingsManager.Current.Video.ApplyDynamicResolution();
				SettingsManager.SaveSettings();
			});
		}
		else
		{
			VSyncCarousel.SetCurrentValue(video.VSync ? video.GetVSyncInterval() : 0);
			VSyncCarousel.SetDefaultValue(defaults.VSync ? 1 : 0);
			CarouselUIControl vSyncCarousel2 = VSyncCarousel;
			vSyncCarousel2.OnValueChanged = (Action<int>)Delegate.Combine(vSyncCarousel2.OnValueChanged, (Action<int>)delegate(int index)
			{
				SettingsManager.Current.Video.VSync = index >= 1;
				SettingsManager.Current.Video.VSyncInterval = Math.Max(index, 1);
				MaxFpsSlider.SetEnabled(!SettingsManager.Current.Video.VSync);
				RequestVsyncChange();
			});
		}
		MaxFpsSlider.SetEnabled(!SettingsManager.Current.Video.VSync);
		if (Game.IsRunningOnMobile)
		{
			MaxFpsSlider.SetValues(30f, GetMobileMaxFpsLimit(), 30f, "F0");
		}
		else
		{
			MaxFpsSlider.SetValues(30f, 600f, 1f, "F0");
		}
		MaxFpsSlider.SetCurrentValue(SettingsManager.Current.Video.MaxFps);
		MaxFpsSlider.SetDefaultValue(defaults.MaxFps);
		SliderUIControl maxFpsSlider = MaxFpsSlider;
		maxFpsSlider.OnValueChanged = (Action<float>)Delegate.Combine(maxFpsSlider.OnValueChanged, (Action<float>)delegate(float value)
		{
			SettingsManager.Current.Video.MaxFps = Mathf.RoundToInt(value);
			RequestVsyncChange();
		});
		ResolutionScaleSlider.SetValues(30f, 200f, 1f, "F0", "%");
		ResolutionScaleSlider.SetCurrentValue(SettingsManager.Current.Video.ResolutionScaleFactor * 100f);
		ResolutionScaleSlider.SetDefaultValue(defaults.ResolutionScaleFactor * 100f);
		SliderUIControl resolutionScaleSlider = ResolutionScaleSlider;
		resolutionScaleSlider.OnValueChanged = (Action<float>)Delegate.Combine(resolutionScaleSlider.OnValueChanged, (Action<float>)delegate(float value)
		{
			SettingsManager.Current.Video.ResolutionScaleFactor = value * 0.01f;
			SettingsManager.Current.Video.ApplyResolutionScaleFactor();
			SettingsManager.SaveSettings();
			UpdateResolutionLabel();
		});
		DynamicResolutionCarousel.SetCurrentValue(SettingsManager.Current.Video.DynamicResolution ? 1 : 0);
		DynamicResolutionCarousel.SetDefaultValue(defaults.DynamicResolution ? 1 : 0);
		CarouselUIControl dynamicResolutionCarousel = DynamicResolutionCarousel;
		dynamicResolutionCarousel.OnValueChanged = (Action<int>)Delegate.Combine(dynamicResolutionCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			SettingsManager.Current.Video.DynamicResolution = index == 1;
			SettingsManager.Current.Video.ApplyDynamicResolution();
			SettingsManager.SaveSettings();
		});
		UIScaleCarousel.SetValues(new Array<string> { "50%", "60%", "70%", "80%", "90%", "100%", "110%", "120%", "130%" });
		UIScaleCarousel.SetCurrentValue(GetIndex(SettingsManager.Current.Video.UIScale, 0.1f, 0.5f, 1.3f));
		UIScaleCarousel.SetDefaultValue(GetIndex(defaults.UIScale, 0.1f, 0.5f, 1.3f));
		CarouselUIControl uIScaleCarousel = UIScaleCarousel;
		uIScaleCarousel.OnValueChanged = (Action<int>)Delegate.Combine(uIScaleCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			SettingsManager.Current.Video.UIScale = GetValueFromIndex(index, 0.1f, 0, 8, 0.5f);
			SettingsManager.Current.Video.ApplyUIScale();
			SettingsManager.SaveSettings();
		});
		BrightnessSlider.SetValues(50f, 150f, 1f, "F0", "%");
		BrightnessSlider.SetCurrentValue(SettingsManager.Current.Video.Brightness * 100f);
		BrightnessSlider.SetDefaultValue(defaults.Brightness * 100f);
		SliderUIControl brightnessSlider = BrightnessSlider;
		brightnessSlider.OnValueChanged = (Action<float>)Delegate.Combine(brightnessSlider.OnValueChanged, (Action<float>)delegate(float value)
		{
			SettingsManager.Current.Video.Brightness = value * 0.01f;
			SettingsManager.Current.Video.ApplyBrightness();
			SettingsManager.SaveSettings();
		});
		AntialiasingCarousel.SetCurrentValue(GetAntialiasingIndex(SettingsManager.Current.Video.Antialiasing));
		AntialiasingCarousel.SetDefaultValue(GetAntialiasingIndex(defaults.Antialiasing));
		CarouselUIControl antialiasingCarousel = AntialiasingCarousel;
		antialiasingCarousel.OnValueChanged = (Action<int>)Delegate.Combine(antialiasingCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			SettingsManager.Current.Video.Antialiasing = AntialiasingOptions[index];
			SettingsManager.Current.Video.ApplyAntialiasing();
			SettingsManager.SaveSettings();
		});
		ShadowQualityCarousel.SetCurrentValue((int)SettingsManager.Current.Video.ShadowQuality);
		ShadowQualityCarousel.SetDefaultValue((int)defaults.ShadowQuality);
		CarouselUIControl shadowQualityCarousel = ShadowQualityCarousel;
		shadowQualityCarousel.OnValueChanged = (Action<int>)Delegate.Combine(shadowQualityCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			SettingsManager.Current.Video.ShadowQuality = (ShadowQuality)index;
			SettingsManager.Current.Video.ApplyShadowQuality();
			SettingsManager.SaveSettings();
		});
		SetupEffectCarousel(AmbientOcclusionCarousel, (int)video.AmbientOcclusion, (int)defaults.AmbientOcclusion, delegate(int index)
		{
			SettingsManager.Current.Video.AmbientOcclusion = (EffectQuality)index;
		});
		SetupEffectCarousel(VolumetricFogCarousel, (int)video.VolumetricFog, (int)defaults.VolumetricFog, delegate(int index)
		{
			SettingsManager.Current.Video.VolumetricFog = (EffectQuality)index;
		});
		SetupEffectCarousel(PlayerLightShadowsCarousel, (int)video.PlayerLightShadows, (int)defaults.PlayerLightShadows, delegate(int index)
		{
			SettingsManager.Current.Video.PlayerLightShadows = (PlayerLightShadows)index;
		});
		SetupEffectCarousel(MeshDetailCarousel, (int)video.MeshDetail, (int)defaults.MeshDetail, delegate(int index)
		{
			SettingsManager.Current.Video.MeshDetail = (MeshDetail)index;
		});
		SetupEffectCarousel(AnisotropicFilteringCarousel, (int)video.AnisotropicFiltering, (int)defaults.AnisotropicFiltering, delegate(int index)
		{
			SettingsManager.Current.Video.AnisotropicFiltering = (AnisotropicFiltering)index;
		});
		if (Game.IsRunningOnMobile)
		{
			MeshDetailCarousel.Visible = true;
			AnisotropicFilteringCarousel.Visible = true;
		}
		if (GodotHelper.GetRenderer() != GodotRenderer.ForwardPlus)
		{
			AmbientOcclusionCarousel.Visible = false;
			VolumetricFogCarousel.Visible = false;
			PlayerLightShadowsCarousel.Visible = false;
		}
		AntialiasingCarousel.Visible = VideoSettings.IsAntialiasingOptionAvailable;
		FoliageDensityCarousel.SetCurrentValue((int)SettingsManager.Current.Video.FoliageDensity);
		FoliageDensityCarousel.SetDefaultValue((int)defaults.FoliageDensity);
		CarouselUIControl foliageDensityCarousel = FoliageDensityCarousel;
		foliageDensityCarousel.OnValueChanged = (Action<int>)Delegate.Combine(foliageDensityCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			SettingsManager.Current.Video.FoliageDensity = (FoliageDensity)index;
			SettingsManager.SaveSettings();
		});
		AnimationLodCarousel.SetCurrentValue(SettingsManager.Current.Video.AnimationLod ? 1 : 0);
		AnimationLodCarousel.SetDefaultValue(defaults.AnimationLod ? 1 : 0);
		CarouselUIControl animationLodCarousel = AnimationLodCarousel;
		animationLodCarousel.OnValueChanged = (Action<int>)Delegate.Combine(animationLodCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			SettingsManager.Current.Video.AnimationLod = index == 1;
			SettingsManager.SaveSettings();
		});
		AnimationLodCarousel.Visible = !Game.IsRunningOnConsole && !Game.IsRunningOnMobile && SettingsManager.ShowTestSettings;
		if (!AnimationLodCarousel.Visible)
		{
			WindowModeCarousel.FocusNeighborTop = FoliageDensityCarousel.GetPath();
			FoliageDensityCarousel.FocusNeighborBottom = WindowModeCarousel.GetPath();
		}
		QualityPresetCarousel.Visible = QualityPresets.IsAvailable;
		AutoDetectQualityButton.Visible = QualityPresets.IsAvailable;
		QualityPresetCarousel.SetCurrentValue((int)QualityPresets.GetMatching(SettingsManager.Current.Video), sendNotification: false);
		if (QualityPresets.IsAvailable)
		{
			QualityPresetCarousel.SetDefaultValue((int)QualityPresets.GetRecommended(out var _));
		}
		CarouselUIControl qualityPresetCarousel = QualityPresetCarousel;
		qualityPresetCarousel.OnValueChanged = (Action<int>)Delegate.Combine(qualityPresetCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			if (QualityPresets.IsAvailable && index != 3)
			{
				ApplyQualityPreset((QualityPreset)index);
			}
		});
		AutoDetectQualityButton.Title.Visible = false;
		AutoDetectQualityButton.Button.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		ButtonUIControl autoDetectQualityButton = AutoDetectQualityButton;
		autoDetectQualityButton.OnButtonPressed = (Action)Delegate.Combine(autoDetectQualityButton.OnButtonPressed, (Action)delegate
		{
			ApplyQualityPreset(QualityPresets.GetRecommended(out var _));
		});
		ShadowQualityCarousel.Visible = !Game.IsRunningOnConsole;
		if (Game.IsRunningOnConsole)
		{
			WindowModePanel.Visible = false;
			ResolutionPanel.Visible = false;
			FoliageDensityCarousel.Visible = false;
			BrightnessSlider.FocusNeighborTop = UIScaleCarousel.GetPath();
			UIScaleCarousel.FocusNeighborBottom = BrightnessSlider.GetPath();
			if (_useHighFrameRateOption)
			{
				WindowModePanel.Visible = true;
				WindowModeCarousel.Visible = false;
				MaxFpsSlider.Visible = false;
				VSyncCarousel.FocusNeighborTop = UIScaleCarousel.GetPath();
				VSyncCarousel.FocusNeighborBottom = BrightnessSlider.GetPath();
				BrightnessSlider.FocusNeighborTop = VSyncCarousel.GetPath();
				UIScaleCarousel.FocusNeighborBottom = VSyncCarousel.GetPath();
			}
		}
		PerformanceOverlayCarousel.Visible = SettingsManager.ShowTestSettings;
		PerformanceOverlayCarousel.SetCurrentValue(Mathf.Clamp(video.PerformanceOverlayLevel, 0, 2));
		PerformanceOverlayCarousel.SetDefaultValue(defaults.PerformanceOverlayLevel);
		CarouselUIControl performanceOverlayCarousel = PerformanceOverlayCarousel;
		performanceOverlayCarousel.OnValueChanged = (Action<int>)Delegate.Combine(performanceOverlayCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			SettingsManager.Current.Video.PerformanceOverlayLevel = index;
			SettingsManager.Current.Video.ApplyPerformanceOverlay();
			SettingsManager.SaveSettings();
		});
		HideEmptyGroups();
		if (PerformanceOverlayCarousel.Visible)
		{
			LinkLastOptionFocus(PerformanceOverlayCarousel);
		}
	}

	public override void _EnterTree()
	{
		base._EnterTree();
		if (Game.IsRunningOnConsole || Game.IsRunningOnMobile)
		{
			DefaultFocusControl = BrightnessSlider;
		}
	}

	public override void OnViewDidAppear()
	{
		base.OnViewDidAppear();
		if (HideBackground && base.OptionsViewController.IsValid())
		{
			_tasks.Add(CommonTasks.FadeOut(base.OptionsViewController.Background, BackgroundFadeDuration, BackgroundAlpha));
		}
		UpdateResolutionLabel();
		UpdateHighFrameRateOption();
	}

	public override void OnViewDidDisappear()
	{
		base.OnViewDidDisappear();
		if (HideBackground && base.OptionsViewController.IsValid())
		{
			_tasks.Add(CommonTasks.FadeIn(base.OptionsViewController.Background, BackgroundFadeDuration, BackgroundAlpha));
		}
		ApplyPendingVsyncChange();
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		_tasks.Clear();
		ApplyPendingVsyncChange();
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		if (_isVsyncDirty)
		{
			UpdateVsyncRequest(delta);
		}
	}

	public override void OnUIUpdate(double delta)
	{
		base.OnUIUpdate(delta);
		WindowModeCarousel.OnUIUpdate(delta);
		VSyncCarousel.OnUIUpdate(delta);
		MaxFpsSlider.OnUIUpdate(delta);
		ResolutionScaleSlider.OnUIUpdate(delta);
		DynamicResolutionCarousel.OnUIUpdate(delta);
		UIScaleCarousel.OnUIUpdate(delta);
		BrightnessSlider.OnUIUpdate(delta);
		AntialiasingCarousel.OnUIUpdate(delta);
		ShadowQualityCarousel.OnUIUpdate(delta);
		AmbientOcclusionCarousel.OnUIUpdate(delta);
		VolumetricFogCarousel.OnUIUpdate(delta);
		PlayerLightShadowsCarousel.OnUIUpdate(delta);
		MeshDetailCarousel.OnUIUpdate(delta);
		AnisotropicFilteringCarousel.OnUIUpdate(delta);
		FoliageDensityCarousel.OnUIUpdate(delta);
		AnimationLodCarousel.OnUIUpdate(delta);
		PerformanceOverlayCarousel.OnUIUpdate(delta);
		QualityPresetCarousel.OnUIUpdate(delta);
		AutoDetectQualityButton.OnUIUpdate(delta);
		if (QualityPresets.IsAvailable)
		{
			int matching = (int)QualityPresets.GetMatching(SettingsManager.Current.Video);
			if (QualityPresetCarousel.CurrentIndex != matching)
			{
				QualityPresetCarousel.SetCurrentValue(matching, sendNotification: false);
			}
		}
	}

	private void ApplyQualityPreset(QualityPreset preset)
	{
		VideoSettings video = SettingsManager.Current.Video;
		QualityPresets.Apply(video, preset);
		video.ApplyResolutionScaleFactor();
		video.ApplyDynamicResolution();
		video.ApplyAntialiasing();
		video.ApplyShadowQuality();
		video.ApplyEffects();
		if (Game.IsRunningOnMobile)
		{
			video.ApplyVSync();
			video.ApplyItemLightBudget();
			MaxFpsSlider.SetCurrentValue(video.MaxFps, sendNotification: false);
		}
		SettingsManager.SaveSettings();
		ResolutionScaleSlider.SetCurrentValue(video.ResolutionScaleFactor * 100f, sendNotification: false);
		DynamicResolutionCarousel.SetCurrentValue(video.DynamicResolution ? 1 : 0, sendNotification: false);
		AntialiasingCarousel.SetCurrentValue(GetAntialiasingIndex(video.Antialiasing), sendNotification: false);
		ShadowQualityCarousel.SetCurrentValue((int)video.ShadowQuality, sendNotification: false);
		AmbientOcclusionCarousel.SetCurrentValue((int)video.AmbientOcclusion, sendNotification: false);
		VolumetricFogCarousel.SetCurrentValue((int)video.VolumetricFog, sendNotification: false);
		PlayerLightShadowsCarousel.SetCurrentValue((int)video.PlayerLightShadows, sendNotification: false);
		MeshDetailCarousel.SetCurrentValue((int)video.MeshDetail, sendNotification: false);
		AnisotropicFilteringCarousel.SetCurrentValue((int)video.AnisotropicFiltering, sendNotification: false);
		FoliageDensityCarousel.SetCurrentValue((int)video.FoliageDensity, sendNotification: false);
		AnimationLodCarousel.SetCurrentValue(video.AnimationLod ? 1 : 0, sendNotification: false);
		QualityPresetCarousel.SetCurrentValue((int)QualityPresets.GetMatching(video), sendNotification: false);
		UpdateResolutionLabel();
	}

	protected override void UpdateText()
	{
		WindowModeCarousel.Title.Text = Localization.WindowModeText;
		WindowModeCarousel.SetValues(new Array<string>
		{
			Localization.FullscreenText,
			Localization.BorderlessText,
			Localization.WindowText
		});
		if (_useHighFrameRateOption)
		{
			VSyncCarousel.Title.Text = Localization.HighFrameRateText;
			VSyncCarousel.SetValues(new Array<string>
			{
				Localization.OffText,
				Localization.OnText
			});
		}
		else
		{
			VSyncCarousel.Title.Text = Localization.VSyncText;
			VSyncCarousel.SetValues(VideoSettings.IsVSyncIntervalSupported ? new Array<string>
			{
				Localization.OffText,
				Localization.OnText,
				"1/2",
				"1/3"
			} : new Array<string>
			{
				Localization.OffText,
				Localization.OnText
			});
		}
		MaxFpsSlider.Title.Text = Localization.MaxFpsText;
		ResolutionScaleSlider.Title.Text = Localization.ResolutionScaleText;
		DynamicResolutionCarousel.Title.Text = Localization.DynamicResolutionText;
		DynamicResolutionCarousel.SetValues(new Array<string>
		{
			Localization.OffText,
			Localization.OnText
		});
		UIScaleCarousel.Title.Text = Localization.UiScaleText;
		BrightnessSlider.Title.Text = Localization.BrightnessText;
		AntialiasingCarousel.Title.Text = Localization.AntialiasingText;
		AntialiasingCarousel.SetValues(new Array<string>
		{
			Localization.NoneText,
			"FXAA",
			"MSAA 2X",
			"MSAA 4X",
			"MSAA 8X",
			"SNAA"
		});
		ShadowQualityCarousel.Title.Text = Localization.ShadowQualityText;
		if (Game.IsRunningOnMobile)
		{
			ShadowQualityCarousel.SetValues(new Array<string>
			{
				Localization.FoliageDensityVeryLow,
				Localization.FoliageDensityLow,
				Localization.FoliageDensityMedium
			});
		}
		else
		{
			ShadowQualityCarousel.SetValues(new Array<string>
			{
				Localization.FoliageDensityVeryLow,
				Localization.FoliageDensityLow,
				Localization.FoliageDensityMedium,
				Localization.FoliageDensityHigh,
				Localization.FoliageDensityVeryHigh
			});
		}
		AmbientOcclusionCarousel.Title.Text = Localization.AmbientOcclusionText;
		AmbientOcclusionCarousel.SetValues(new Array<string>
		{
			Localization.OffText,
			Localization.FoliageDensityLow,
			Localization.FoliageDensityMedium,
			Localization.FoliageDensityHigh
		});
		VolumetricFogCarousel.Title.Text = Localization.VolumetricFogText;
		VolumetricFogCarousel.SetValues(new Array<string>
		{
			Localization.OffText,
			Localization.FoliageDensityLow,
			Localization.FoliageDensityMedium,
			Localization.FoliageDensityHigh
		});
		PlayerLightShadowsCarousel.Title.Text = Localization.PlayerLightShadowsText;
		PlayerLightShadowsCarousel.SetValues(new Array<string>
		{
			Localization.OffText,
			Localization.OwnOnlyText,
			Localization.AllText
		});
		MeshDetailCarousel.Title.Text = Localization.MeshDetailText;
		MeshDetailCarousel.SetValues(new Array<string>
		{
			Localization.FoliageDensityLow,
			Localization.FoliageDensityMedium,
			Localization.FoliageDensityHigh
		});
		AnisotropicFilteringCarousel.Title.Text = Localization.AnisotropicFilteringText;
		AnisotropicFilteringCarousel.SetValues(new Array<string>
		{
			Localization.OffText,
			"2x",
			"4x",
			"8x",
			"16x"
		});
		FoliageDensityCarousel.Title.Text = Localization.FoliageDensityText;
		FoliageDensityCarousel.SetValues(new Array<string>
		{
			Localization.FoliageDensityLow,
			Localization.FoliageDensityMedium,
			Localization.FoliageDensityHigh
		});
		QualityPresetCarousel.Title.Text = Localization.QualityPresetText;
		QualityPresetCarousel.SetValues(new Array<string>
		{
			Localization.FoliageDensityLow,
			Localization.FoliageDensityMedium,
			Localization.FoliageDensityHigh,
			Localization.CustomPresetCustom
		});
		AutoDetectQualityButton.Button.Text = Localization.AutoDetectQualityText;
		AnimationLodCarousel.Title.Text = "Distant player animations";
		AnimationLodCarousel.SetValues(new Array<string> { "Full", "Reduced" });
		PerformanceOverlayCarousel.Title.Text = Localization.PerformanceOverlayText;
		PerformanceOverlayCarousel.SetValues(new Array<string>
		{
			Localization.OffText,
			"FPS",
			Localization.PerformanceOverlayDetailedText
		});
	}

	private void UpdateHighFrameRateOption()
	{
		if (_useHighFrameRateOption)
		{
			bool isSupported = Game.Platform.IsHighFrameRateSupported();
			VSyncCarousel.SetEnabled(isSupported);
			VSyncCarousel.SetCurrentValue((isSupported && SettingsManager.Current.Video.HighFrameRate) ? 1 : 0, sendNotification: false);
		}
	}

	private void UpdateResolutionLabel()
	{
		if (ResolutionLabel.IsValid())
		{
			Vector2I resolution = SettingsManager.Current.Video.GetRenderResolution();
			ResolutionLabel.Text = $"{resolution.X} x {resolution.Y}";
		}
	}

	private void RequestVsyncChange()
	{
		if (!Game.IsRunningOnConsole)
		{
			_isVsyncDirty = true;
			_passedTime = 0.0;
		}
	}

	private void UpdateVsyncRequest(double delta)
	{
		_passedTime += delta;
		if (_passedTime > 1.0)
		{
			ApplyPendingVsyncChange();
		}
	}

	private void ApplyPendingVsyncChange()
	{
		if (_isVsyncDirty)
		{
			_isVsyncDirty = false;
			_passedTime = 0.0;
			SettingsManager.Current.Video.ApplyVSync();
			SettingsManager.SaveSettings();
		}
	}

	public override void OnResetCategory()
	{
		base.OnResetCategory();
		if (QualityPresets.IsAvailable)
		{
			QualityPreset preset = QualityPresets.GetRecommended(out var _);
			QualityPresetCarousel.SetCurrentValue((int)preset, sendNotification: false);
			ApplyQualityPreset(preset);
		}
	}

	private static VideoSettings GetOptionDefaults()
	{
		if (!QualityPresets.IsAvailable)
		{
			return VideoSettings.Defaults;
		}
		VideoSettings videoSettings = new VideoSettings();
		QualityPresets.Apply(videoSettings, QualityPresets.GetRecommended(out var _));
		return videoSettings;
	}

	private static Antialiasing[] CreateAntialiasingOptions()
	{
		return new Antialiasing[6]
		{
			Antialiasing.None,
			Antialiasing.Fxaa,
			Antialiasing.Msaa2X,
			Antialiasing.Msaa4X,
			Antialiasing.Msaa8X,
			Antialiasing.Snaa
		};
	}

	private static int GetAntialiasingIndex(Antialiasing antialiasing)
	{
		int index = System.Array.IndexOf(AntialiasingOptions, antialiasing);
		if (index < 0)
		{
			return System.Array.IndexOf(AntialiasingOptions, Antialiasing.Fxaa);
		}
		return index;
	}

	private void HideEmptyGroups()
	{
		foreach (Node child in GetChildren())
		{
			if (!(child is PanelContainer { Visible: not false } panel))
			{
				continue;
			}
			bool hasVisibleOption = false;
			foreach (Node child2 in panel.GetChildren())
			{
				foreach (Node option in child2.GetChildren())
				{
					if ((option is CarouselUIControl || option is SliderUIControl || option is ButtonUIControl) && ((Control)option).Visible)
					{
						hasVisibleOption = true;
					}
				}
			}
			panel.Visible = hasVisibleOption;
		}
	}

	private void LinkLastOptionFocus(Control row)
	{
		Control first = null;
		Control previous = null;
		foreach (Node child in GetChildren())
		{
			if (!(child is PanelContainer { Visible: not false } panel))
			{
				continue;
			}
			foreach (Node child2 in panel.GetChildren())
			{
				foreach (Node option in child2.GetChildren())
				{
					if (option == row || (!(option is CarouselUIControl) && !(option is SliderUIControl) && !(option is ButtonUIControl)))
					{
						continue;
					}
					Control control = (Control)option;
					if (control.Visible)
					{
						if (first == null)
						{
							first = control;
						}
						previous = control;
					}
				}
			}
		}
		if (first != null)
		{
			previous.FocusNeighborBottom = row.GetPath();
			row.FocusNeighborTop = previous.GetPath();
			row.FocusNeighborBottom = first.GetPath();
			first.FocusNeighborTop = row.GetPath();
		}
	}

	private static void SetupEffectCarousel(CarouselUIControl carousel, int current, int defaultValue, Action<int> setValue)
	{
		carousel.Visible = VideoSettings.EffectSettingsAvailable;
		carousel.SetCurrentValue(current);
		carousel.SetDefaultValue(defaultValue);
		carousel.OnValueChanged = (Action<int>)Delegate.Combine(carousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			setValue(index);
			SettingsManager.Current.Video.ApplyEffects();
			SettingsManager.SaveSettings();
		});
	}

	private static float GetMobileMaxFpsLimit()
	{
		float refreshRate = DisplayServer.ScreenGetRefreshRate();
		return Mathf.Max(60f, Mathf.Floor((refreshRate + 1f) / 30f) * 30f);
	}

	private static int GetIndex(float value, float steps = 0.1f, float min = 0.1f, float max = 2f)
	{
		value = Math.Clamp(value, min, max);
		return (int)Math.Round((value - min) / steps);
	}

	private static float GetValueFromIndex(int index, float steps = 0.1f, int min = 0, int max = 19, float valueMin = 0.1f)
	{
		index = Math.Clamp(index, min, max);
		return (float)index * steps + valueMin;
	}
}
