using Godot;

[GlobalClass]
public partial class MainMenuAmbienceAudio : Node
{
	public static MainMenuAmbienceAudio Instance;

	[Export(PropertyHint.None, "")]
	public PackedScene MainMenuAudioPrefab;

	[Export(PropertyHint.File, "*.mp3,*.ogg,*.wav")]
	public string HalloweenAmbiencePath;

	private AudioStreamPlayer _ambiencePlayer;

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
		if (!MainMenuAudioPrefab.IsValid())
		{
			return;
		}
		_ambiencePlayer = MainMenuAudioPrefab.Instantiate<AudioStreamPlayer>(PackedScene.GenEditState.Disabled);
		AddChild(_ambiencePlayer, forceReadableName: false, InternalMode.Disabled);
		if (HalloweenManager.IsHalloweenEvent())
		{
			AudioStream halloweenAmbience = SeasonalEvents.LoadContent<AudioStream>(HalloweenAmbiencePath);
			if (halloweenAmbience.IsValid())
			{
				_ambiencePlayer.Stream = halloweenAmbience;
			}
		}
	}

	public void SetPlaying(bool isPlaying)
	{
		if (_ambiencePlayer.IsValid() && _ambiencePlayer.IsPlaying() != isPlaying)
		{
			if (isPlaying)
			{
				_ambiencePlayer.Play();
			}
			else
			{
				_ambiencePlayer.Stop();
			}
		}
	}
}
