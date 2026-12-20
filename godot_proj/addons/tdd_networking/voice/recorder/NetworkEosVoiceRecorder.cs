#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Collections.Concurrent;
using Epic.OnlineServices;
using Godot;

public class NetworkEosVoiceRecorder : NetworkVoiceRecorderBase
{
	private static bool _enableDenoiser;

	private static bool _isRecording;

	private static ulong _userUpdateNotificationId;

	private static ulong _voiceParticipantStatusChanged;

	private static ulong _beforeSendNotificationId;

	private static ulong _renderNotificationId;

	private static bool _isLocalPlayerSpeaking;

	private static readonly ConcurrentDictionary<ProductUserId, NetworkVoiceBuffer> VoiceBuffer = new ConcurrentDictionary<ProductUserId, NetworkVoiceBuffer>();

	private static readonly ConcurrentDictionary<ProductUserId, bool> IsPlayerSpeaking = new ConcurrentDictionary<ProductUserId, bool>();

	private static JobHandle _registerJobHandle;

	public static bool EnableDenoiser
	{
		get
		{
			return _enableDenoiser;
		}
		set
		{
			_enableDenoiser = value;
			UpdateSendProcessor();
		}
	}

	public static NetworkVoiceDenoiser Denoiser { get; private set; }

	public NetworkEosVoiceRecorder()
	{
		if (Denoiser == null)
		{
			try
			{
				Denoiser = new NetworkVoiceDenoiser();
			}
			catch (Exception exception)
			{
				CrashReporter.CaptureException(exception);
			}
			UpdateSendProcessor();
		}
	}

	public override bool IsManuallyRecordingData()
	{
		return false;
	}

	public override void StartRecording()
	{
		_isRecording = true;
		RegisterCallback();
	}

	public override void StopRecording()
	{
		_isRecording = false;
		UnregisterCallback();
		_isLocalPlayerSpeaking = false;
		VoiceBuffer.Clear();
		IsPlayerSpeaking.Clear();
	}

	public override void FixedUpdate(double delta)
	{
		base.FixedUpdate(delta);
		if (Network.LobbyManager == null)
		{
			return;
		}
		foreach (NetworkLobbyMember member in Network.LobbyManager.LobbyMembers)
		{
			if (member == null || member.IsUserEosIdNull() || !VoiceBuffer.TryGetValue(member.EosUserId, out var buffer))
			{
				continue;
			}
			NetworkVoiceData voiceData;
			while (buffer.TryPeek(out voiceData))
			{
				try
				{
					if (Network.VoiceManager.GetVoicePlayer(member.Index, out var voicePlayerComponent))
					{
						ReadOnlySpan<byte> data = new ReadOnlySpan<byte>(voiceData.Data, 0, voiceData.Length);
						voicePlayerComponent.ProcessData(data, voiceData.OutputToSpeaker, voiceData.SampleRate, applyGain: false);
					}
				}
				finally
				{
					buffer.Release();
				}
			}
		}
	}

	public static void RegisterCallback()
	{
		if (!EosManager.Config.IsRtcEnabled)
		{
			return;
		}
		Utf8String roomName = EosLobbyManager.GetRtcRoomName(EosLobbyManager.LobbyId, logError: false);
		if (roomName == null)
		{
			QueueRegisterCallback();
			return;
		}
		bool changed = false;
		if (_userUpdateNotificationId == 0L)
		{
			_userUpdateNotificationId = EosManager.RegisterAddNotifyParticipantUpdated(delegate((ProductUserId Participant, bool IsSpeaking, bool IsEnabled) data)
			{
				if (!(Network.LobbyManager.LocalLobbyMember == null))
				{
					if (data.Participant == Network.LobbyManager.LocalLobbyMember.EosUserId)
					{
						_isLocalPlayerSpeaking = data.IsSpeaking;
					}
					else
					{
						IsPlayerSpeaking[data.Participant] = data.IsSpeaking;
					}
				}
			});
			if (_userUpdateNotificationId != 0L)
			{
				changed = true;
			}
			else
			{
				QueueRegisterCallback();
			}
		}
		if (_voiceParticipantStatusChanged == 0L)
		{
			_voiceParticipantStatusChanged = EosManager.RegisterAddNotifyParticipantStatusChanged(delegate
			{
				Network.VoiceManager.TriggerOnVoiceParticipantStatusChanged();
			});
			if (_voiceParticipantStatusChanged != 0L)
			{
				changed = true;
			}
			else
			{
				QueueRegisterCallback();
			}
		}
		if (_beforeSendNotificationId == 0L)
		{
			_beforeSendNotificationId = EosManager.RegisterAddNotifyAudioBeforeSend(delegate((short[] Frames, uint SampleRate) data)
			{
				if (_isRecording && Network.VoiceManager.EnableLocalVoicePlayerComponentUpdate)
				{
					WriteSamplesToVoicePlayer(EosManager.LocalUser, data.SampleRate, data.Frames, isLocalPlayer: true, outputToSpeaker: false);
				}
			});
			if (_beforeSendNotificationId != 0L)
			{
				changed = true;
			}
			else
			{
				QueueRegisterCallback();
			}
		}
		if (_renderNotificationId == 0L)
		{
			_renderNotificationId = EosManager.RegisterAudioBeforeRenderNotify(delegate(ProductUserId participant, uint sampleRate, short[] samples)
			{
				if (_isRecording)
				{
					IsPlayerSpeaking.TryGetValue(participant, out var value);
					WriteSamplesToVoicePlayer(participant, sampleRate, samples, isLocalPlayer: false, value);
				}
			});
			if (_renderNotificationId != 0L)
			{
				changed = true;
			}
			else
			{
				QueueRegisterCallback();
			}
		}
		EosRtcAudioSendFilter.Refresh();
		if (changed)
		{
			Log.Always($"Registered EOS voice callbacks for room {roomName}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\voice\\recorder\\NetworkEosVoiceRecorder.cs", 231);
		}
	}

