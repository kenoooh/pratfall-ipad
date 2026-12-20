#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Collections.Generic;
using Godot;
using Godot.Collections;

public partial class AudioOptionsContentUIView : OptionsContentUIViewBase
{
	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public CarouselUIControl OutputDeviceCarousel;

	[Export(PropertyHint.None, "")]
	public SliderUIControl MasterVolumeCarousel;

	[Export(PropertyHint.None, "")]
	public SliderUIControl MusicVolumeCarousel;

	[Export(PropertyHint.None, "")]
	public SliderUIControl EnvironmentVolumeCarousel;

	[Export(PropertyHint.None, "")]
	public SliderUIControl VoiceVolumeCarousel;

	[Export(PropertyHint.None, "")]
	public SliderUIControl EffectsVolumeCarousel;

	[Export(PropertyHint.None, "")]
	public SliderUIControl UiVolumeCarousel;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl VoiceChatEnabledCarousel;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl PushToTalkCarousel;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl DenoiserCarousel;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl EosDeviceCarousel;

	[Export(PropertyHint.None, "")]
	public ButtonUIControl SteamVoiceButton;

	private string[] _devices;

	private readonly Array<string> _eosDeviceNames = new Array<string>();

	public override void _Ready()
	{
		base._Ready();
		UpdateOutputDevices();
		UpdateEosDevices();
		OutputDeviceCarousel.Value.AutowrapMode = TextServer.AutowrapMode.Word;
		OutputDeviceCarousel.SetCurrentValue(GetOutputDeviceIndex(SettingsManager.Current.Audio.OutputDeviceName));
		OutputDeviceCarousel.SetDefaultValue(GetOutputDeviceIndex(AudioSettings.Defaults.OutputDeviceName));
		CarouselUIControl outputDeviceCarousel = OutputDeviceCarousel;
		outputDeviceCarousel.OnValueChanged = (Action<int>)Delegate.Combine(outputDeviceCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			if (index >= 0 && index < _devices.Length)
			{
				SettingsManager.Current.Audio.OutputDeviceName = _devices[index];
				SettingsManager.Current.Audio.ApplyOutputDevice();
				SettingsManager.SaveSettings(0f);
			}
		});
		MasterVolumeCarousel.SetValues(0f, 100f, 1f, "F0", "%");
		MasterVolumeCarousel.SetCurrentValue(SettingsManager.Current.Audio.MasterVolumeLinear);
		MasterVolumeCarousel.SetDefaultValue(AudioSettings.Defaults.MasterVolumeLinear);
		SliderUIControl masterVolumeCarousel = MasterVolumeCarousel;
		masterVolumeCarousel.OnValueChanged = (Action<float>)Delegate.Combine(masterVolumeCarousel.OnValueChanged, (Action<float>)delegate(float value)
		{
			SettingsManager.Current.Audio.MasterVolumeLinear = value;
			SettingsManager.Current.Audio.Apply();
			SettingsManager.SaveSettings();
		});
		MusicVolumeCarousel.SetValues(0f, 100f, 1f, "F0", "%");
		MusicVolumeCarousel.SetCurrentValue(SettingsManager.Current.Audio.MusicVolumeLinear);
		MusicVolumeCarousel.SetDefaultValue(AudioSettings.Defaults.MusicVolumeLinear);
		SliderUIControl musicVolumeCarousel = MusicVolumeCarousel;
		musicVolumeCarousel.OnValueChanged = (Action<float>)Delegate.Combine(musicVolumeCarousel.OnValueChanged, (Action<float>)delegate(float value)
		{
			SettingsManager.Current.Audio.MusicVolumeLinear = value;
			SettingsManager.Current.Audio.Apply();
			SettingsManager.SaveSettings();
		});
		EnvironmentVolumeCarousel.SetValues(0f, 100f, 1f, "F0", "%");
		EnvironmentVolumeCarousel.SetCurrentValue(SettingsManager.Current.Audio.EnvironmentVolumeLinear);
		EnvironmentVolumeCarousel.SetDefaultValue(AudioSettings.Defaults.EnvironmentVolumeLinear);
		SliderUIControl environmentVolumeCarousel = EnvironmentVolumeCarousel;
		environmentVolumeCarousel.OnValueChanged = (Action<float>)Delegate.Combine(environmentVolumeCarousel.OnValueChanged, (Action<float>)delegate(float value)
		{
			SettingsManager.Current.Audio.EnvironmentVolumeLinear = value;
			SettingsManager.Current.Audio.Apply();
			SettingsManager.SaveSettings();
		});
		VoiceVolumeCarousel.SetValues(0f, 100f, 1f, "F0", "%");
		VoiceVolumeCarousel.SetCurrentValue(SettingsManager.Current.Audio.VoiceVolumeLinear);
		VoiceVolumeCarousel.SetDefaultValue(AudioSettings.Defaults.VoiceVolumeLinear);
		SliderUIControl voiceVolumeCarousel = VoiceVolumeCarousel;
		voiceVolumeCarousel.OnValueChanged = (Action<float>)Delegate.Combine(voiceVolumeCarousel.OnValueChanged, (Action<float>)delegate(float value)
		{
			SettingsManager.Current.Audio.VoiceVolumeLinear = value;
			SettingsManager.Current.Audio.Apply();
			SettingsManager.SaveSettings();
		});
		EffectsVolumeCarousel.SetValues(0f, 100f, 1f, "F0", "%");
		EffectsVolumeCarousel.SetCurrentValue(SettingsManager.Current.Audio.EffectsVolumeLinear);
		EffectsVolumeCarousel.SetDefaultValue(AudioSettings.Defaults.EffectsVolumeLinear);
		SliderUIControl effectsVolumeCarousel = EffectsVolumeCarousel;
		effectsVolumeCarousel.OnValueChanged = (Action<float>)Delegate.Combine(effectsVolumeCarousel.OnValueChanged, (Action<float>)delegate(float value)
		{
			SettingsManager.Current.Audio.EffectsVolumeLinear = value;
			SettingsManager.Current.Audio.Apply();
			SettingsManager.SaveSettings();
		});
		UiVolumeCarousel.SetValues(0f, 100f, 1f, "F0", "%");
		UiVolumeCarousel.SetCurrentValue(SettingsManager.Current.Audio.UiVolumeLinear);
		UiVolumeCarousel.SetDefaultValue(AudioSettings.Defaults.UiVolumeLinear);
		SliderUIControl uiVolumeCarousel = UiVolumeCarousel;
		uiVolumeCarousel.OnValueChanged = (Action<float>)Delegate.Combine(uiVolumeCarousel.OnValueChanged, (Action<float>)delegate(float value)
		{
			SettingsManager.Current.Audio.UiVolumeLinear = value;
			SettingsManager.Current.Audio.Apply();
			SettingsManager.SaveSettings();
		});
		VoiceChatEnabledCarousel.SetCurrentValue(SettingsManager.Current.Audio.IsVoiceChatEnabled ? 1 : 0);
		VoiceChatEnabledCarousel.SetDefaultValue(AudioSettings.Defaults.IsVoiceChatEnabled ? 1 : 0);
		CarouselUIControl voiceChatEnabledCarousel = VoiceChatEnabledCarousel;
		voiceChatEnabledCarousel.OnValueChanged = (Action<int>)Delegate.Combine(voiceChatEnabledCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			SettingsManager.Current.Audio.IsVoiceChatEnabled = index == 1;
			SettingsManager.Current.Audio.ApplyVoiceChatEnabledSettings();
			SettingsManager.SaveSettings();
		});
		DenoiserCarousel.SetCurrentValue(SettingsManager.Current.Audio.IsDenoiserEnabled ? 1 : 0);
		DenoiserCarousel.SetDefaultValue(AudioSettings.Defaults.IsDenoiserEnabled ? 1 : 0);
		CarouselUIControl denoiserCarousel = DenoiserCarousel;
		denoiserCarousel.OnValueChanged = (Action<int>)Delegate.Combine(denoiserCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			SettingsManager.Current.Audio.IsDenoiserEnabled = index == 1;
			SettingsManager.Current.Audio.ApplyDenoiserSettings();
			SettingsManager.SaveSettings();
		});
		PushToTalkCarousel.SetCurrentValue((int)SettingsManager.Current.Audio.VoiceActivationMode);
		PushToTalkCarousel.SetDefaultValue((int)AudioSettings.Defaults.VoiceActivationMode);
		CarouselUIControl pushToTalkCarousel = PushToTalkCarousel;
		pushToTalkCarousel.OnValueChanged = (Action<int>)Delegate.Combine(pushToTalkCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			SettingsManager.Current.Audio.VoiceActivationMode = (NetworkVoiceActivationMode)index;
			SettingsManager.SaveSettings(0f);
		});
		EosDeviceCarousel.ShowChangedRect = false;
		CarouselUIControl eosDeviceCarousel = EosDeviceCarousel;
		eosDeviceCarousel.OnValueChanged = (Action<int>)Delegate.Combine(eosDeviceCarousel.OnValueChanged, (Action<int>)delegate(int value)
		{
			if (value >= 0 && value < _eosDeviceNames.Count)
			{
				SettingsManager.Current.Audio.VoiceDeviceName = _eosDeviceNames[value];
				SettingsManager.Current.Audio.ApplyVoiceChatDeviceSettings();
				SettingsManager.SaveSettings();
			}
		});
		ButtonUIControl steamVoiceButton = SteamVoiceButton;
		steamVoiceButton.OnButtonPressed = (Action)Delegate.Combine(steamVoiceButton.OnButtonPressed, new Action(OnSteamVoiceSettingsButtonPressed));
	}

	public override void OnViewDidAppear()
	{
		base.OnViewDidAppear();
		UpdateOutputDevices();
		UpdateVoiceTypeControlsVisibility();
		SettingsManager.Current.Audio.UpdateVolumeLevels();
		MasterVolumeCarousel.SetCurrentValue(SettingsManager.Current.Audio.MasterVolumeLinear);
		MusicVolumeCarousel.SetCurrentValue(SettingsManager.Current.Audio.MusicVolumeLinear);
		EnvironmentVolumeCarousel.SetCurrentValue(SettingsManager.Current.Audio.EnvironmentVolumeLinear);
		VoiceVolumeCarousel.SetCurrentValue(SettingsManager.Current.Audio.VoiceVolumeLinear);
		EffectsVolumeCarousel.SetCurrentValue(SettingsManager.Current.Audio.EffectsVolumeLinear);
		UiVolumeCarousel.SetCurrentValue(SettingsManager.Current.Audio.UiVolumeLinear);
	}

	public override void OnUIUpdate(double delta)
	{
		base.OnUIUpdate(delta);
		OutputDeviceCarousel.OnUIUpdate(delta);
		MasterVolumeCarousel.OnUIUpdate(delta);
		MusicVolumeCarousel.OnUIUpdate(delta);
		EnvironmentVolumeCarousel.OnUIUpdate(delta);
		VoiceVolumeCarousel.OnUIUpdate(delta);
		EffectsVolumeCarousel.OnUIUpdate(delta);
		UiVolumeCarousel.OnUIUpdate(delta);
		VoiceChatEnabledCarousel.OnUIUpdate(delta);
		PushToTalkCarousel.OnUIUpdate(delta);
		DenoiserCarousel.OnUIUpdate(delta);
		EosDeviceCarousel.OnUIUpdate(delta);
		SteamVoiceButton.OnUIUpdate(delta);
	}

	protected override void UpdateText()
	{
		OutputDeviceCarousel.Title.Text = string.Empty;
		MasterVolumeCarousel.Title.Text = Localization.MasterVolumeText;
		MusicVolumeCarousel.Title.Text = Localization.MusicVolumeText;
		EnvironmentVolumeCarousel.Title.Text = Localization.EnvironmentVolumeText;
		VoiceVolumeCarousel.Title.Text = Localization.VoiceVolumeText;
		EffectsVolumeCarousel.Title.Text = Localization.EffectsVolumeText;
		UiVolumeCarousel.Title.Text = Localization.UiVolumeText;
		VoiceChatEnabledCarousel.Title.Text = Localization.NetworkVoiceChatEnabledText;
		VoiceChatEnabledCarousel.SetValues(new Array<string>
		{
			Localization.DisabledText,
			Localization.EnabledText
		});
		PushToTalkCarousel.Title.Text = Localization.VoiceTypeText;
		PushToTalkCarousel.SetValues(new Array<string>
		{
			Localization.VoiceMicOpenText,
			Localization.PushToTalkText,
			Localization.PushToTalkMute
		});
		DenoiserCarousel.Title.Text = Localization.NoiseReductionText;
		DenoiserCarousel.SetValues(new Array<string>
		{
			Localization.DisabledText,
			Localization.EnabledText
		});
		EosDeviceCarousel.Title.Text = string.Empty;
		SteamVoiceButton.Title.Text = Localization.VoiceSettingsText;
		SteamVoiceButton.Button.Text = Localization.OpenSteamVoiceSettingsText;
	}

	private void OnSteamVoiceSettingsButtonPressed()
	{
		if (SteamVoiceSettingsHelper.Instance.IsValid())
		{
			SteamVoiceSettingsHelper.Instance.OpenSteamVoiceSettings();
		}
	}

	private void UpdateEosDevices()
	{
		if (!EosManager.IsInitialized || !EosManager.IsLoggedIn)
		{
			return;
		}
		EosRtcManager.UpdateInputDevices(delegate(List<EosNetworkVoiceDevice> devices)
		{
			_eosDeviceNames.Clear();
			if (devices.Count > 0)
			{
				foreach (EosNetworkVoiceDevice current in devices)
				{
					_eosDeviceNames.Add(current.DeviceName);
				}
				EosDeviceCarousel.SetValues(_eosDeviceNames);
				EosDeviceCarousel.SetCurrentValue(GetCurrentDeviceIndex(devices), sendNotification: false);
			}
		});
	}

	private int GetCurrentDeviceIndex(List<EosNetworkVoiceDevice> devices)
	{
		for (int i = 0; i < devices.Count; i++)
		{
			if (devices[i].DeviceName == SettingsManager.Current.Audio.VoiceDeviceName)
			{
				return i;
			}
		}
		return 0;
	}

	private void UpdateOutputDevices()
	{
		_devices = AudioServer.GetOutputDeviceList();
		OutputDeviceCarousel.SetValuesArray(_devices);
	}

	private int GetOutputDeviceIndex(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return 0;
		}
		for (int i = 0; i < _devices.Length; i++)
		{
			if (_devices[i].Equals(name))
			{
				return i;
			}
		}
		return 0;
	}

	private void UpdateVoiceTypeControlsVisibility()
	{
		try
		{
			if (PauseMenuUIViewController.Instance.IsValid())
			{
				SteamVoiceButton.Visible = Network.LobbyBackendType == NetworkBackendType.Native;
				EosDeviceCarousel.Visible = !Game.IsRunningOnDesktop || Network.LobbyBackendType == NetworkBackendType.Eos;
			}
			else
			{
				SteamVoiceButton.Visible = false;
				EosDeviceCarousel.Visible = false;
			}
			bool visible = SteamVoiceButton.Visible;
			bool isEosCarouselVisible = EosDeviceCarousel.Visible;
			if (visible)
			{
				MasterVolumeCarousel.FocusNeighborTop = SteamVoiceButton.GetPath();
				PushToTalkCarousel.FocusNeighborBottom = null;
			}
			else if (isEosCarouselVisible)
			{
				MasterVolumeCarousel.FocusNeighborTop = EosDeviceCarousel.GetPath();
				PushToTalkCarousel.FocusNeighborBottom = null;
			}
			else
			{
				MasterVolumeCarousel.FocusNeighborTop = PushToTalkCarousel.GetPath();
				PushToTalkCarousel.FocusNeighborBottom = MasterVolumeCarousel.GetPath();
			}
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
	}
}
