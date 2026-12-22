using System.Collections.Generic;
using Godot;
using Godot.Collections;

[GlobalClass]
public partial class MusicManager : Node
{
	public static MusicManager Instance;

	[Export(PropertyHint.None, "")]
	public float FadeDuration = 2f;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer[] MusicPlayerArray;

	[Export(PropertyHint.File, "*.mp3,*.ogg,*.wav")]
	public string SpookyMusicPath;

	private Godot.Collections.Dictionary<MusicType, AudioStreamPlayer> _musicPlayer = new Godot.Collections.Dictionary<MusicType, AudioStreamPlayer>();

	private JobHandle _fadeJob;

	private Godot.Collections.Dictionary<MusicType, float> _targetVolumes = new Godot.Collections.Dictionary<MusicType, float>();

	private MusicType _lastMusicType;

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
		if (MusicPlayerArray == null || MusicPlayerArray.Length == 0)
		{
			GD.PushWarning("MusicManager has no exported music players. Continuing with music disabled.");
			return;
		}
		if (HalloweenManager.IsHalloweenEvent() && MusicPlayerArray.Length > 1 && !string.IsNullOrEmpty(SpookyMusicPath))
		{
			AudioStream spookyMusic = SeasonalEvents.LoadContent<AudioStream>(SpookyMusicPath);
			if (spookyMusic.IsValid() && MusicPlayerArray[1] != null && MusicPlayerArray[1].IsValid())
			{
				MusicPlayerArray[1].Stream = spookyMusic;
			}
		}
		for (int i = 0; i < MusicPlayerArray.Length; i++)
		{
			AudioStreamPlayer player = MusicPlayerArray[i];
			if (player != null && player.IsValid())
			{
				_musicPlayer.Add((MusicType)i, player);
				_targetVolumes.Add((MusicType)i, player.GetVolumeDb());
			}
		}
	}

	public void FadeToMusic(MusicType type)
	{
		if (type != _lastMusicType)
		{
			StartFade(type);
		}
	}

	private void StartFade(MusicType type)
	{
		_lastMusicType = type;
		Job.Cancel(ref _fadeJob);
		Godot.Collections.Dictionary<MusicType, float> volumes = new Godot.Collections.Dictionary<MusicType, float>();
		foreach (KeyValuePair<MusicType, AudioStreamPlayer> audioStreamPlayer in _musicPlayer)
		{
			volumes.Add(audioStreamPlayer.Key, audioStreamPlayer.Value.GetVolumeDb());
		}
		if (!_musicPlayer[type].IsPlaying())
		{
			_musicPlayer[type].VolumeDb = -80f;
			_musicPlayer[type].Play();
		}
		_fadeJob = LerpJob.Create(delegate(LerpJob j, float p)
		{
			if (!this.IsValid())
			{
				return;
			}
			foreach (KeyValuePair<MusicType, AudioStreamPlayer> current in _musicPlayer)
			{
				if (current.Key == type)
				{
					current.Value.VolumeDb = Mathf.Lerp(volumes[type], _targetVolumes[type], p);
				}
				else
				{
					current.Value.VolumeDb = Mathf.Lerp(volumes[current.Key], -80f, p);
				}
			}
		}, delegate
		{
			if (!this.IsValid())
			{
				return;
			}
			foreach (KeyValuePair<MusicType, AudioStreamPlayer> current in _musicPlayer)
			{
				if (current.Key != type)
				{
					current.Value.Stop();
				}
			}
		}, FadeDuration);
	}
}
