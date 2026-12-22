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
		// Godot can fail to resolve exported NodePath arrays while loading the C#
		// scene on Android. Recover the players from this node's children so the
		// menu does not request a missing MusicType and throw during _Ready().
		if (MusicPlayerArray == null || MusicPlayerArray.Length == 0)
		{
			var children = GetChildren();
			// MusicType.None occupies enum index zero.
			var recoveredPlayers = new List<AudioStreamPlayer> { null };
			foreach (Node child in children)
			{
				if (child is AudioStreamPlayer player)
				{
					recoveredPlayers.Add(player);
				}
			}
			MusicPlayerArray = recoveredPlayers.ToArray();
		}
		if (MusicPlayerArray.Length == 0)
		{
			GD.PushWarning("MusicManager has no music players. Music will remain disabled.");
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
		if (!_musicPlayer.ContainsKey(type))
		{
			GD.PushWarning($"Music player for '{type}' is unavailable; skipping music transition.");
			return;
		}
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
