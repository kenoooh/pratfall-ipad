using System;
using Godot;
using Godot.Collections;

[GlobalClass]
public partial class CustomGameModeUIController : UIViewControllerBase
{
	public static CustomGameModeUIController Instance;

	[Export(PropertyHint.None, "")]
	public Control CustomizationControl;

	[Export(PropertyHint.None, "")]
	public TabBar CustomizationTabBar;

	[Export(PropertyHint.None, "")]
	public Button StartButton;

	[Export(PropertyHint.None, "")]
	public Button EditButton;

	[Export(PropertyHint.None, "")]
	public Button CloseButton;

	[Export(PropertyHint.None, "")]
	public Control EditOverlay;

	[Export(PropertyHint.None, "")]
	public Control[] CustomizationTabBarItems;

	[Export(PropertyHint.None, "")]
	public UIControlBase[] AllControls;

	[Export(PropertyHint.None, "")]
	public Control[] ControlsOnlyInEditMode;

	[Export(PropertyHint.None, "")]
	public Button[] ButtonsToMakeReadonly;

	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl SegmentsPresets;

	[ExportGroup("General", "")]
	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl SegmentsBiomeGeneration;

	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl SegmentsBiomeLength;

	[Export(PropertyHint.None, "")]
	public ValueInputUIControl ValueInputSeed;

	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl SegmentsHydrantCheckpoints;

	[Export(PropertyHint.None, "")]
	public ToggleUIControl ToggleDisableDirectRevive;

	[Export(PropertyHint.None, "")]
	public ToggleUIControl ToggleDisableHydrantRevive;

	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl SegmentsExplosionRadius;

	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl SegmentsExplosionDamage;

	[Export(PropertyHint.None, "")]
	public ToggleUIControl ToggleLowGravity;

	[Export(PropertyHint.None, "")]
	public Label DescriptionLabel;

	[ExportGroup("Cave", "")]
	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl[] MaterialControls;

	[Export(PropertyHint.None, "")]
	public MaterialConfig[] ValidMaterials;

	[Export(PropertyHint.None, "")]
	public GridToggleUIControl[] GridToggleControlsHazardsPlants;

	[ExportGroup("Player", "")]
	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl SegmentsFallDamage;

	[Export(PropertyHint.None, "")]
	public ToggleUIControl ToggleFallRagdoll;

	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl SegmentsHealthDrain;

	[Export(PropertyHint.None, "")]
	public ToggleUIControl ToggleDisableRagdollOnHit;

	[Export(PropertyHint.None, "")]
	public ToggleUIControl ToggleDisableJump;

	[Export(PropertyHint.None, "")]
	public ToggleUIControl ToggleDisableGlowsticks;

	[Export(PropertyHint.None, "")]
	public ToggleUIControl ToggleDisablePickaxe;

	[Export(PropertyHint.None, "")]
	public ToggleUIControl ToggleDisableHighSpeedPickaxe;

	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl SegmentsPickaxeStrength;

	[ExportGroup("Items", "")]
	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl SegmentsPackageAmount;

	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl SegmentsSnackBoxAmount;

	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl SegmentsReviveAmount;

	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl SegmentsBeanBoxAmount;

	[Export(PropertyHint.None, "")]
	public ToggleUIControl ToggleInfiniteAmmo;

	[Export(PropertyHint.None, "")]
	public GridToggleUIControl[] GridToggleControlsFood;

	[Export(PropertyHint.None, "")]
	public GridToggleUIControl[] GridToggleControlsItems;

	[ExportGroup("Enemies", "")]
	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl SegmentsEnemiesWorm;

	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl SegmentsEnemiesBonkBat;

	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl SegmentsEnemiesBoomBat;

	[Export(PropertyHint.None, "")]
	public CarouselSegmentUIControl SegmentsEnemiesBiteBat;

	[ExportGroup("Input", "")]
	[Export(PropertyHint.None, "")]
	public Control[] ShowGamepadControls;

	[Export(PropertyHint.None, "")]
	public Control[] ShowKeyboardControls;

	[Export(PropertyHint.None, "")]
	public Control[] TabDefaultFocusControls;

	private InputSource _lastInputSource;

	private Action _onResetToCurrentSetting;

	private bool _isApplyingPreset;

	private UIControlBase _currentControl;

