using System;
using Godot;
using Godot.Collections;

public partial class GeneralOptionsContentUIView : OptionsContentUIViewBase
{
	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public ListSelectUIControl LanguageSelect;

	[Export(PropertyHint.None, "")]
	public PackedScene ManageBlockedUIPrefab;

	[Export(PropertyHint.None, "")]
	public PackedScene ListSelectUIPrefab;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl UseMetricUnitsCarousel;

	[Export(PropertyHint.None, "")]
	public SliderUIControl CameraFovSlider;

	[Export(PropertyHint.None, "")]
	public SliderUIControl ScreenshakeSlider;

	[Export(PropertyHint.None, "")]
	public SliderUIControl VibrationSlider;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl NameTagsCarousel;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl LobbyVisibilityModeCarousel;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl CrossplayCarousel;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl EosRelayCarousel;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl AnalyticsModeCarousel;

	[Export(PropertyHint.None, "")]
	public ButtonUIControl CrowdControlButtonConnect;

	[Export(PropertyHint.None, "")]
	public Button CrowdControlButton_Twitch;

	[Export(PropertyHint.None, "")]
	public Button CrowdControlButton_Youtube;

	[Export(PropertyHint.None, "")]
	public Button CrowdControlButton_Discord;

	[Export(PropertyHint.None, "")]
	public ButtonUIControl ChaosTricksButtonConnect;

	[Export(PropertyHint.None, "")]
	public ButtonUIControl SpeedrunButtonConnect;

	[Export(PropertyHint.None, "")]
	public ButtonUIControl ManageBlockedPlayersButton;

	[Export(PropertyHint.None, "")]
	public Control CrowdControlPanel;

	[Export(PropertyHint.None, "")]
	public Control AnalyticsPanel;

	[Export(PropertyHint.None, "")]
	public Control ManageBlockedPlayersPanel;

	private static readonly StringName LanguageNameKey = new StringName("LanguageName");

	private Array<string> _languages = new Array<string>();

	private ManageBlockedPlayersUIViewController _manageBlockedPlayersUIViewController;

	private ListSelectUIViewController _languageSelectUIViewController;