	public static void UnregisterCallback()
	{
		if (EosManager.Config.IsRtcEnabled)
		{
			Job.Cancel(ref _registerJobHandle);
			bool changed = false;
			if (_userUpdateNotificationId != 0L)
			{
				EosManager.UnregisterAddNotifyParticipantUpdated(_userUpdateNotificationId);
				_userUpdateNotificationId = 0uL;
				changed = true;
			}
			if (_voiceParticipantStatusChanged != 0L)
			{
				EosManager.UnregisterAddNotifyParticipantStatusChanged(_voiceParticipantStatusChanged);
				_voiceParticipantStatusChanged = 0uL;
				changed = true;
			}
			if (_beforeSendNotificationId != 0L)
			{
				EosManager.UnregisterAddNotifyAudioBeforeSend(_beforeSendNotificationId);
				_beforeSendNotificationId = 0uL;
				changed = true;
			}
			if (_renderNotificationId != 0L)
			{
				EosManager.UnregisterAudioBeforeRenderNotify(_renderNotificationId);
				_renderNotificationId = 0uL;
				changed = true;
			}
			EosRtcAudioSendFilter.Unregister();
		}
	}

	private static void QueueRegisterCallback()
	{
		Job.Cancel(ref _registerJobHandle);
		_registerJobHandle = WaitFrameJob.Create(delegate
		{
			RegisterCallback();
		}, 3uL);
	}

	public override bool CanChangeVolume()
	{
		return true;
	}

	public override void SetVolume(NetworkLobbyMember member, float volume)
	{
		if (!(member == null) && !(member == Network.LobbyManager.LocalLobbyMember))
		{
			EosManager.UpdateParticipantRtcVolume(member.EosUserId, Mathf.RoundToInt(volume * 50f));
		}
	}

	public override void Mute(bool mute)
	{
		EosManager.SetPlayerRtcAudioEnabled(!mute);
	}

	public override void Mute(bool mute, NetworkLobbyMember member)
	{
		EosManager.SetPlayerRtcAudioEnabled(!mute, member.EosUserId);
	}

	public override bool IsSpeaking()
	{
		return _isLocalPlayerSpeaking;
	}

	public override bool IsSpeaking(NetworkLobbyMember member)
	{
		bool isSpeaking;
		return IsPlayerSpeaking.TryGetValue(member.EosUserId, out isSpeaking) & isSpeaking;
	}

	private static void WriteSamplesToVoicePlayer(ProductUserId participant, uint sampleRate, short[] samples, bool isLocalPlayer, bool outputToSpeaker)
	{
		if (!VoiceBuffer.TryGetValue(participant, out var buffer))
		{
			buffer = VoiceBuffer.GetOrAdd(participant, (ProductUserId _) => new NetworkVoiceBuffer());
		}
		buffer.Write(samples, sampleRate, isLocalPlayer, outputToSpeaker);
	}

	private static void UpdateSendProcessor()
	{
		EosRtcAudioSendFilter.SetProcessor(_enableDenoiser ? Denoiser : null);
		if (_isRecording)
		{
			EosRtcAudioSendFilter.Refresh();
		}
	}
}
