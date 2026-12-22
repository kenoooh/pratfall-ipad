#define QH_CRASH_REPORTER_ENABLED
#define INCLUDE_LOGGING
using System;
using System.Collections.Generic;
using Godot;

public class NetworkVoiceManager
{
	public const int MinPackageSize = 1;

	private const int MaxExpectedBytes = 10240;

	public Action OnVoiceParticipantStatusChanged;

	private static NetworkSteamVoiceRecorder _steamRecorder;

	private static NetworkEosVoiceRecorder _eosRecorder;

	private readonly List<INetworkVoicePlayer> _voicePlayers = new List<INetworkVoicePlayer>(8);

	private readonly Dictionary<byte, INetworkVoicePlayer> _voicePlayerDict = new Dictionary<byte, INetworkVoicePlayer>(8);

	private readonly Dictionary<string, NetworkVoiceMuteReason> _muteReasons = new Dictionary<string, NetworkVoiceMuteReason>();

	private NetworkVoiceMuteReason _localMuteReasons;

	private NetworkVoiceMuteReason _allMuteReasons;

	private INetworkVoicePlayer _localVoicePlayer;

	private bool _isRecording;

	private bool _isCheckingIfCommunicationIsAllowed;

	public static StringName PushToTalkAction { get; set; } = new StringName("push_to_talk");

	public NetworkVoiceSourceType SourceType { get; private set; }

	public NetworkVoiceRecorderBase Recorder { get; private set; }

	public NetworkVoiceActivationMode VoiceActivationMode { get; private set; }

	public bool EnableLocalVoicePlayerComponentUpdate { get; set; }

	private NetworkVoiceMuteReason LocalMuteReasons => _localMuteReasons | _allMuteReasons;

