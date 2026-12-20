using Godot;

public static class AudioClipExtension
{
	public static int Play(this AudioClip clip, int overrideClipIndex = -1)
	{
		return clip.Play(Vector3.Zero, overrideClipIndex);
	}

	public static int Play(this AudioClip clip, Vector3 pos, int overrideClipIndex = -1)
	{
		if (!clip.IsValid())
		{
			return -1;
		}
		if (clip.AudioStreams == null)
		{
			return -1;
		}
		if (clip.AudioStreams.Length == 0)
		{
			return -1;
		}
		int index = -1;
		if (overrideClipIndex != -1)
		{
			index = overrideClipIndex % clip.AudioStreams.Length;
		}
		else if (clip.AudioStreams.Length > 1)
		{
			for (index = clip.lastIndex; index == clip.lastIndex; index = GD.RandRange(0, clip.AudioStreams.Length - 1))
			{
			}
			clip.lastIndex = index;
		}
		else
		{
			index = 0;
		}
		AudioStream stream = clip.AudioStreams[index];
		if (clip.UseDelay)
		{
			float delay = (float)GD.RandRange(clip.RandomDelay.X, clip.RandomDelay.Y);
			WaitJob.Create(delegate
			{
				if (clip.IsValid() && stream.IsValid())
				{
					InternalPlay(clip, stream, pos, index);
				}
			}, delay);
			return index;
		}
		return InternalPlay(clip, stream, pos, index);
	}

	private static int InternalPlay(AudioClip clip, AudioStream stream, Vector3 pos, int index)
	{
		if (clip.MaxConcurrent > 0 && AudioManager.Instance.GetConcurrentAudioPlayers(stream) >= clip.MaxConcurrent)
		{
			return -1;
		}
		float pitch = (float)GD.RandRange(clip.PitchRange.X, clip.PitchRange.Y);
		if (clip.Is1D)
		{
			AudioManager.Instance.PlaySound1D(stream, new AudioManagerPlayOptions
			{
				UnitSize = clip.UnitSize,
				Volume = clip.Volume,
				BusName = clip.BusName,
				MaxDB = clip.MaxDB,
				Pitch = pitch,
				PanningStrength = clip.PanningStrength,
				Is1D = clip.Is1D
			});
		}
		else
		{
			AudioManager.Instance.PlaySound(stream, pos, new AudioManagerPlayOptions
			{
				UnitSize = clip.UnitSize,
				Volume = clip.Volume,
				BusName = clip.BusName,
				MaxDB = clip.MaxDB,
				Pitch = pitch,
				PanningStrength = clip.PanningStrength,
				Is1D = clip.Is1D
			});
		}
		return index;
	}
}
