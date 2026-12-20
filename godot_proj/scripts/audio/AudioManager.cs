#define INCLUDE_LOGGING
using System.Collections.Generic;
using Godot;

public partial class AudioManager : Node
{
	public static AudioManager Instance;

	[Export(PropertyHint.None, "")]
	public PackedScene AudioPlayer3D;

	[Export(PropertyHint.None, "")]
	public PackedScene AudioPlayer;

	[Export(PropertyHint.None, "")]
	public int AudioPlayerCount = 12;

	private readonly AudioManagerPlayOptions _defaultOptions = new AudioManagerPlayOptions();

	private List<AudioStreamPlayer3D> _audioPlayers3D;

	private List<AudioStreamPlayer> _audioPlayers;

	private bool _showDebug;

	private int _effectsAudioIndex = -1;

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
		GenerateAudioPlayers();
	}

	private void GenerateAudioPlayers()
	{
		_audioPlayers3D = new List<AudioStreamPlayer3D>(AudioPlayerCount);
		_audioPlayers = new List<AudioStreamPlayer>(AudioPlayerCount);
		for (int i = 0; i < AudioPlayerCount; i++)
		{
			CreateAudioPlayer3D();
			CreateAudioPlayer();
		}
	}

	public int GetConcurrentAudioPlayers(AudioStream sound)
	{
		int count = 0;
		foreach (AudioStreamPlayer audioPlayer in _audioPlayers)
		{
			if (audioPlayer.IsValid() && audioPlayer.IsPlaying() && audioPlayer.Stream == sound)
			{
				count++;
			}
		}
		foreach (AudioStreamPlayer3D audioPlayer2 in _audioPlayers3D)
		{
			if (audioPlayer2.IsValid() && audioPlayer2.IsPlaying() && audioPlayer2.Stream == sound)
			{
				count++;
			}
		}
		return count;
	}

	public AudioStreamPlayer3D PlaySound(AudioStream sound, Vector3 position)
	{
		return PlaySound(sound, position, _defaultOptions);
	}

	public AudioStreamPlayer3D PlaySound(AudioStream sound, Vector3 position, AudioManagerPlayOptions options)
	{
		AudioStreamPlayer3D audioPlayer = GetAvailableAudioPlayer3D();
		if (!position.IsFinite())
		{
			Log.Error($"Invalid position for sound:\n{position}", null, "C:\\Dev\\pratfall\\Project\\scripts\\audio\\AudioManager.cs", 81);
			return null;
		}
		if (audioPlayer.IsValid())
		{
			audioPlayer.Stream = sound;
			audioPlayer.GlobalPosition = position;
			audioPlayer.UnitSize = options.UnitSize;
			audioPlayer.VolumeDb = options.Volume;
			audioPlayer.Bus = options.BusName;
			audioPlayer.MaxDb = options.MaxDB;
			audioPlayer.PitchScale = options.Pitch;
			audioPlayer.PanningStrength = options.PanningStrength;
			audioPlayer.Play();
		}
		return audioPlayer;
	}

	public AudioStreamPlayer PlaySound1D(AudioStream sound, AudioManagerPlayOptions options)
	{
		AudioStreamPlayer audioPlayer = GetAvailableAudioPlayer();
		if (audioPlayer.IsValid())
		{
			audioPlayer.Stream = sound;
			audioPlayer.VolumeDb = options.Volume;
			audioPlayer.Bus = options.BusName;
			audioPlayer.PitchScale = options.Pitch;
			audioPlayer.Play();
		}
		return audioPlayer;
	}

	private AudioStreamPlayer3D GetAvailableAudioPlayer3D(bool createIfRequired = true)
	{
		foreach (AudioStreamPlayer3D audioPlayer in _audioPlayers3D)
		{
			if (!audioPlayer.IsPlaying())
			{
				return audioPlayer;
			}
		}
		if (createIfRequired)
		{
			return CreateAudioPlayer3D();
		}
		return null;
	}

	private AudioStreamPlayer3D CreateAudioPlayer3D()
	{
		AudioStreamPlayer3D audioPlayer = AudioPlayer3D.Instantiate<AudioStreamPlayer3D>(PackedScene.GenEditState.Disabled);
		AddChild(audioPlayer, forceReadableName: false, InternalMode.Disabled);
		_audioPlayers3D.Add(audioPlayer);
		return audioPlayer;
	}

	private AudioStreamPlayer GetAvailableAudioPlayer(bool createIfRequired = true)
	{
		foreach (AudioStreamPlayer audioPlayer in _audioPlayers)
		{
			if (!audioPlayer.IsPlaying())
			{
				return audioPlayer;
			}
		}
		if (createIfRequired)
		{
			return CreateAudioPlayer();
		}
		return null;
	}

	private AudioStreamPlayer CreateAudioPlayer()
	{
		AudioStreamPlayer audioPlayer = AudioPlayer.Instantiate<AudioStreamPlayer>(PackedScene.GenEditState.Disabled);
		AddChild(audioPlayer, forceReadableName: false, InternalMode.Disabled);
		_audioPlayers.Add(audioPlayer);
		return audioPlayer;
	}
}