	public override void _Ready()
	{
		base._Ready();
		LanguageSelect.SetCurrentValue(LocalizationManager.Instance.GetIndexOfLocale(SettingsManager.Current.General.Locale));
		LanguageSelect.SetDefaultValue(LocalizationManager.Instance.GetIndexOfLocale(GeneralSettings.Defaults.Locale));
		ListSelectUIControl languageSelect = LanguageSelect;
		languageSelect.OnValueChanged = (Action<int>)Delegate.Combine(languageSelect.OnValueChanged, (Action<int>)delegate(int index)
		{
			SettingsManager.Current.General.Locale = LocalizationManager.Instance.GetLocaleForIndex(index);
			SettingsManager.Current.General.ApplyLanguage();
			SettingsManager.SaveSettings();
		});
		ListSelectUIControl languageSelect2 = LanguageSelect;
		languageSelect2.OnOpenRequested = (Action)Delegate.Combine(languageSelect2.OnOpenRequested, new Action(OnLanguageSelectOpenRequested));
		UseMetricUnitsCarousel.SetCurrentValue(SettingsManager.Current.General.UseMetricUnits ? 1 : 0);
		UseMetricUnitsCarousel.SetDefaultValue(GeneralSettings.Defaults.UseMetricUnits ? 1 : 0);
		CarouselUIControl useMetricUnitsCarousel = UseMetricUnitsCarousel;
		useMetricUnitsCarousel.OnValueChanged = (Action<int>)Delegate.Combine(useMetricUnitsCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			SettingsManager.Current.General.UseMetricUnits = index == 1;
			SettingsManager.SaveSettings();
		});
		CameraFovSlider.SetValues(45f, 100f, 1f, "F0");
		CameraFovSlider.SetCurrentValue(SettingsManager.Current.General.CameraFov);
		CameraFovSlider.SetDefaultValue(GeneralSettings.Defaults.CameraFov);
		SliderUIControl cameraFovSlider = CameraFovSlider;
		cameraFovSlider.OnValueChanged = (Action<float>)Delegate.Combine(cameraFovSlider.OnValueChanged, (Action<float>)delegate(float value)
		{
			SettingsManager.Current.General.CameraFov = value;
			SettingsManager.SaveSettings();
		});
		ScreenshakeSlider.SetValues(0f, 100f, 1f, "F0", "%");
		ScreenshakeSlider.SetCurrentValue(SettingsManager.Current.General.ScreenshakeIntensity * 100f);
		ScreenshakeSlider.SetDefaultValue(GeneralSettings.Defaults.ScreenshakeIntensity * 100f);
		SliderUIControl screenshakeSlider = ScreenshakeSlider;
		screenshakeSlider.OnValueChanged = (Action<float>)Delegate.Combine(screenshakeSlider.OnValueChanged, (Action<float>)delegate(float value)
		{
			SettingsManager.Current.General.ScreenshakeIntensity = value * 0.01f;
			SettingsManager.SaveSettings();
		});
		VibrationSlider.SetValues(0f, 200f, 1f, "F0", "%");
		VibrationSlider.SetCurrentValue(SettingsManager.Current.General.VibrationIntensity * 100f);
		VibrationSlider.SetDefaultValue(GeneralSettings.Defaults.VibrationIntensity * 100f);
		SliderUIControl vibrationSlider = VibrationSlider;
		vibrationSlider.OnValueChanged = (Action<float>)Delegate.Combine(vibrationSlider.OnValueChanged, (Action<float>)delegate(float value)
		{
			SettingsManager.Current.General.VibrationIntensity = value * 0.01f;
			SettingsManager.SaveSettings();
			VibrationHelper.Vibrate(0.5f, 0.5f, 0.15f);
		});
		NameTagsCarousel.SetCurrentValue((int)SettingsManager.Current.General.NameTagSize);
		NameTagsCarousel.SetDefaultValue((int)GeneralSettings.Defaults.NameTagSize);
		CarouselUIControl nameTagsCarousel = NameTagsCarousel;
		nameTagsCarousel.OnValueChanged = (Action<int>)Delegate.Combine(nameTagsCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			SettingsManager.Current.General.NameTagSize = (NameTagSize)index;
			SettingsManager.SaveSettings();
		});
		LobbyVisibilityModeCarousel.SetCurrentValue((int)SettingsManager.Current.General.LobbyVisibility);
		LobbyVisibilityModeCarousel.SetDefaultValue((int)GeneralSettings.Defaults.LobbyVisibility);
		CarouselUIControl lobbyVisibilityModeCarousel = LobbyVisibilityModeCarousel;
		lobbyVisibilityModeCarousel.OnValueChanged = (Action<int>)Delegate.Combine(lobbyVisibilityModeCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			SettingsManager.Current.General.LobbyVisibility = (LobbyVisibilityMode)index;
			SettingsManager.Current.General.ApplyLobbyVisibility();
			SettingsManager.SaveSettings();
		});
		CrossplayCarousel.Visible = Game.IsRunningOnConsole || Game.IsRunningOnMobile;
		CrossplayCarousel.SetCurrentValue(SettingsManager.Current.General.AllowCrossplay ? 1 : 0);
		CrossplayCarousel.SetDefaultValue(GeneralSettings.Defaults.AllowCrossplay ? 1 : 0);
		CarouselUIControl crossplayCarousel = CrossplayCarousel;
		crossplayCarousel.OnValueChanged = (Action<int>)Delegate.Combine(crossplayCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			if (Network.IsInOnlineLobby)
			{
				CrossplayCarousel.SetCurrentValue(SettingsManager.Current.General.AllowCrossplay ? 1 : 0, sendNotification: false);
			}
			else
			{
				SettingsManager.Current.General.AllowCrossplay = index == 1;
				SettingsManager.Current.General.ApplyAllowCrossplay();
				SettingsManager.SaveSettings();
			}
		});
		EosRelayCarousel.SetCurrentValue(SettingsManager.Current.General.EosForceRelay ? 1 : 0);
		EosRelayCarousel.SetDefaultValue(GeneralSettings.Defaults.EosForceRelay ? 1 : 0);
		CarouselUIControl eosRelayCarousel = EosRelayCarousel;
		eosRelayCarousel.OnValueChanged = (Action<int>)Delegate.Combine(eosRelayCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			SettingsManager.Current.General.EosForceRelay = index == 1;
			SettingsManager.Current.General.ApplyEosForceRelay();
			SettingsManager.SaveSettings();
		});
		AnalyticsModeCarousel.SetCurrentValue(SettingsManager.Current.General.IsAnalyticsEnabled ? 1 : 0);
		AnalyticsModeCarousel.SetDefaultValue(GeneralSettings.Defaults.IsAnalyticsEnabled ? 1 : 0);
		CarouselUIControl analyticsModeCarousel = AnalyticsModeCarousel;
		analyticsModeCarousel.OnValueChanged = (Action<int>)Delegate.Combine(analyticsModeCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			bool flag = index == 1;
			if (flag)
			{
				GameController.Instance.ShowAnalyticsDialog(delegate(bool response)
				{
					SettingsManager.Current.General.IsAnalyticsEnabled = response;
					SettingsManager.Current.General.Apply();
					SettingsManager.SaveSettings();
					AnalyticsModeCarousel.SetCurrentValue(response ? 1 : 0, sendNotification: false);
				});
			}
			else
			{
				SettingsManager.Current.General.IsAnalyticsEnabled = flag;
				SettingsManager.Current.General.ApplyDataCollection();
				SettingsManager.SaveSettings();
			}
		});
		ButtonUIControl crowdControlButtonConnect = CrowdControlButtonConnect;
		crowdControlButtonConnect.OnButtonPressed = (Action)Delegate.Combine(crowdControlButtonConnect.OnButtonPressed, (Action)delegate
		{
			OnCrowdControlConnect();
		});
		CrowdControlButton_Twitch.Pressed += delegate
		{
			CrowdControlManager.Instance.LoginWithPlatform("twitch");
		};
		CrowdControlButton_Youtube.Pressed += delegate
		{
			CrowdControlManager.Instance.LoginWithPlatform("youtube");
		};
		CrowdControlButton_Discord.Pressed += delegate
		{
			CrowdControlManager.Instance.LoginWithPlatform("discord");
		};
		ButtonUIControl chaosTricksButtonConnect = ChaosTricksButtonConnect;
		chaosTricksButtonConnect.OnButtonPressed = (Action)Delegate.Combine(chaosTricksButtonConnect.OnButtonPressed, new Action(OnChaosTricksButtonPressed));
		ButtonUIControl speedrunButtonConnect = SpeedrunButtonConnect;
		speedrunButtonConnect.OnButtonPressed = (Action)Delegate.Combine(speedrunButtonConnect.OnButtonPressed, new Action(OnSpeedrunButtonConnectPressed));
		if (!Game.IsRunningOnConsole)
		{
			if (AnalyticsModeCarousel.IsValid())
			{
				AnalyticsModeCarousel.FocusNeighborBottom = LanguageSelect.GetPath();
				LanguageSelect.FocusNeighborTop = AnalyticsModeCarousel.GetPath();
			}
			ManageBlockedPlayersPanel.Visible = false;
		}
		else
		{
			ButtonUIControl manageBlockedPlayersButton = ManageBlockedPlayersButton;
			manageBlockedPlayersButton.OnButtonPressed = (Action)Delegate.Combine(manageBlockedPlayersButton.OnButtonPressed, new Action(OnManageBlockedPlayersPressed));
			ManageBlockedPlayersButton.FocusNeighborBottom = LanguageSelect.GetPath();
			LanguageSelect.FocusNeighborTop = ManageBlockedPlayersButton.GetPath();
			ManageBlockedPlayersPanel.Visible = true;
		}
		if (Game.IsRunningOnConsole || Game.IsRunningOnMobile)
		{
			CrowdControlPanel.Visible = false;
			AnalyticsPanel.Visible = false;
		}
	}

	public override void _EnterTree()
	{
		base._EnterTree();
		CrowdControlManager instance = CrowdControlManager.Instance;
		instance.OnReadyToLogin = (Action)Delegate.Combine(instance.OnReadyToLogin, new Action(OnCrowdControlReadyToLogin));
		CrowdControlManager instance2 = CrowdControlManager.Instance;
		instance2.OnLoggedIn = (Action)Delegate.Combine(instance2.OnLoggedIn, new Action(OnCrowdControlLoggedIn));
		ChaosTricksManager instance3 = ChaosTricksManager.Instance;
		instance3.OnConnectionChanged = (Action)Delegate.Combine(instance3.OnConnectionChanged, new Action(UpdateChaosTricksButtonText));
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		CrowdControlManager instance = CrowdControlManager.Instance;
		instance.OnReadyToLogin = (Action)Delegate.Remove(instance.OnReadyToLogin, new Action(OnCrowdControlReadyToLogin));
		CrowdControlManager instance2 = CrowdControlManager.Instance;
		instance2.OnLoggedIn = (Action)Delegate.Remove(instance2.OnLoggedIn, new Action(OnCrowdControlLoggedIn));
		ChaosTricksManager instance3 = ChaosTricksManager.Instance;
		instance3.OnConnectionChanged = (Action)Delegate.Remove(instance3.OnConnectionChanged, new Action(UpdateChaosTricksButtonText));
	}

	public override void OnViewDidAppear()
	{
		base.OnViewDidAppear();
		LocalizationManager.Instance.UpdateAvailableLocales();
		LobbyVisibilityModeCarousel.SetCurrentValue((int)SettingsManager.Current.General.LobbyVisibility);
		CrossplayCarousel.SetEnabled(!Network.IsInOnlineLobby);
	}

	public override void OnUIUpdate(double delta)
	{
		base.OnUIUpdate(delta);
		LanguageSelect.OnUIUpdate(delta);
		UseMetricUnitsCarousel.OnUIUpdate(delta);
		NameTagsCarousel.OnUIUpdate(delta);
		LobbyVisibilityModeCarousel.OnUIUpdate(delta);
		CrossplayCarousel.OnUIUpdate(delta);
		EosRelayCarousel.OnUIUpdate(delta);
		CameraFovSlider.OnUIUpdate(delta);
		ScreenshakeSlider.OnUIUpdate(delta);
		VibrationSlider.OnUIUpdate(delta);
		if (AnalyticsModeCarousel.IsValid())
		{
			AnalyticsModeCarousel.OnUIUpdate(delta);
		}
		CrowdControlButtonConnect.OnUIUpdate(delta);
		SpeedrunButtonConnect.OnUIUpdate(delta);
		ChaosTricksButtonConnect.OnUIUpdate(delta);
		ManageBlockedPlayersButton.OnUIUpdate(delta);
	}

	protected override void UpdateText()
	{
		LanguageSelect.Title.Text = Localization.LanguageText;
		_languages.Clear();
		foreach (string locale in LocalizationManager.Instance.AvailableLocales)
		{
			if (locale == "en")
			{
				_languages.Add("English");
			}
			else if (locale.StartsWith("zuser"))
			{
				_languages.Add(LocalizationManager.Instance.GetUserLanguageName(locale));
			}
			else
			{
				_languages.Add(GetLanguageName(locale));
			}
		}
		LanguageSelect.SetValues(_languages);
		UseMetricUnitsCarousel.Title.Text = Localization.UnitsSystemText;
		UseMetricUnitsCarousel.SetValues(new Array<string>
		{
			Localization.ImperialText,
			Localization.MetricText
		});
		CameraFovSlider.Title.Text = Localization.FovText;
		ScreenshakeSlider.Title.Text = Localization.ScreenshakeIntensityText;
		VibrationSlider.Title.Text = Localization.VibrationText;
		NameTagsCarousel.Title.Text = Localization.ShowPlayerNamesText;
		NameTagsCarousel.SetValues(new Array<string>
		{
			Localization.NameTagSizeNone,
			Localization.NameTagSizeSmall,
			Localization.NameTagSizeMedium,
			Localization.NameTagSizeBig
		});
		LobbyVisibilityModeCarousel.Title.Text = Localization.LobbyVisibilityModeText;
		LobbyVisibilityModeCarousel.SetValues(new Array<string>
		{
			Localization.InviteOnlyText,
			Localization.OpenFriendsText,
			Localization.PublicText
		});
		CrossplayCarousel.Title.Text = Localization.CrossplayText;
		CrossplayCarousel.SetValues(new Array<string>
		{
			Localization.DisabledText,
			Localization.EnabledText
		});
		EosRelayCarousel.Title.Text = Localization.NetworkForceRelaySettingsText;
		EosRelayCarousel.SetValues(new Array<string>
		{
			Localization.DisabledText,
			Localization.EnabledText
		});
		if (AnalyticsModeCarousel.IsValid())
		{
			AnalyticsModeCarousel.Title.Text = Localization.AnalyticsText;
			AnalyticsModeCarousel.SetValues(new Array<string>
			{
				Localization.DisabledText,
				Localization.EnabledText
			});
		}
		CrowdControlButtonConnect.Title.Text = "Crowd Control";
		if (!CrowdControlManager.Instance.IsConnected())
		{
			CrowdControlButtonConnect.Button.Text = Localization.CrowdControlConnectText;
		}
		else if (CrowdControlManager.Instance.IsLoggedIn())
		{
			CrowdControlButtonConnect.Button.Text = Localization.CrowdControlDisconnectText;
		}
		else
		{
			CrowdControlButton_Twitch.Visible = true;
			CrowdControlButton_Youtube.Visible = true;
			CrowdControlButton_Discord.Visible = true;
			CrowdControlButtonConnect.Button.Visible = false;
		}
		CrowdControlButtonConnect.Button.Disabled = false;
		ChaosTricksButtonConnect.Title.Text = "Chaos Tricks";
		UpdateChaosTricksButtonText();
		SpeedrunButtonConnect.Title.Text = Localization.SpeedrunText;
		SpeedrunButtonConnect.Button.Text = (LiveSplitManager.Instance.IsConnectedAndEnabled ? Localization.SpeedrunDisconnectText : Localization.SpeedrunConnectText);
		ManageBlockedPlayersButton.Title.Text = Localization.BlockedPlayersText;
		ManageBlockedPlayersButton.Button.Text = Localization.BlockedPlayersManageText;
	}

	private void OnManageBlockedPlayersPressed()
	{
		if (ManageBlockedUIPrefab.IsValid() || !_manageBlockedPlayersUIViewController.IsValid())
		{
			_manageBlockedPlayersUIViewController = ManageBlockedUIPrefab.Instantiate<ManageBlockedPlayersUIViewController>(PackedScene.GenEditState.Disabled);
			base.OptionsViewController.RootLayer.AddChild(_manageBlockedPlayersUIViewController, forceReadableName: false, InternalMode.Disabled);
		}
		_manageBlockedPlayersUIViewController.Show();
	}

	private void OnLanguageSelectOpenRequested()
	{
		if (!_languageSelectUIViewController.IsValid())
		{
			_languageSelectUIViewController = ListSelectUIPrefab.Instantiate<ListSelectUIViewController>(PackedScene.GenEditState.Disabled);
			base.OptionsViewController.RootLayer.AddChild(_languageSelectUIViewController, forceReadableName: false, InternalMode.Disabled);
		}
		_languageSelectUIViewController.Open(Localization.LanguageText, _languages, LanguageSelect.CurrentIndex, delegate(int index)
		{
			LanguageSelect.SetCurrentValue(index);
		});
	}

	private static string GetLanguageName(string locale)
	{
		return FindLanguageName(locale, exact: true) ?? FindLanguageName(locale, exact: false) ?? locale;
	}

	private static string FindLanguageName(string locale, bool exact)
	{
		foreach (Translation translation in TranslationServer.FindTranslations(locale, exact))
		{
			if (translation.IsValid())
			{
				string name = translation.GetMessage(LanguageNameKey).ToString();
				if (!string.IsNullOrEmpty(name))
				{
					return name;
				}
			}
		}
		return null;
	}

	private void UpdateChaosTricksButtonText()
	{
		if (ChaosTricksButtonConnect.IsValid())
		{
			ChaosTricksButtonConnect.Button.Text = (ChaosTricksManager.Instance.IsConnected() ? Localization.CrowdControlDisconnectText : Localization.CrowdControlConnectText);
		}
	}

	private void OnCrowdControlConnect()
	{
		if (CrowdControlManager.Instance.IsConnected())
		{
			CrowdControlManager.Instance.Disconnect();
			CrowdControlButtonConnect.Button.Text = Localization.CrowdControlConnectText;
		}
		else
		{
			CrowdControlManager.Instance.Connect();
			CrowdControlButtonConnect.Button.Text = Localization.CrowdControlConnectingText;
			CrowdControlButtonConnect.Button.Disabled = true;
		}
	}

	private void OnCrowdControlReadyToLogin()
	{
		CrowdControlButton_Twitch.Visible = true;
		CrowdControlButton_Youtube.Visible = true;
		CrowdControlButton_Discord.Visible = true;
		CrowdControlButtonConnect.Button.Visible = false;
	}

	private void OnCrowdControlLoggedIn()
	{
		CrowdControlButton_Twitch.Visible = false;
		CrowdControlButton_Youtube.Visible = false;
		CrowdControlButton_Discord.Visible = false;
		CrowdControlButtonConnect.Button.Visible = true;
		CrowdControlButtonConnect.Button.Text = Localization.CrowdControlDisconnectText;
		CrowdControlButtonConnect.Button.Disabled = false;
	}

	private void OnSpeedrunButtonConnectPressed()
	{
		if (LiveSplitManager.Instance.IsConnectedAndEnabled)
		{
			LiveSplitManager.Instance.Disconnect();
			SpeedrunButtonConnect.Button.Text = Localization.SpeedrunConnectText;
		}
		else
		{
			LiveSplitManager.Instance.Connect();
			SpeedrunButtonConnect.Button.Text = (LiveSplitManager.Instance.IsConnectedAndEnabled ? Localization.SpeedrunDisconnectText : Localization.SpeedrunConnectText);
		}
	}

	private void OnChaosTricksButtonPressed()
	{
		if (ChaosTricksManager.Instance.IsConnected())
		{
			ChaosTricksManager.Instance.Disconnect();
			ChaosTricksButtonConnect.Button.Text = Localization.CrowdControlConnectText;
		}
		else
		{
			ChaosTricksManager.Instance.Connect();
			ChaosTricksButtonConnect.Button.Text = Localization.CrowdControlConnectingText;
		}
	}
}
