using System;
using System.Collections.Generic;
using System.IO;
using Godot;
#if !IOS && !DISABLE_STEAMWORKS
using Steamworks;
#endif

public class NetworkSteamVoiceRecorder : NetworkVoiceRecorderBase
{
#if !IOS && !DISABLE_STEAMWORKS
	private const double MaxTimeSinceLastSpeakingSelf = 0.5;

	private const ulong MaxTimeSinceLastSpeakingOther = 500uL;

	private const double MinRecordingTime = 0.025;

	private static uint _sampleRate;

	private readonly bool _checkMinRecordingTime = Engine.GetPhysicsTicksPerSecond() >= 40;

	private readonly MemoryStream _compressionStreamIn = new MemoryStream(1024);

	private readonly MemoryStream _compressionStreamOut = new MemoryStream(1024);

	private readonly MemoryStream _voiceStream = new MemoryStream(2048);

	private bool _isRecording;

	private double _lastReadVoiceDataTime;

	private readonly HashSet<byte> _mutedMembers = new HashSet<byte>();

	private double _passedTimeSinceLastSpeak;

	private readonly Dictionary<byte, ulong> _lastSpeakingTimes = new Dictionary<byte, ulong>();

	public override void FixedUpdate(double delta)
	{
		base.FixedUpdate(delta);
		if (!SteamClient.IsValid)
		{
			return;
		}
		if (_checkMinRecordingTime)
		{
			ulong time = Time.GetTicksMsec();
			if ((double)time - _lastReadVoiceDataTime < 0.025)
			{
				return;
			}
			_lastReadVoiceDataTime = time;
		}
		if (SteamUser.ReadVoiceData(_voiceStream) > 0)
		{
			_passedTimeSinceLastSpeak = 0.0;
		}
		else
		{
			_passedTimeSinceLastSpeak += delta;
		}
	}

	public override void Mute(bool mute)
	{
		if (SteamClient.IsValid && _isRecording)
		{
			SteamUser.VoiceRecord = !mute;
		}
	}

	public override void Mute(bool mute, NetworkLobbyMember member)
	{
		if (mute)
		{
			_mutedMembers.Add(member.Index);
		}
		else
		{
			_mutedMembers.Remove(member.Index);
		}
	}

	public override bool IsSpeaking()
	{
		return _passedTimeSinceLastSpeak < 0.5;
	}

	public override bool IsSpeaking(NetworkLobbyMember member)
	{
		if (_lastSpeakingTimes.TryGetValue(member.Index, out var lastSpeakingTime))
		{
			return Time.GetTicksMsec() - lastSpeakingTime < 500;
		}
		return false;
	}

	public override void StartRecording()
	{
		if (SteamClient.IsValid)
		{
			SteamUser.VoiceRecord = true;
			_isRecording = true;
			_passedTimeSinceLastSpeak = 0.0;
			GetSampleRate();
		}
	}

	public override void StopRecording()
	{
		if (SteamClient.IsValid)
		{
			SteamUser.VoiceRecord = false;
			_isRecording = false;
		}
	}

	public override ReadOnlySpan<byte> Decompress(byte speakerIndex, ReadOnlyMemory<byte> data)
	{
		if (!SteamClient.IsValid || data.Length <= 0)
		{
			return data.Span;
		}
		_compressionStreamOut.SetLength(0L);
		_compressionStreamIn.SetLength(0L);
		_compressionStreamIn.Write(data.Span);
		_compressionStreamIn.Position = 0L;
		int length = SteamUser.DecompressVoice(_compressionStreamIn, data.Length, _compressionStreamOut);
		return new ReadOnlySpan<byte>(_compressionStreamOut.GetBuffer(), 0, length);
	}

	public override ReadOnlyMemory<byte> GetData()
	{
		return new ReadOnlyMemory<byte>(_voiceStream.GetBuffer(), 0, (int)_voiceStream.Length);
	}

	public override void ProcessVoiceDataMessage(INetworkVoicePlayer player, VoiceDataNetworkMessage message)
	{
		if (!_mutedMembers.Contains(message.SpeakerIndex))
		{
			ReadOnlySpan<byte> data = Decompress(message.SpeakerIndex, message.Data);
			player.ProcessData(data, outputToSpeaker: true, GetSampleRate(), applyGain: true);
			_lastSpeakingTimes[message.SpeakerIndex] = Time.GetTicksMsec();
		}
	}

	public override void ResetData()
	{
		_voiceStream.SetLength(0L);
	}

	public static uint GetSampleRate(bool force = false)
	{
		if ((_sampleRate != 0 && !force) || !SteamClient.IsValid)
		{
			return _sampleRate;
		}
		_sampleRate = SteamUser.OptimalSampleRate;
		SteamUser.SampleRate = _sampleRate;
		return _sampleRate;
	}
#else
	public override void Mute(bool mute) { }
	public override void Mute(bool mute, NetworkLobbyMember member) { }
	public override bool IsSpeaking() => false;
	public override bool IsSpeaking(NetworkLobbyMember member) => false;
	public override void StartRecording() { }
	public override void StopRecording() { }
	public override ReadOnlySpan<byte> Decompress(byte speakerIndex, ReadOnlyMemory<byte> data) => data.Span;
	public override ReadOnlyMemory<byte> GetData() => ReadOnlyMemory<byte>.Empty;
	public override void ProcessVoiceDataMessage(INetworkVoicePlayer player, VoiceDataNetworkMessage message) { }
	public override void ResetData() { }
	public static uint GetSampleRate(bool force = false) => 0u;
#endif
}
