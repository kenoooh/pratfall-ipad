using System;
using Godot;

public class AudioSettings
{
	private const string DefaultAudioOutputDeviceName = "Default";

	private static readonly AudioSettings _defaults = new AudioSettings();

	private int _masterAudioIndex = -1;

	private int _musicAudioIndex = -1;

	private int _environmentAudioIndex = -1;

	private int _voiceAudioIndex = -1;

	private int _effectsAudioIndex = -1;

	private int _uiAudioIndex = -1;

	public static AudioSettings Defaults => _defaults;

	[Export(PropertyHint.None, "")]
	public string OutputDeviceName { get; set; } = "Default";

	[Export(PropertyHint.None, "")]
	public float MasterVolumeLinear { get; set; } = 100f;

	[Export(PropertyHint.None, "")]
	public float MusicVolumeLinear { get; set; } = 80f;

	[Export(PropertyHint.None, "")]
	public float EnvironmentVolumeLinear { get; set; } = 80f;

	[Export(PropertyHint.None, "")]
	public float VoiceVolumeLinear { get; set; } = 100f;

	[Export(PropertyHint.None, "")]
	public float EffectsVolumeLinear { get; set; } = 80f;

	[Export(PropertyHint.None, "")]
	public float UiVolumeLinear { get; set; } = 100f;

	[Export(PropertyHint.None, "")]
	public bool IsVoiceChatEnabled { get; set; } = true;

	[Export(PropertyHint.None, "")]
	public bool IsDenoiserEnabled { get; set; } = true;

	[Export(PropertyHint.None, "")]
	public NetworkVoiceActivationMode VoiceActivationMode { get; set; }

	[Export(PropertyHint.None, "")]
	public string VoiceDeviceName { get; set; } = string.Empty;

	public AudioSettings()
	{
		EosManager.OnLoginComplete = (Action<bool>)Delegate.Combine(EosManager.OnLoginComplete, (Action<bool>)delegate
		{
			ApplyVoiceChatDeviceSettings();
		});
	}

	public void Apply(bool isInitialApply = false)
	{
		ApplyOutputDevice(isInitialApply);
		ApplyAudioVolume();
		ApplyVoiceChatEnabledSettings();
		ApplyDenoiserSettings();
	}

	public void ApplyOutputDevice(bool isInitialApply = false)
	{
		if (string.IsNullOrEmpty(OutputDeviceName))
		{
			OutputDeviceName = AudioServer.GetOutputDevice();
		}
		if (!isInitialApply || !(OutputDeviceName == "Default"))
		{
			AudioServer.SetOutputDevice(OutputDeviceName);
		}
	}

	public void ApplyAudioVolume()
	{
		if (_masterAudioIndex == -1)
		{
			_masterAudioIndex = AudioServer.GetBusIndex(Constants.MasterAudioChannelName);
		}
		if (_musicAudioIndex == -1)
		{
			_musicAudioIndex = AudioServer.GetBusIndex(Constants.MusicAudioChannelName);
		}
		if (_environmentAudioIndex == -1)
		{
			_environmentAudioIndex = AudioServer.GetBusIndex(Constants.EnvironmentAudioChannelName);
		}
		if (_voiceAudioIndex == -1)
		{
			_voiceAudioIndex = AudioServer.GetBusIndex(Constants.VoiceAudioChannelName);
		}
		if (_effectsAudioIndex == -1)
		{
			_effectsAudioIndex = AudioServer.GetBusIndex(Constants.EffectsAudioChannelName);
		}
		if (_uiAudioIndex == -1)
		{
			_uiAudioIndex = AudioServer.GetBusIndex(Constants.UiAudioChannelName);
		}
		SetVolume(_masterAudioIndex, MasterVolumeLinear);
		SetVolume(_musicAudioIndex, MusicVolumeLinear);
		SetVolume(_environmentAudioIndex, EnvironmentVolumeLinear);
		SetVolume(_voiceAudioIndex, VoiceVolumeLinear);
		SetVolume(_effectsAudioIndex, EffectsVolumeLinear);
		SetVolume(_uiAudioIndex, UiVolumeLinear);
	}

	public void ApplyVoiceChatEnabledSettings()
	{
		Network.SetVoiceChatEnabled(IsVoiceChatEnabled);
	}

	public void ApplyDenoiserSettings()
	{
		NetworkEosVoiceRecorder.EnableDenoiser = IsDenoiserEnabled;
	}

	public void ApplyVoiceChatDeviceSettings()
	{
		if (EosManager.IsLocalUserValid)
		{
			string deviceId = EosRtcManager.GetDeviceIdFromName(VoiceDeviceName);
			if (!string.IsNullOrEmpty(deviceId))
			{
				EosRtcManager.SetInputDevice(deviceId);
			}
		}
	}

	private void SetVolume(int index, float volume)
	{
		if (volume > 0f)
		{
			AudioServer.SetBusMute(index, enable: false);
			AudioServer.SetBusVolumeLinear(index, Mathf.Clamp(volume * 0.01f, 0f, 1f));
		}
		else
		{
			AudioServer.SetBusMute(index, enable: true);
		}
	}

	public void UpdateVolumeLevels()
	{
		if (AudioServer.IsBusMute(_masterAudioIndex))
		{
			MasterVolumeLinear = 0f;
		}
		if (AudioServer.IsBusMute(_musicAudioIndex))
		{
			MusicVolumeLinear = 0f;
		}
		if (AudioServer.IsBusMute(_environmentAudioIndex))
		{
			EnvironmentVolumeLinear = 0f;
		}
		if (AudioServer.IsBusMute(_voiceAudioIndex))
		{
			VoiceVolumeLinear = 0f;
		}
		if (AudioServer.IsBusMute(_effectsAudioIndex))
		{
			EffectsVolumeLinear = 0f;
		}
		if (AudioServer.IsBusMute(_uiAudioIndex))
		{
			UiVolumeLinear = 0f;
		}
	}
}
