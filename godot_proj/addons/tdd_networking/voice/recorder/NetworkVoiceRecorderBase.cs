using System;

public abstract class NetworkVoiceRecorderBase
{
	private bool _lastPushToTalkButtonPressed;

	public abstract void StartRecording();

	public abstract void StopRecording();

	public abstract void Mute(bool mute);

	public abstract void Mute(bool mute, NetworkLobbyMember member);

	public abstract bool IsSpeaking();

	public abstract bool IsSpeaking(NetworkLobbyMember member);

	public virtual bool CanChangeVolume()
	{
		return false;
	}

	public virtual bool IsManuallyRecordingData()
	{
		return true;
	}

	public virtual void Update(double delta)
	{
	}

	public virtual void FixedUpdate(double delta)
	{
		ProcessVoiceActivationMode();
	}

	public virtual void SetVolume(NetworkLobbyMember member, float volume)
	{
	}

	public virtual ReadOnlyMemory<byte> GetData()
	{
		return ReadOnlyMemory<byte>.Empty;
	}

	public virtual void ResetData()
	{
	}

	public virtual void ProcessVoiceDataMessage(INetworkVoicePlayer player, VoiceDataNetworkMessage message)
	{
	}

	public virtual ReadOnlySpan<byte> Decompress(byte speakerIndex, ReadOnlyMemory<byte> data)
	{
		return data.Span;
	}

	public void SetVoiceActivationMode(NetworkVoiceActivationMode mode)
	{
		switch (mode)
		{
		case NetworkVoiceActivationMode.Open:
		case NetworkVoiceActivationMode.PushToMute:
			Network.VoiceManager.Mute(mute: false, NetworkVoiceMuteReason.PushToTalk);
			break;
		case NetworkVoiceActivationMode.PushToTalk:
			Network.VoiceManager.Mute(mute: true, NetworkVoiceMuteReason.PushToTalk);
			break;
		}
	}

	private void ProcessVoiceActivationMode()
	{
		NetworkVoiceActivationMode mode = Network.VoiceManager.VoiceActivationMode;
		if (mode == NetworkVoiceActivationMode.Open)
		{
			return;
		}
		bool isPressed = NetworkVoiceManager.IsPushToTalkButtonPressed();
		if (isPressed == _lastPushToTalkButtonPressed)
		{
			return;
		}
		if (isPressed)
		{
			if (mode == NetworkVoiceActivationMode.PushToTalk)
			{
				Network.VoiceManager.Mute(mute: false, NetworkVoiceMuteReason.PushToTalk);
			}
			else
			{
				Network.VoiceManager.Mute(mute: true, NetworkVoiceMuteReason.PushToTalk);
			}
		}
		else if (mode == NetworkVoiceActivationMode.PushToTalk)
		{
			Network.VoiceManager.Mute(mute: true, NetworkVoiceMuteReason.PushToTalk);
		}
		else
		{
			Network.VoiceManager.Mute(mute: false, NetworkVoiceMuteReason.PushToTalk);
		}
		_lastPushToTalkButtonPressed = isPressed;
	}
}