	public NetworkVoiceManager()
	{
		try
		{
			_steamRecorder = new NetworkSteamVoiceRecorder();
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
#if !ANDROID && !IOS
		try
		{
			_eosRecorder = new NetworkEosVoiceRecorder();
		}
		catch (Exception exception2)
		{
			CrashReporter.CaptureException(exception2);
		}
#endif
	}

	public void Cleanup()
	{
		StopRecording();
		_voicePlayers.Clear();
		_voicePlayerDict.Clear();
		_muteReasons.Clear();
		_localMuteReasons = NetworkVoiceMuteReason.None;
	}

	public void RegisterVoicePlayer(INetworkVoicePlayer playerComponent)
	{
		byte ownerIndex = playerComponent.GetOwnerIndex();
		_voicePlayers.Add(playerComponent);
		_voicePlayerDict[ownerIndex] = playerComponent;
		NetworkLobbyMember member = Network.LobbyManager.GetMemberByIndex(ownerIndex);
		if (member != null)
		{
			if (member.IsLocal)
			{
				_localVoicePlayer = playerComponent;
			}
			else
			{
				ApplyMute(member);
			}
			if (!member.IsLocal && Network.LobbyBackendType == NetworkBackendType.Eos)
			{
				Game.Platform.IsMultiplayerVoiceCommunicationAllowed(member.User, delegate(bool isAllowed)
				{
					EosManager.SetRtcUserBlocked(member.EosUserId, !isAllowed);
				});
			}
		}
		playerComponent.SetEnabled(_isRecording);
	}

	public void UnregisterVoicePlayer(INetworkVoicePlayer playerComponent)
	{
		_voicePlayers.Remove(playerComponent);
		_voicePlayerDict.Remove(playerComponent.GetOwnerIndex());
		if (_localVoicePlayer == playerComponent)
		{
			_localVoicePlayer = null;
		}
	}

	public void NetworkUpdate(double delta)
	{
		ReadLocalVoiceData();
	}

	public void Update(double delta)
	{
		Recorder?.Update(delta);
	}

	public void FixedUpdate(double delta)
	{
		Recorder?.FixedUpdate(delta);
	}

	public void SetVoiceSourceType(NetworkVoiceSourceType sourceType)
	{
		if (SourceType != sourceType || Recorder == null)
		{
			SourceType = sourceType;
			StopRecording();
			switch (SourceType)
			{
			case NetworkVoiceSourceType.Steam:
				Recorder = _steamRecorder;
				break;
			case NetworkVoiceSourceType.Eos:
				Recorder = _eosRecorder;
				break;
			default:
				Recorder = null;
				break;
			}
		}
	}

	private void StartRecording()
	{
		if (_isRecording || _isCheckingIfCommunicationIsAllowed || !Network.IsVoiceChatEnabled)
		{
			return;
		}
		_isCheckingIfCommunicationIsAllowed = true;
		Game.Platform.IsMultiplayerCommunicationAllowed(delegate(bool isAllowed)
		{
			_isCheckingIfCommunicationIsAllowed = false;
			if (Recorder == null)
			{
				if (isAllowed)
				{
					Game.Platform.EndMultiplayerCommunication();
				}
			}
			else if (!isAllowed)
			{
				Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.CommunicationBlocked));
			}
			else
			{
				_isRecording = true;
				Recorder?.StartRecording();
				SetAllVoicePlayerEnabled(enabled: true);
				Recorder?.SetVoiceActivationMode(VoiceActivationMode);
				ReapplyMutes(includeUnmuted: true);
			}
		});
	}

	public void StopRecording()
	{
		if (_isRecording)
		{
			_isRecording = false;
			Recorder?.StopRecording();
			Recorder?.ResetData();
			Recorder = null;
			SetAllVoicePlayerEnabled(enabled: false);
			Game.Platform.EndMultiplayerCommunication();
		}
	}

	private void SetAllVoicePlayerEnabled(bool enabled)
	{
		foreach (INetworkVoicePlayer player in _voicePlayers)
		{
			if (GodotObject.IsInstanceValid((GodotObject)player))
			{
				player.SetEnabled(enabled);
			}
		}
	}

	public bool GetVoicePlayer(byte playerId, out INetworkVoicePlayer voicePlayer)
	{
		if (_voicePlayerDict.TryGetValue(playerId, out voicePlayer))
		{
			return GodotObject.IsInstanceValid((GodotObject)voicePlayer);
		}
		return false;
	}

	public bool GetLocalVoicePlayer(out INetworkVoicePlayer voicePlayer)
	{
		try
		{
			if (GodotObject.IsInstanceValid((GodotObject)_localVoicePlayer))
			{
				voicePlayer = _localVoicePlayer;
				return true;
			}
			if (Network.LobbyManager.LocalLobbyMember != null && GetVoicePlayer(Network.LobbyManager.LocalLobbyMember.Index, out voicePlayer))
			{
				_localVoicePlayer = voicePlayer;
				return true;
			}
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
		voicePlayer = null;
		return false;
	}

	public List<INetworkVoicePlayer> GetAllVoicePlayer()
	{
		return _voicePlayers;
	}

	public void SetVoiceActivationMode(NetworkVoiceActivationMode mode)
	{
		if (VoiceActivationMode != mode)
		{
			VoiceActivationMode = mode;
			Recorder?.SetVoiceActivationMode(mode);
		}
	}

	public void Mute(bool mute, NetworkVoiceMuteReason reason)
	{
		bool wasMuted = LocalMuteReasons != NetworkVoiceMuteReason.None;
		_localMuteReasons = SetReason(_localMuteReasons, reason, mute);
		bool isMuted = LocalMuteReasons != NetworkVoiceMuteReason.None;
		if (_isRecording && wasMuted != isMuted)
		{
			Recorder?.Mute(isMuted);
		}
	}

	public void MuteAll(bool mute, NetworkVoiceMuteReason reason)
	{
		NetworkVoiceMuteReason updated = SetReason(_allMuteReasons, reason, mute);
		if (updated != _allMuteReasons)
		{
			_allMuteReasons = updated;
			Log.Always($"[NetworkVoiceManager] Voice chat muted for everyone: {_allMuteReasons}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\voice\\NetworkVoiceManager.cs", 303);
			ReapplyMutes(includeUnmuted: true);
		}
	}

	public void Mute(bool mute, NetworkVoiceMuteReason reason, NetworkLobbyMember member)
	{
		if (member == null)
		{
			return;
		}
		if (member.IsLocal)
		{
			Mute(mute, reason);
			return;
		}
		string key = GetMuteKey(member);
		_muteReasons.TryGetValue(key, out var current);
		NetworkVoiceMuteReason updated = SetReason(current, reason, mute);
		if (updated == NetworkVoiceMuteReason.None)
		{
			_muteReasons.Remove(key);
		}
		else
		{
			_muteReasons[key] = updated;
		}
		bool num = current != NetworkVoiceMuteReason.None;
		bool isMuted = updated != NetworkVoiceMuteReason.None;
		if (num != isMuted)
		{
			ApplyMute(member);
		}
	}

	public bool IsMuted()
	{
		if (_isRecording)
		{
			return LocalMuteReasons != NetworkVoiceMuteReason.None;
		}
		return false;
	}

	public bool IsMuted(NetworkLobbyMember member)
	{
		return GetMuteReasons(member) != NetworkVoiceMuteReason.None;
	}

	public bool IsMuted(NetworkLobbyMember member, NetworkVoiceMuteReason reason)
	{
		return (GetMuteReasons(member) & reason) != 0;
	}

	public NetworkVoiceMuteReason GetMuteReasons(NetworkLobbyMember member)
	{
		if (member == null)
		{
			return NetworkVoiceMuteReason.None;
		}
		if (member.IsLocal)
		{
			return LocalMuteReasons;
		}
		if (!_muteReasons.TryGetValue(GetMuteKey(member), out var reasons))
		{
			return _allMuteReasons;
		}
		return reasons | _allMuteReasons;
	}

	public void ReapplyMutes(bool includeUnmuted = false)
	{
		if (!_isRecording || Recorder == null)
		{
			return;
		}
		Recorder.Mute(LocalMuteReasons != NetworkVoiceMuteReason.None);
		foreach (NetworkLobbyMember member in Network.LobbyManager.LobbyMembers)
		{
			if (!(member == null) && !member.IsLocal && (includeUnmuted || IsMuted(member)))
			{
				ApplyMute(member);
			}
		}
	}

	private void ApplyMute(NetworkLobbyMember member)
	{
		if (_isRecording && Recorder != null)
		{
			Recorder.Mute(IsMuted(member), member);
		}
	}

	private static NetworkVoiceMuteReason SetReason(NetworkVoiceMuteReason current, NetworkVoiceMuteReason reason, bool set)
	{
		if (!set)
		{
			return current & (current ^ reason);
		}
		return current | reason;
	}

	private static string GetMuteKey(NetworkLobbyMember member)
	{
		string id = member.GetLobbyMemberId();
		if (!string.IsNullOrEmpty(id))
		{
			return id;
		}
		return $"index:{member.Index}";
	}

	public bool IsSpeaking()
	{
		if (_isRecording && Recorder != null)
		{
			return Recorder.IsSpeaking();
		}
		return false;
	}

	public bool IsSpeaking(NetworkLobbyMember member)
	{
		if (_isRecording && Recorder != null)
		{
			return Recorder.IsSpeaking(member);
		}
		return false;
	}

	public static bool IsPushToTalkButtonPressed()
	{
		return Input.IsActionPressed(PushToTalkAction);
	}

	private void ReadLocalVoiceData()
	{
		if (Recorder == null)
		{
			return;
		}
		StartRecording();
		if (!_isRecording || !Recorder.IsManuallyRecordingData())
		{
			return;
		}
		ReadOnlyMemory<byte> data = Recorder.GetData();
		if (data.Length > 1)
		{
			if (EnableLocalVoicePlayerComponentUpdate && GetLocalVoicePlayer(out var voicePlayerComponent))
			{
				uint sampleRate = GetSampleRate(SourceType);
				voicePlayerComponent.ProcessData(Decompress(Network.LobbyManager.LocalLobbyMember.Index, SourceType, data), outputToSpeaker: false, sampleRate, applyGain: true);
			}
			if (Network.ConnectionManager.ValidConnectionCount > 0)
			{
				VoiceDataNetworkMessage voiceDataMessage = new VoiceDataNetworkMessage
				{
					SpeakerIndex = Network.LobbyManager.LocalLobbyMember.Index,
					Data = data
				};
				if (data.Length > 10240)
				{
					Log.Error($"Compressed packet unexpectedly large:\n{data.Length} bytes", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\voice\\NetworkVoiceManager.cs", 444);
				}
				Network.MessageManager.SendMessageToMember(voiceDataMessage, NetworkMessageSendOption.Unreliable);
			}
		}
		Recorder.ResetData();
	}

	public void ProcessVoiceDataMessage(VoiceDataNetworkMessage message)
	{
		if (Recorder != null && _isRecording && GetVoicePlayer(message.SpeakerIndex, out var voicePlayerComponent))
		{
			Recorder.ProcessVoiceDataMessage(voicePlayerComponent, message);
		}
	}

	public void TriggerOnVoiceParticipantStatusChanged()
	{
		ReapplyMutes();
		OnVoiceParticipantStatusChanged?.Invoke();
	}

	private static ReadOnlySpan<byte> Decompress(byte speakerIndex, NetworkVoiceSourceType voiceSourceType, ReadOnlyMemory<byte> data)
	{
		if (voiceSourceType == NetworkVoiceSourceType.Steam)
		{
			return _steamRecorder.Decompress(speakerIndex, data);
		}
		return data.Span;
	}

	private static uint GetSampleRate(NetworkVoiceSourceType sourceType)
	{
		if (sourceType == NetworkVoiceSourceType.Steam)
		{
			return NetworkSteamVoiceRecorder.GetSampleRate();
		}
		return 0u;
	}
}
