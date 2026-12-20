#define INCLUDE_LOGGING
#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class NetworkVoicePlayerComponent : Node3D, IComponent, INetworkVoicePlayer, ILifecycleHandler
{
	public static float HighPitchValue = 1.4f;

	public static float LowPitchValue = 0.75f;

	private const float VoiceGainMax = 8f;

	private const float SilenceThreshold = 0.01f;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public NetworkComponent NetworkComponent;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D AudioPlayer;

	[Export(PropertyHint.None, "")]
	public AudioListener3D AudioListener;

	[Export(PropertyHint.None, "")]
	public Node3D AudioPlayerParent;

	[ExportGroup("Voice Settings", "")]
	[Export(PropertyHint.None, "")]
	public float InitialVoiceGain = 1.5f;

	[Export(PropertyHint.None, "")]
	public StringName DefaultAudioBusName = new StringName("Voice");

	[ExportGroup("Voice Level", "")]
	[Export(PropertyHint.None, "")]
	public float AttackTimeMs = 10f;

	[Export(PropertyHint.None, "")]
	public float ReleaseTimeMs = 120f;

	[Export(PropertyHint.Range, "-80,0,0.1")]
	public float NoiseFloorDb = -45f;

	[Export(PropertyHint.Range, "0,24,0.1")]
	public float ExtraGainDb = 6f;

	[Export(PropertyHint.None, "")]
	public float MegaphoneMaxDistance = 100f;

	[Export(PropertyHint.None, "")]
	public float MegaphoneUnitSize = 20f;

	[Export(PropertyHint.None, "")]
	public float MegaphoneVolumeDb = 3f;

	[Export(PropertyHint.None, "")]
	public float MegaphoneMaxDb = 3f;

	[Export(PropertyHint.None, "")]
	public StringName AudioBusMegaphone = new StringName("VoiceMegaphone");

	[Export(PropertyHint.None, "")]
	public float VoiceLevelReductionPerSecond = 1.8f;

	public bool Spatial3DEnabled = true;

	private bool _isLocal;

	private byte _ownerIndex;

	private float _voiceVolume;

	private float _lastVoiceVolume;

	private VoiceEffectType _currentEffectType;

	private NetworkVarByte _busIndex;

	private readonly NetworkVarByte _effectType = new NetworkVarByte(0);

	private readonly NetworkVarBool _megaphoneActive = new NetworkVarBool();

	private bool _isEnabled = true;

	private double _passedTime;

	private AudioStreamGeneratorPlayback _playback;

	private static Vector2[] _audioBuffer = new Vector2[4096];

	private static readonly float[] TempBuffer = new float[16384];

	private uint _sampleRate;

	private float _voiceGain;

	private float _envelope;

	private float _attackLerp;

	private float _releaseLerp;

	private JobHandle _voicePitchJob;

	private JobHandle _voiceModifierJob;

	private float _initialAudioMaxDistance;

	private float _initialAudioUnitSize;

	private float _initialAudioVolumeDb;

	private float _initialAudioMaxDb;

	private readonly RealtimePitchShifter _pitchShifter = new RealtimePitchShifter();

	private Vector2 _lastOutputSample = Vector2.Zero;

	private IEntity __internalEntity;

	public bool HasVoiceData => NormalizedVoiceLevel > 1E-06f;

	public float NormalizedVoiceLevel { get; private set; }

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Ready()
	{
		base._Ready();
		_pitchShifter.Pitch = 1f;
		_voiceGain = InitialVoiceGain;
		_initialAudioMaxDistance = AudioPlayer.MaxDistance;
		_initialAudioUnitSize = AudioPlayer.UnitSize;
		_initialAudioVolumeDb = AudioPlayer.VolumeDb;
		_initialAudioMaxDb = AudioPlayer.MaxDb;
		_voiceVolume = _initialAudioVolumeDb;
		_lastVoiceVolume = _voiceVolume;
		_isLocal = NetworkComponent.HasAuthority();
		_ownerIndex = NetworkComponent.OwnerIndex.Value;
		SetupNetwork();
		if (_isLocal)
		{
			SettingsManager.OnSettingsSaved = (Action)Delegate.Combine(SettingsManager.OnSettingsSaved, new Action(UpdatePlayerVoiceRecording));
			UpdatePlayerVoiceRecording();
		}
		else if (AudioListener.IsValid())
		{
			AudioListener.QueueFree();
		}
	}

	public void OnDestroy()
	{
		if (_isLocal)
		{
			SettingsManager.OnSettingsSaved = (Action)Delegate.Remove(SettingsManager.OnSettingsSaved, new Action(UpdatePlayerVoiceRecording));
			ResetPlayerVoiceRecording();
		}
		Network.VoiceManager.UnregisterVoicePlayer(this);
		Job.Cancel(ref _voiceModifierJob);
		Job.Cancel(ref _voicePitchJob);
	}

	private void SetupNetwork()
	{
		Network.VoiceManager.RegisterVoicePlayer(this);
		StringName currentBus = AudioPlayer.Bus;
		_busIndex = new NetworkVarByte((byte)AudioServer.GetBusIndex(currentBus));
		NetworkComponent.RegisterVar(_busIndex);
		_busIndex.OnRemoteValueChanged += delegate
		{
			SetAudioBus(_busIndex.Value, force: true);
		};
		NetworkComponent.RegisterVar(_effectType);
		_effectType.OnRemoteValueChanged += delegate
		{
			SetVoiceEffect((VoiceEffectType)_effectType.Value, force: true);
		};
		NetworkComponent.RegisterVar(_megaphoneActive);
		_megaphoneActive.OnValueChanged += delegate(bool b)
		{
			AudioPlayer.MaxDistance = (b ? MegaphoneMaxDistance : _initialAudioMaxDistance);
			AudioPlayer.UnitSize = (b ? MegaphoneUnitSize : _initialAudioUnitSize);
			_voiceVolume = (b ? MegaphoneVolumeDb : _initialAudioVolumeDb);
			AudioPlayer.MaxDb = (b ? MegaphoneMaxDb : _initialAudioMaxDb);
			Network.VoiceManager.EnableLocalVoicePlayerComponentUpdate = b;
			if (b)
			{
				SetAudioBus(AudioBusMegaphone);
			}
			else
			{
				ResetAudioBus();
			}
		};
	}

	private void UpdatePlayerVoiceRecording()
	{
		if (Network.LobbyManager.IsSupportingMultiplayer())
		{
			Network.VoiceManager.SetVoiceActivationMode(SettingsManager.Current.Audio.VoiceActivationMode);
			NetworkVoiceSourceType voiceSourceType = ((Network.LobbyBackendType == NetworkBackendType.Eos) ? NetworkVoiceSourceType.Eos : NetworkVoiceSourceType.Steam);
			Network.VoiceManager.SetVoiceSourceType(voiceSourceType);
		}
		else
		{
			ResetPlayerVoiceRecording();
		}
	}

	private void ResetPlayerVoiceRecording()
	{
		Network.VoiceManager.StopRecording();
	}

	public override void _Process(double delta)
	{
		if (!Spatial3DEnabled && AudioPlayerParent.IsValid())
		{
			AudioPlayerParent.GlobalPosition = Vector3.Zero;
		}
		if (Entity.NetworkComponent.HasAuthority() && AudioListener.IsValid())
		{
			if (Spatial3DEnabled && AudioListener.IsCurrent())
			{
				AudioListener.ClearCurrent();
			}
			if (!Spatial3DEnabled && !AudioListener.IsCurrent())
			{
				AudioListener.MakeCurrent();
			}
		}
		NormalizedVoiceLevel -= VoiceLevelReductionPerSecond * (float)delta;
		if (NormalizedVoiceLevel < 0f)
		{
			NormalizedVoiceLevel = 0f;
		}
	}

	public byte GetOwnerIndex()
	{
		if (_ownerIndex == 0)
		{
			_ownerIndex = NetworkComponent.OwnerIndex.Value;
		}
		return _ownerIndex;
	}

	public void SetEnabled(bool enabled)
	{
		_isEnabled = enabled;
	}

	public void SetNormalizedVoiceGain(float voiceGain)
	{
		_voiceGain = Mathf.Pow(voiceGain, 2.5f) * InitialVoiceGain;
		_voiceGain = Mathf.Min(_voiceGain, 8f);
	}

	public void SetMegaphoneActive(bool active)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_megaphoneActive.Value = active;
		}
	}

	public void SetAudioPosition(Vector3 pos, bool local, Basis basis)
	{
		if (!pos.IsFinite() || !basis.IsFinite())
		{
			Log.Error($"Invalid audio position for player\n {pos} {local} {basis}", null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\components\\NetworkVoicePlayerComponent.cs", 254);
		}
		else if (Spatial3DEnabled && AudioPlayerParent.IsValid())
		{
			if (local)
			{
				AudioPlayerParent.Position = pos;
				AudioPlayerParent.Basis = basis;
			}
			else
			{
				AudioPlayerParent.GlobalPosition = pos;
				AudioPlayerParent.GlobalBasis = basis;
			}
		}
	}

	public void ClearVoiceBuffer()
	{
		_playback?.ClearBuffer();
	}

	private void UpdateSampleRate(uint sampleRate)
	{
		if (sampleRate != 0 && sampleRate != _sampleRate)
		{
			_sampleRate = sampleRate;
			AudioStreamGenerator generator = new AudioStreamGenerator
			{
				MixRate = _sampleRate,
				MixRateMode = AudioStreamGenerator.AudioStreamGeneratorMixRate.Custom,
				BufferLength = 0.5f
			};
			AudioPlayer.Stream = generator;
			AudioPlayer.Play();
			_playback = (AudioStreamGeneratorPlayback)AudioPlayer.GetStreamPlayback();
			float attackSec = Mathf.Max(AttackTimeMs, 0.1f) / 1000f;
			float releaseSec = Mathf.Max(ReleaseTimeMs, 0.1f) / 1000f;
			_attackLerp = 1f - Mathf.Exp(-1f / (attackSec * (float)_sampleRate));
			_releaseLerp = 1f - Mathf.Exp(-1f / (releaseSec * (float)_sampleRate));
		}
	}

	public void SetVoiceEffect(VoiceEffectType effectType, bool force = false, float duration = -1f)
	{
		if (!(NetworkComponent.HasAuthority() | force) || !AudioPlayer.IsValid())
		{
			return;
		}
		if (duration > 0f)
		{
			Job.Cancel(ref _voicePitchJob);
			_voicePitchJob = WaitJob.Create(delegate
			{
				if (this.IsValid())
				{
					ResetVoiceEffect();
				}
			}, duration);
		}
		_currentEffectType = effectType;
		_effectType.Value = (byte)effectType;
	}

	public void ResetVoiceEffect()
	{
		Job.Cancel(ref _voicePitchJob);
		SetVoiceEffect(VoiceEffectType.Normal);
	}

	private static float GetVoiceEffectPitchValue(VoiceEffectType effectType)
	{
		return effectType switch
		{
			VoiceEffectType.High => HighPitchValue, 
			VoiceEffectType.Low => LowPitchValue, 
			_ => 1f, 
		};
	}

	public void SetAudioBus(StringName busName, bool force = false, float duration = -1f)
	{
		if (!(NetworkComponent.HasAuthority() | force) || !AudioPlayer.IsValid())
		{
			return;
		}
		if (duration > 0f)
		{
			Job.Cancel(ref _voiceModifierJob);
			_voiceModifierJob = WaitJob.Create(delegate
			{
				if (this.IsValid())
				{
					ResetAudioBus();
				}
			}, duration);
		}
		AudioPlayer.SetBus(busName);
		int busIndex = AudioServer.GetBusIndex(busName);
		_busIndex.Value = (byte)busIndex;
	}

	public void SetAudioBus(int busIndex, bool force = false)
	{
		if ((NetworkComponent.HasAuthority() | force) && AudioPlayer.IsValid())
		{
			string busName = AudioServer.GetBusName(busIndex);
			AudioPlayer.SetBus(new StringName(busName));
			_busIndex.Value = (byte)busIndex;
		}
	}

	public void ResetAudioBus()
	{
		Job.Cancel(ref _voiceModifierJob);
		SetAudioBus(DefaultAudioBusName);
	}

	public string GetCurrentAudioBus()
	{
		return AudioPlayer.GetBus();
	}

	public void ProcessData(ReadOnlySpan<byte> data, bool outputToSpeaker, uint sampleRate, bool applyGain)
	{
		try
		{
			NormalizedVoiceLevel = 0f;
			if (!_isEnabled || data.Length == 0)
			{
				return;
			}
			UpdateSampleRate(sampleRate);
			_pitchShifter.Pitch = GetVoiceEffectPitchValue(_currentEffectType);
			_pitchShifter.Gain = (applyGain ? _voiceGain : 1f);
			bool modifyPitch = outputToSpeaker && !_isLocal;
			int sampleCount = _pitchShifter.Process(data, data.Length, TempBuffer, modifyPitch);
			float peak = 0f;
			for (int i = 0; i < sampleCount; i++)
			{
				float abs = Mathf.Abs(TempBuffer[i]);
				if (abs > peak)
				{
					peak = abs;
				}
			}
			if (peak > 0.01f && peak > _envelope)
			{
				float attack = Mathf.Pow(1f - _attackLerp, sampleCount);
				_envelope = Mathf.Lerp(_envelope, peak, 1f - attack);
			}
			else
			{
				float release = Mathf.Pow(1f - _releaseLerp, sampleCount);
				_envelope = Mathf.Lerp(_envelope, 0f, 1f - release);
			}
			if (!_isLocal)
			{
				float volume = (outputToSpeaker ? _voiceVolume : (-80f));
				if (Math.Abs(volume - _lastVoiceVolume) > 0.001f)
				{
					AudioPlayer.VolumeDb = volume;
					_lastVoiceVolume = volume;
				}
				int samplesToPush = _playback.GetFramesAvailable();
				if (samplesToPush > 0)
				{
					int count = Math.Min(samplesToPush, sampleCount);
					if (count > 0)
					{
						if (count > _audioBuffer.Length)
						{
							_audioBuffer = new Vector2[count];
						}
						for (int j = 0; j < count; j++)
						{
							float sample = TempBuffer[j];
							_audioBuffer[j] = new Vector2(sample, sample);
						}
						_playback.PushBuffer(new ReadOnlySpan<Vector2>(_audioBuffer, 0, count));
					}
				}
			}
			float norm = (Mathf.LinearToDb(Mathf.Max(_envelope * Mathf.DbToLinear(ExtraGainDb), 1E-06f)) - NoiseFloorDb) / (0f - NoiseFloorDb);
			NormalizedVoiceLevel = Mathf.Clamp(norm, 0f, 1f);
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.NetworkVoicePlayerComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