	private bool _isEditMode;

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
		LocalizationManager.OnLocalChanged += OnOnLocalChanged;
		GameEventBus.OnGameEventReceived += GameEventBusOnOnGameEventReceived;
		CustomGameManager instance = CustomGameManager.Instance;
		instance.OnSingleSettingChanged = (Action)Delegate.Combine(instance.OnSingleSettingChanged, new Action(OnSingleSettingChanged));
		CustomGameManager instance2 = CustomGameManager.Instance;
		instance2.OnSettingsChanged = (Action)Delegate.Combine(instance2.OnSettingsChanged, new Action(OnCustomSettingsChanged));
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		LocalizationManager.OnLocalChanged -= OnOnLocalChanged;
		GameEventBus.OnGameEventReceived -= GameEventBusOnOnGameEventReceived;
		CustomGameManager instance = CustomGameManager.Instance;
		instance.OnSingleSettingChanged = (Action)Delegate.Remove(instance.OnSingleSettingChanged, new Action(OnSingleSettingChanged));
		CustomGameManager instance2 = CustomGameManager.Instance;
		instance2.OnSettingsChanged = (Action)Delegate.Remove(instance2.OnSettingsChanged, new Action(OnCustomSettingsChanged));
	}

	public override void Show()
	{
		StartButton.Disabled = !LevelManager.Instance.IsValid() || !LevelManager.Instance.NetworkComponent.HasAuthority();
		bool isGamepad = InputManager.IsInputSourceGamepad(InputManager.LastInputSource);
		EditButton.Visible = isGamepad && LevelManager.Instance.IsValid() && LevelManager.Instance.NetworkComponent.HasAuthority();
		_isEditMode = false;
		OnCustomSettingsChanged();
		UpdateReadonly();
		InputManager.Instance.RequestShowCursor(this);
		PlayerHudController.Instance.SetVisible(isVisible: false);
		if (InputManager.IsInputSourceGamepad(InputManager.LastInputSource))
		{
			UpdateEditMode();
		}
		base.Show();
	}

	public override void Hide()
	{
		InputManager.Instance.ReleaseShowCursor(this);
		PlayerHudController.Instance.SetVisible(isVisible: true);
		if (!IsReadonly())
		{
			SavegameManager.CurrentSavegame.CustomGameSettings = CustomGameManager.Instance.ToDictionary();
			SavegameManager.Save();
		}
		base.Hide();
	}

	private void OnSingleSettingChanged()
	{
		if (this.IsValid() && IsVisible() && SegmentsPresets.IsValid() && !_isApplyingPreset)
		{
			SegmentsPresets.SetCurrentValue(SegmentsPresets.Values.Count - 1);
			CustomGameManager.Instance.SetSetting(CustomGameSettings.SelectedPreset, SegmentsPresets.Values.Count - 1, notify: false);
		}
	}

	private void OnCustomSettingsChanged()
	{
		_onResetToCurrentSetting?.Invoke();
	}

	private void OnOnLocalChanged(string locale)
	{
		UpdateText();
	}

	public override void _Ready()
	{
		base._Ready();
		SetupPresets();
		SetupSegments(SegmentsBiomeGeneration, new Array<string>
		{
			Localization.CustomModeCaveGenerationAllBiomes,
			Localization.CustomModeCaveGenerationDirtBiome,
			Localization.CustomModeCaveGenerationIceBiome,
			Localization.CustomModeCaveGenerationLavaBiome
		}, new Array<int> { 0, 1, 2, 3 }, 0, CustomGameSettings.SingleBiome);
		SetupSegments(SegmentsBiomeLength, new Array<string>
		{
			Localization.CustomModeBiomeLengthVeryShort,
			Localization.CustomModeBiomeLengthShort,
			Localization.CustomModeBiomeLengthDefault,
			Localization.CustomModeBiomeLengthLong,
			Localization.CustomModeBiomeLengthVeryLong,
			Localization.CustomModeBiomeLengthInfinite
		}, new Array<int> { 0, 1, 2, 3, 4, 5 }, 2, CustomGameSettings.BiomeLength);
		CarouselSegmentUIControl segmentsBiomeGeneration = SegmentsBiomeGeneration;
		segmentsBiomeGeneration.OnValueChanged = (Action<int>)Delegate.Combine(segmentsBiomeGeneration.OnValueChanged, (Action<int>)delegate(int i)
		{
			if (i == 0 && SegmentsBiomeLength.CurrentIndex == 5)
			{
				SegmentsBiomeLength.SetCurrentValue(2);
			}
		});
		CarouselSegmentUIControl segmentsBiomeLength = SegmentsBiomeLength;
		segmentsBiomeLength.OnValueChanged = (Action<int>)Delegate.Combine(segmentsBiomeLength.OnValueChanged, (Action<int>)delegate(int i)
		{
			if (i == 5 && SegmentsBiomeGeneration.CurrentIndex == 0)
			{
				SegmentsBiomeGeneration.SetCurrentValue(1);
			}
		});
		ValueInputSeed.LineEdit.Secret = LevelManager.Instance.IsValid() && !LevelManager.Instance.NetworkComponent.HasAuthority();
		ValueInputUIControl valueInputSeed = ValueInputSeed;
		valueInputSeed.OnTextChanged = (Action<string>)Delegate.Combine(valueInputSeed.OnTextChanged, (Action<string>)delegate(string text)
		{
			if (!IsReadonly())
			{
				if (text.IsNullOrEmpty())
				{
					CustomGameManager.Instance.ClearSetting(CustomGameSettings.UseFixedSeed);
					CustomGameManager.Instance.ClearSetting(CustomGameSettings.FixedSeed);
					CustomGameManager.Instance.FixedSeedString = "";
				}
				else
				{
					int value = (int)text.Hash();
					CustomGameManager.Instance.FixedSeedString = text;
					CustomGameManager.Instance.SetSetting(CustomGameSettings.UseFixedSeed, 1);
					CustomGameManager.Instance.SetSetting(CustomGameSettings.FixedSeed, value);
				}
			}
		});
		_onResetToCurrentSetting = (Action)Delegate.Combine(_onResetToCurrentSetting, (Action)delegate
		{
			if (CustomGameManager.Instance.IsValid() && CustomGameManager.Instance.FixedSeedString != null)
			{
				ValueInputSeed.LineEdit.Text = CustomGameManager.Instance.FixedSeedString;
			}
			else
			{
				ValueInputSeed.LineEdit.Text = "";
			}
		});
		SetupSegments(SegmentsHydrantCheckpoints, new Array<string>
		{
			Localization.CustomModeHydrantRetriesOff,
			"1",
			"2",
			"3",
			"4",
			"5",
			Localization.CustomModeHydrantRetriesInfinite
		}, new Array<int> { 0, 1, 2, 3, 4, 5, 6 }, 0, CustomGameSettings.CheckpointAtHydrant);
		SetupToggle(ToggleDisableDirectRevive, defaultValue: false, CustomGameSettings.DisableDirectRevive);
		SetupToggle(ToggleDisableHydrantRevive, defaultValue: false, CustomGameSettings.DisableHydrantRevive);
		SetupSegments(SegmentsExplosionRadius, new Array<string> { "0.5", "1", "1.5", "2" }, new Array<int> { 50, 100, 150, 200 }, 1, CustomGameSettings.ExplosionRadius);
		SetupSegments(SegmentsExplosionDamage, new Array<string> { "0", "25%", "50%", "75%", "100%", "200%" }, new Array<int> { 0, 25, 50, 75, 100, 200 }, 4, CustomGameSettings.ExplosionDamage);
		SetupToggle(ToggleLowGravity, defaultValue: false, CustomGameSettings.LowGravity);
		SetupMaterials();
		SetupDefaultSegments(SegmentsFallDamage, CustomGameSettings.FallDamage);
		SetupToggle(ToggleFallRagdoll, defaultValue: true, CustomGameSettings.FallRagdoll);
		SetupSegments(SegmentsHealthDrain, new Array<string>
		{
			Localization.CustomModeOff,
			Localization.CustomModeLow,
			Localization.CustomModeHigh
		}, new Array<int> { 0, 1, 2 }, 0, CustomGameSettings.HealthDrain);
		SetupToggle(ToggleDisableRagdollOnHit, defaultValue: false, CustomGameSettings.DisableRagdollWhenHitByItems);
		SetupToggle(ToggleDisableJump, defaultValue: false, CustomGameSettings.DisableJump);
		SetupToggle(ToggleDisableGlowsticks, defaultValue: false, CustomGameSettings.DisableGlowsticks);
		SetupToggle(ToggleDisablePickaxe, defaultValue: false, CustomGameSettings.DisablePickaxe);
		SetupToggle(ToggleDisableHighSpeedPickaxe, defaultValue: false, CustomGameSettings.HighSpeedPickaxe);
		SetupSegments(SegmentsPickaxeStrength, new Array<string> { "100%", "150%", "200%", "250%", "300%" }, new Array<int> { 100, 150, 200, 250, 300 }, 0, CustomGameSettings.DiggingStrength);
		SetupDefaultSegments(SegmentsPackageAmount, CustomGameSettings.PackageSpawnRate);
		SetupDefaultSegments(SegmentsSnackBoxAmount, CustomGameSettings.SnackBoxSpawnRate);
		SetupDefaultSegments(SegmentsBeanBoxAmount, CustomGameSettings.BeanBoxSpawnRate);
		SetupDefaultSegments(SegmentsReviveAmount, CustomGameSettings.ReviveSpawnRate);
		SetupToggle(ToggleInfiniteAmmo, defaultValue: false, CustomGameSettings.InfiniteAmmo);
		SetupDefaultSegments(SegmentsEnemiesWorm, CustomGameSettings.WormSpawnFrequency);
		SetupDefaultSegments(SegmentsEnemiesBonkBat, CustomGameSettings.BatKickSpawnFrequency);
		SetupDefaultSegments(SegmentsEnemiesBoomBat, CustomGameSettings.BatBombSpawnFrequency);
		SetupDefaultSegments(SegmentsEnemiesBiteBat, CustomGameSettings.BatEatSpawnFrequency);
		GridToggleUIControl[] gridToggleControlsHazardsPlants = GridToggleControlsHazardsPlants;
		foreach (GridToggleUIControl uiControl in gridToggleControlsHazardsPlants)
		{
			_onResetToCurrentSetting = (Action)Delegate.Combine(_onResetToCurrentSetting, (Action)delegate
			{
				uiControl.ResetToCurrentSetting();
			});
		}
		gridToggleControlsHazardsPlants = GridToggleControlsFood;
		foreach (GridToggleUIControl uiControl2 in gridToggleControlsHazardsPlants)
		{
			_onResetToCurrentSetting = (Action)Delegate.Combine(_onResetToCurrentSetting, (Action)delegate
			{
				uiControl2.ResetToCurrentSetting();
			});
		}
		gridToggleControlsHazardsPlants = GridToggleControlsItems;
		foreach (GridToggleUIControl uiControl3 in gridToggleControlsHazardsPlants)
		{
			_onResetToCurrentSetting = (Action)Delegate.Combine(_onResetToCurrentSetting, (Action)delegate
			{
				uiControl3.ResetToCurrentSetting();
			});
		}
		UpdateText();
		UpdateCustomizationTabViews();
		UpdateReadonly();
	}

	private bool IsReadonly()
	{
		if (!_isEditMode)
		{
			return true;
		}
		if (LevelManager.Instance.IsValid())
		{
			return !LevelManager.Instance.NetworkComponent.HasAuthority();
		}
		return true;
	}

	private void UpdateReadonly()
	{
		bool isReadonly = IsReadonly();
		EditOverlay.Visible = isReadonly;
		UIControlBase[] allControls = AllControls;
		for (int i = 0; i < allControls.Length; i++)
		{
			allControls[i].SetEnabled(!isReadonly);
		}
		CarouselSegmentUIControl[] materialControls = MaterialControls;
		for (int i = 0; i < materialControls.Length; i++)
		{
			materialControls[i].SetEnabled(!isReadonly);
		}
		GridToggleUIControl[] gridToggleControlsHazardsPlants = GridToggleControlsHazardsPlants;
		for (int i = 0; i < gridToggleControlsHazardsPlants.Length; i++)
		{
			gridToggleControlsHazardsPlants[i].SetEnabled(!isReadonly);
		}
		gridToggleControlsHazardsPlants = GridToggleControlsFood;
		for (int i = 0; i < gridToggleControlsHazardsPlants.Length; i++)
		{
			gridToggleControlsHazardsPlants[i].SetEnabled(!isReadonly);
		}
		gridToggleControlsHazardsPlants = GridToggleControlsItems;
		for (int i = 0; i < gridToggleControlsHazardsPlants.Length; i++)
		{
			gridToggleControlsHazardsPlants[i].SetEnabled(!isReadonly);
		}
		Button[] buttonsToMakeReadonly = ButtonsToMakeReadonly;
		foreach (Button obj in buttonsToMakeReadonly)
		{
			obj.Disabled = isReadonly;
			obj.FocusMode = (Control.FocusModeEnum)((!isReadonly) ? 2 : 0);
		}
	}

	protected void UpdateText()
	{
		SegmentsPresets.Title.Text = Localization.GameModePreset;
		SegmentsBiomeGeneration.Title.Text = Localization.CustomModeCaveGeneration;
		SegmentsBiomeLength.Title.Text = Localization.CustomModeBiomeLength;
		ValueInputSeed.Title.Text = Localization.CustomModeFixedSeed;
		ValueInputSeed.LineEdit.PlaceholderText = Localization.CustomModeSeed;
		SegmentsHydrantCheckpoints.Title.Text = Localization.CustomModeHydrantRetries;
		ToggleDisableDirectRevive.Title.Text = Localization.CustomModeDisableDirectRevive;
		ToggleDisableHydrantRevive.Title.Text = Localization.CustomModeDisableHydrantRevive;
		SegmentsExplosionRadius.Title.Text = Localization.CustomModeExplosionRadius;
		SegmentsExplosionDamage.Title.Text = Localization.CustomModeExplosionDamage;
		ToggleLowGravity.Title.Text = Localization.CustomModeLowGravity;
		for (int i = 0; i < MaterialControls.Length; i++)
		{
			MaterialControls[i].Title.Text = ValidMaterials[i].Name.GetLocalizedValue();
		}
		GridToggleUIControl[] gridToggleControlsHazardsPlants = GridToggleControlsHazardsPlants;
		for (int j = 0; j < gridToggleControlsHazardsPlants.Length; j++)
		{
			gridToggleControlsHazardsPlants[j].UpdateText();
		}
		SegmentsFallDamage.Title.Text = Localization.CustomModeFallDamage;
		ToggleFallRagdoll.Title.Text = Localization.CustomModeFallRagdoll;
		SegmentsHealthDrain.Title.Text = Localization.CustomModeHealthDrain;
		ToggleDisableRagdollOnHit.Title.Text = Localization.CustomModeDisableRagdollWhenHitByItems;
		ToggleDisableJump.Title.Text = Localization.CustomModeDisableJump;
		ToggleDisableGlowsticks.Title.Text = Localization.CustomModeDisableGlowsticks;
		ToggleDisablePickaxe.Title.Text = Localization.CustomModeDisablePickaxe;
		ToggleDisableHighSpeedPickaxe.Title.Text = Localization.CustomModeHighSpeedPickaxe;
		SegmentsPickaxeStrength.Title.Text = Localization.CustomModePickaxeStrength;
		SegmentsPackageAmount.Title.Text = Localization.CustomModePackageAmount;
		SegmentsSnackBoxAmount.Title.Text = Localization.CustomModeSnackBoxAmount;
		SegmentsBeanBoxAmount.Title.Text = Localization.CustomModeBeanBoxAmount;
		SegmentsReviveAmount.Title.Text = Localization.CustomModeReviveIdolAmount;
		ToggleInfiniteAmmo.Title.Text = Localization.CustomModeInfiniteAmmo;
		gridToggleControlsHazardsPlants = GridToggleControlsFood;
		for (int j = 0; j < gridToggleControlsHazardsPlants.Length; j++)
		{
			gridToggleControlsHazardsPlants[j].UpdateText();
		}
		gridToggleControlsHazardsPlants = GridToggleControlsItems;
		for (int j = 0; j < gridToggleControlsHazardsPlants.Length; j++)
		{
			gridToggleControlsHazardsPlants[j].UpdateText();
		}
		SegmentsEnemiesWorm.Title.Text = Localization.CustomModeWorm;
		SegmentsEnemiesBonkBat.Title.Text = Localization.CustomModeBonkBat;
		SegmentsEnemiesBoomBat.Title.Text = Localization.CustomModeBoomBat;
		SegmentsEnemiesBiteBat.Title.Text = Localization.CustomModeBiteBat;
	}

	public override void OnUIUpdate(double delta)
	{
		base.OnUIUpdate(delta);
		SegmentsPresets.OnUIUpdate(delta);
		SegmentsBiomeGeneration.OnUIUpdate(delta);
		SegmentsBiomeLength.OnUIUpdate(delta);
		ValueInputSeed.OnUIUpdate(delta);
		SegmentsHydrantCheckpoints.OnUIUpdate(delta);
		ToggleDisableDirectRevive.OnUIUpdate(delta);
		ToggleDisableHydrantRevive.OnUIUpdate(delta);
		SegmentsExplosionRadius.OnUIUpdate(delta);
		SegmentsExplosionDamage.OnUIUpdate(delta);
		ToggleLowGravity.OnUIUpdate(delta);
		for (int i = 0; i < MaterialControls.Length; i++)
		{
			MaterialControls[i].OnUIUpdate(delta);
		}
		GridToggleUIControl[] gridToggleControlsHazardsPlants = GridToggleControlsHazardsPlants;
		for (int j = 0; j < gridToggleControlsHazardsPlants.Length; j++)
		{
			gridToggleControlsHazardsPlants[j].OnUIUpdate(delta);
		}
		SegmentsFallDamage.OnUIUpdate(delta);
		ToggleFallRagdoll.OnUIUpdate(delta);
		SegmentsHealthDrain.OnUIUpdate(delta);
		ToggleDisableRagdollOnHit.OnUIUpdate(delta);
		ToggleDisableJump.OnUIUpdate(delta);
		ToggleDisableGlowsticks.OnUIUpdate(delta);
		ToggleDisablePickaxe.OnUIUpdate(delta);
		ToggleDisableHighSpeedPickaxe.OnUIUpdate(delta);
		SegmentsPickaxeStrength.OnUIUpdate(delta);
		SegmentsPackageAmount.OnUIUpdate(delta);
		SegmentsBeanBoxAmount.OnUIUpdate(delta);
		SegmentsSnackBoxAmount.OnUIUpdate(delta);
		SegmentsReviveAmount.OnUIUpdate(delta);
		ToggleInfiniteAmmo.OnUIUpdate(delta);
		gridToggleControlsHazardsPlants = GridToggleControlsFood;
		for (int j = 0; j < gridToggleControlsHazardsPlants.Length; j++)
		{
			gridToggleControlsHazardsPlants[j].OnUIUpdate(delta);
		}
		gridToggleControlsHazardsPlants = GridToggleControlsItems;
		for (int j = 0; j < gridToggleControlsHazardsPlants.Length; j++)
		{
			gridToggleControlsHazardsPlants[j].OnUIUpdate(delta);
		}
		SegmentsEnemiesWorm.OnUIUpdate(delta);
		SegmentsEnemiesBonkBat.OnUIUpdate(delta);
		SegmentsEnemiesBoomBat.OnUIUpdate(delta);
		SegmentsEnemiesBiteBat.OnUIUpdate(delta);
		UpdateInputChange();
		if (Input.IsActionJustPressed(InputActions.UiResetOption) && _currentControl.IsValid())
		{
			_currentControl.ApplyDefaultValue();
			UISoundManager.Instance.Play(UISoundType.Click);
		}
	}

	private void SetupSegments(CarouselSegmentUIControl segmentControl, Array<string> segments, Array<int> values, int defaultIndex, CustomGameSettings setting)
	{
		segmentControl.SetValues(segments);
		segmentControl.SetCurrentValue(values.IndexOf(CustomGameManager.GetGameSettingsIntRaw(setting, values[defaultIndex])));
		segmentControl.SetDefaultValue(defaultIndex);
		CarouselSegmentUIControl carouselSegmentUIControl = segmentControl;
		carouselSegmentUIControl.OnValueChanged = (Action<int>)Delegate.Combine(carouselSegmentUIControl.OnValueChanged, (Action<int>)delegate(int value)
		{
			if (!IsReadonly())
			{
				if (value == defaultIndex)
				{
					CustomGameManager.Instance.ClearSetting(setting);
				}
				else
				{
					CustomGameManager.Instance.SetSetting(setting, values[value]);
				}
			}
		});
		_onResetToCurrentSetting = (Action)Delegate.Combine(_onResetToCurrentSetting, (Action)delegate
		{
			if (segmentControl.IsValid())
			{
				segmentControl.SetCurrentValue(values.IndexOf(CustomGameManager.GetGameSettingsIntRaw(setting, values[defaultIndex])));
			}
		});
	}

	private void SetupDefaultSegments(CarouselSegmentUIControl segmentControl, CustomGameSettings setting)
	{
		SetupSegments(segmentControl, new Array<string>
		{
			Localization.CustomModeOff,
			Localization.CustomModeLow,
			Localization.CustomModeDefault,
			Localization.CustomModeHigh
		}, new Array<int> { 0, 1, 2, 3 }, 2, setting);
	}

	private void SetupToggle(ToggleUIControl toggleControl, bool defaultValue, CustomGameSettings setting)
	{
		toggleControl.SetValues(new Array<string>
		{
			Localization.OffText,
			Localization.OnText
		});
		toggleControl.SetCurrentValue(CustomGameManager.GetGameSettingsIntRaw(setting, defaultValue ? 1 : 0));
		toggleControl.SetDefaultValue(defaultValue ? 1 : 0);
		ToggleUIControl toggleUIControl = toggleControl;
		toggleUIControl.OnValueChanged = (Action<int>)Delegate.Combine(toggleUIControl.OnValueChanged, (Action<int>)delegate(int value)
		{
			if (!IsReadonly())
			{
				if (value == (defaultValue ? 1 : 0))
				{
					CustomGameManager.Instance.ClearSetting(setting);
				}
				else
				{
					CustomGameManager.Instance.SetSetting(setting, value);
				}
			}
		});
		_onResetToCurrentSetting = (Action)Delegate.Combine(_onResetToCurrentSetting, (Action)delegate
		{
			if (toggleControl.IsValid())
			{
				toggleControl.SetCurrentValue(CustomGameManager.GetGameSettingsIntRaw(setting, defaultValue ? 1 : 0));
			}
		});
	}

	private void SetupPresets()
	{
		Array<string> presetNames = new Array<string>();
		CustomGamePreset[] presets = CustomGameManager.Instance.Presets;
		foreach (CustomGamePreset preset in presets)
		{
			presetNames.Add(preset.Name.GetLocalizedValue());
		}
		presetNames.Add(Localization.CustomPresetCustom);
		SegmentsPresets.SetValues(presetNames);
		SegmentsPresets.SetCurrentValue(CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.SelectedPreset, 0));
		SegmentsPresets.SetDefaultValue(0);
		CarouselSegmentUIControl segmentsPresets = SegmentsPresets;
		segmentsPresets.OnValueChanged = (Action<int>)Delegate.Combine(segmentsPresets.OnValueChanged, (Action<int>)delegate(int value)
		{
			if (!IsReadonly())
			{
				if (value != presetNames.Count - 1)
				{
					_isApplyingPreset = true;
					CustomGameManager.Instance.ApplyPreset(CustomGameManager.Instance.Presets[value]);
					CustomGameManager.Instance.SetSetting(CustomGameSettings.SelectedPreset, value, notify: false);
					_isApplyingPreset = false;
				}
				else
				{
					_isApplyingPreset = true;
					CustomGameManager.Instance.SetSetting(CustomGameSettings.SelectedPreset, value, notify: false);
					_isApplyingPreset = false;
				}
			}
		});
		_onResetToCurrentSetting = (Action)Delegate.Combine(_onResetToCurrentSetting, (Action)delegate
		{
			if (SegmentsPresets.IsValid() && !_isApplyingPreset)
			{
				SegmentsPresets.SetCurrentValue(CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings.SelectedPreset, 0), sendNotification: false);
			}
		});
	}

	private void SetupMaterials()
	{
		Array<string> materialNames = new Array<string>();
		Array<int> materialIds = new Array<int>();
		Array<Texture2D> materialIcons = new Array<Texture2D>();
		MaterialConfig[] validMaterials = ValidMaterials ?? System.Array.Empty<MaterialConfig>();
		foreach (MaterialConfig materialConfig in validMaterials)
		{
			if (materialConfig.IsValid())
			{
				materialNames.Add(materialConfig.Name.GetLocalizedValue());
				materialIds.Add(materialConfig.MaterialId);
				materialIcons.Add(materialConfig.Icon);
			}
		}
		for (int j = 0; j < (MaterialControls?.Length ?? 0) && j < materialIds.Count; j++)
		{
			CarouselSegmentUIControl control = MaterialControls[j];
			if (!control.IsValid())
			{
				continue;
			}
			CustomGameSettings setting = CustomGameManager.GetGameSettingsForMaterial((byte)materialIds[j]);
			if (!control.IconTitle.IsValid() || !control.IconValue.IsValid()) continue;
			control.IconTitle.Visible = true;
			control.IconTitle.Texture = materialIcons[j];
			control.IconValue.Visible = true;
			control.SetValues(materialNames);
			control.SetCurrentValue(materialIds.IndexOf(CustomGameManager.GetGameSettingsIntRaw(setting, materialIds[j])));
			control.IconValue.Texture = materialIcons[control.CurrentIndex];
			control.SetDefaultValue(j);
			int materialId = materialIds[j];
			int defaultIndex = j;
			CarouselSegmentUIControl carouselSegmentUIControl = control;
			carouselSegmentUIControl.OnValueChanged = (Action<int>)Delegate.Combine(carouselSegmentUIControl.OnValueChanged, (Action<int>)delegate(int value)
			{
				if (!IsReadonly())
				{
					if (value == defaultIndex)
					{
						CustomGameManager.Instance.ClearSetting(setting);
					}
					else
					{
						CustomGameManager.Instance.SetSetting(setting, materialIds[value]);
					}
				}
				control.IconValue.Texture = materialIcons[value];
			});
			_onResetToCurrentSetting = (Action)Delegate.Combine(_onResetToCurrentSetting, (Action)delegate
			{
				if (control.IsValid())
				{
					control.SetCurrentValue(materialIds.IndexOf(CustomGameManager.GetGameSettingsIntRaw(setting, materialId)));
				}
			});
		}
	}

	private void SetTabActive(int index)
	{
		UpdateCustomizationTabViews();
		if (InputManager.LastInputType == InputType.Gamepad && _isEditMode)
		{
			TabDefaultFocusControls[index].GrabFocus();
		}
	}

	public override void OnGuiFocusChanged(Control node)
	{
		base.OnGuiFocusChanged(node);
		if (node is UIControlBase control)
		{
			_currentControl = control;
		}
		else
		{
			_currentControl = null;
		}
	}

	private void GameEventBusOnOnGameEventReceived(GameplayTag tag, IGameEvent eventData)
	{
		if (object.Equals(tag, GameplayTags.Game_Restart) && IsVisible())
		{
			OnCloseButtonClicked();
		}
	}

	private void OnCloseButtonClicked()
	{
		Hide();
	}

	public void UpdateInputChange()
	{
		InputSource inputSource = InputManager.LastInputSource;
		if (inputSource == _lastInputSource)
		{
			return;
		}
		_lastInputSource = inputSource;
		if (InputManager.IsInputSourceGamepad(inputSource))
		{
			Control[] showKeyboardControls = ShowKeyboardControls;
			for (int i = 0; i < showKeyboardControls.Length; i++)
			{
				showKeyboardControls[i].Visible = false;
			}
			showKeyboardControls = ShowGamepadControls;
			for (int i = 0; i < showKeyboardControls.Length; i++)
			{
				showKeyboardControls[i].Visible = true;
			}
			_isEditMode = false;
			UpdateEditMode();
		}
		if (InputManager.IsInputSourceKeyboardOrMouse(inputSource))
		{
			Control[] showKeyboardControls = ShowKeyboardControls;
			for (int i = 0; i < showKeyboardControls.Length; i++)
			{
				showKeyboardControls[i].Visible = true;
			}
			showKeyboardControls = ShowGamepadControls;
			for (int i = 0; i < showKeyboardControls.Length; i++)
			{
				showKeyboardControls[i].Visible = false;
			}
			_isEditMode = true;
			UpdateEditMode();
		}
	}

	public override void _Input(InputEvent inputEvent)
	{
		base._Input(inputEvent);
		if (!IsVisible() || !InputManager.IsCursorVisible)
		{
			return;
		}
		HandleTabBar(CustomizationTabBar);
		if (!inputEvent.IsActionReleased(InputActions.UiCancel))
		{
			return;
		}
		bool isGamepad = InputManager.IsInputSourceGamepad(InputManager.LastInputSource);
		if (_isEditMode & isGamepad)
		{
			_isEditMode = false;
			UpdateEditMode();
			return;
		}
		WaitFrameJob.Create(delegate
		{
			if (this.IsValid())
			{
				GetViewport().SetInputAsHandled();
				OnCloseButtonClicked();
			}
		}, 1uL);
	}

	private void UpdateEditMode()
	{
		if (LevelManager.Instance.IsValid() && !LevelManager.Instance.NetworkComponent.HasAuthority())
		{
			StartButton.Disabled = true;
			EditButton.Visible = false;
			CloseButton.Disabled = false;
			StartButton.FocusMode = Control.FocusModeEnum.All;
			EditButton.FocusMode = Control.FocusModeEnum.All;
			CloseButton.FocusMode = Control.FocusModeEnum.All;
			UpdateReadonly();
			return;
		}
		bool isGamepad = InputManager.IsInputSourceGamepad(InputManager.LastInputSource);
		if (isGamepad)
		{
			StartButton.Disabled = _isEditMode;
			EditButton.Disabled = _isEditMode;
			EditButton.Visible = true;
			CloseButton.Disabled = _isEditMode;
			StartButton.FocusMode = (Control.FocusModeEnum)((!_isEditMode) ? 2 : 0);
			EditButton.FocusMode = (Control.FocusModeEnum)((!_isEditMode) ? 2 : 0);
			CloseButton.FocusMode = (Control.FocusModeEnum)((!_isEditMode) ? 2 : 0);
		}
		else
		{
			StartButton.Disabled = !LevelManager.Instance.IsValid() || !LevelManager.Instance.NetworkComponent.HasAuthority();
			EditButton.Visible = false;
			CloseButton.Disabled = false;
			StartButton.FocusMode = Control.FocusModeEnum.All;
			EditButton.FocusMode = Control.FocusModeEnum.All;
			CloseButton.FocusMode = Control.FocusModeEnum.All;
		}
		Control[] controlsOnlyInEditMode = ControlsOnlyInEditMode;
		for (int i = 0; i < controlsOnlyInEditMode.Length; i++)
		{
			controlsOnlyInEditMode[i].Visible = _isEditMode;
		}
		UpdateReadonly();
		if (isGamepad)
		{
			if (_isEditMode)
			{
				SegmentsPresets.GrabFocus();
			}
			else
			{
				StartButton.GrabFocus();
			}
		}
	}

	public void HandleTabBar(TabBar tabBar)
	{
		if (!ValueInputSeed.LineEdit.IsEditing())
		{
			if (Input.IsActionJustPressed(InputActions.UiTabNext))
			{
				int currentTabIndex = tabBar.CurrentTab;
				currentTabIndex = (currentTabIndex + 1) % tabBar.TabCount;
				tabBar.SetCurrentTab(currentTabIndex);
			}
			if (Input.IsActionJustPressed(InputActions.UiTabPrev))
			{
				int currentTabIndex2 = tabBar.CurrentTab;
				currentTabIndex2 = (currentTabIndex2 - 1 + tabBar.TabCount) % tabBar.TabCount;
				tabBar.SetCurrentTab(currentTabIndex2);
			}
		}
	}

	private void UpdateCustomizationTabViews()
	{
		int currentTab = CustomizationTabBar.GetCurrentTab();
		for (int i = 0; i < CustomizationTabBar.TabCount; i++)
		{
			CustomizationTabBarItems[i].SetVisible(i == currentTab);
		}
	}

	private void DisableAllHazardsAndPlants()
	{
		GridToggleUIControl[] gridToggleControlsHazardsPlants = GridToggleControlsHazardsPlants;
		for (int i = 0; i < gridToggleControlsHazardsPlants.Length; i++)
		{
			gridToggleControlsHazardsPlants[i].SetCurrentValue(0);
		}
	}

	private void EnableAllHazardsAndPlants()
	{
		GridToggleUIControl[] gridToggleControlsHazardsPlants = GridToggleControlsHazardsPlants;
		for (int i = 0; i < gridToggleControlsHazardsPlants.Length; i++)
		{
			gridToggleControlsHazardsPlants[i].SetCurrentValue(1);
		}
	}

	private void DisableAllFood()
	{
		GridToggleUIControl[] gridToggleControlsFood = GridToggleControlsFood;
		for (int i = 0; i < gridToggleControlsFood.Length; i++)
		{
			gridToggleControlsFood[i].SetCurrentValue(0);
		}
	}

	private void EnableAllFood()
	{
		GridToggleUIControl[] gridToggleControlsFood = GridToggleControlsFood;
		for (int i = 0; i < gridToggleControlsFood.Length; i++)
		{
			gridToggleControlsFood[i].SetCurrentValue(1);
		}
	}

	private void DisableAllItems()
	{
		GridToggleUIControl[] gridToggleControlsItems = GridToggleControlsItems;
		for (int i = 0; i < gridToggleControlsItems.Length; i++)
		{
			gridToggleControlsItems[i].SetCurrentValue(0);
		}
	}

	private void EnableAllItems()
	{
		GridToggleUIControl[] gridToggleControlsItems = GridToggleControlsItems;
		for (int i = 0; i < gridToggleControlsItems.Length; i++)
		{
			gridToggleControlsItems[i].SetCurrentValue(1);
		}
	}

	private void OnStartGameButtonClicked()
	{
		GameModeManager.Instance.SetMode(2);
		GameController.Instance.LoadGameplayLevelInNetwork();
	}

	private void OnEditButtonClicked()
	{
		if (!_isEditMode)
		{
			_isEditMode = true;
			UpdateEditMode();
		}
	}
}
