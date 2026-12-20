using System;
using System.Collections.Generic;
using Godot;

[GlobalClass]
public partial class UISoundManager : Node
{
	public static UISoundManager Instance;

	[Export(PropertyHint.None, "")]
	public PackedScene AudioPlayer;

	[Export(PropertyHint.None, "")]
	public UISoundTypeMapping[] SoundMappings;

	[Export(PropertyHint.None, "")]
	public int AudioPlayerCount = 8;

	[Export(PropertyHint.None, "")]
	public float PitchVariance = 0.05f;

	[Export(PropertyHint.None, "")]
	public float VolumeVariance = 0.05f;

	private readonly RandomNumberGenerator _random = new RandomNumberGenerator();

	private readonly List<AudioStreamPlayer> _audioPlayers = new List<AudioStreamPlayer>(16);

	private int _lastPlayFrame;

	private Action _onPressed;

	private Action _onMouseEntered;

	public bool IsEnabled { get; set; }

	public override void _EnterTree()
	{
		base._EnterTree();
		_onPressed = delegate
		{
			Play(UISoundType.Click);
		};
		_onMouseEntered = delegate
		{
		};
		GetTree().NodeAdded += OnNodeAdded;
	}

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
		base.ProcessMode = ProcessModeEnum.Always;
		for (int i = 0; i < AudioPlayerCount; i++)
		{
			CreateAudioPlayer();
		}
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		GetTree().NodeAdded -= OnNodeAdded;
	}

	private void OnNodeAdded(Node node)
	{
		if (node.IsValid())
		{
			Type nodeType = node.GetType();
			if ((!(nodeType != typeof(Button)) || nodeType.IsSubclassOf(typeof(Button))) && node is Button button)
			{
				RegisterButton(button);
			}
		}
	}

	private void RegisterButton(Button button)
	{
		button.Pressed += _onPressed;
		button.MouseEntered += _onMouseEntered;
		button.TreeExiting += delegate
		{
			button.Pressed -= _onPressed;
			button.MouseEntered -= _onMouseEntered;
		};
	}

	public void Play(UISoundType soundType)
	{
		if (!IsEnabled)
		{
			return;
		}
		int currentFrame = Engine.GetFramesDrawn();
		if (currentFrame != _lastPlayFrame)
		{
			_lastPlayFrame = currentFrame;
			CancelAllHoverSounds();
			UISoundTypeMapping sound = GetSound(soundType);
			AudioStreamPlayer audioPlayer = GetAvailableAudioPlayer();
			if (audioPlayer.IsValid() && sound.IsValid())
			{
				audioPlayer.Stream = sound.AudioStream;
				audioPlayer.PitchScale = 1f + _random.RandfRange(0f - PitchVariance, PitchVariance);
				audioPlayer.VolumeLinear = _random.RandfRange(sound.Volume - VolumeVariance, sound.Volume + VolumeVariance);
				audioPlayer.Play();
			}
		}
	}

	private void CancelAllHoverSounds()
	{
		AudioStream hoverAudioStream = GetSound(UISoundType.Hover).AudioStream;
		foreach (AudioStreamPlayer audioPlayer in _audioPlayers)
		{
			if (audioPlayer.IsPlaying() && audioPlayer.Stream == hoverAudioStream)
			{
				audioPlayer.Stop();
			}
		}
	}

	private UISoundTypeMapping GetSound(UISoundType soundType)
	{
		UISoundTypeMapping[] soundMappings = SoundMappings;
		foreach (UISoundTypeMapping mapping in soundMappings)
		{
			if (mapping.SoundType == soundType)
			{
				return mapping;
			}
		}
		return null;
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
		audioPlayer.Bus = Constants.BusNameUI;
		AddChild(audioPlayer, forceReadableName: false, InternalMode.Disabled);
		_audioPlayers.Add(audioPlayer);
		return audioPlayer;
	}
}
