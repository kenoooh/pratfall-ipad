using System;
using Godot;

[Tool]
[GlobalClass]
public partial class AudioStreamsPreloadConfig : Resource, IPreBuildCallback
{
	[Export(PropertyHint.None, "")]
	public AudioStream[] AudioStreams;

	[Export(PropertyHint.None, "")]
	public string[] ExcludedPathPrefixes;

	public void PreloadAllAudioClips(AudioStreamPlayer audioPlayer, Action onComplete = null)
	{
		if (AudioStreams == null || AudioStreams.Length == 0 || !audioPlayer.IsValid())
		{
			onComplete?.Invoke();
			return;
		}
		AudioStream[] audioStreams = AudioStreams;
		foreach (AudioStream audioStream in audioStreams)
		{
			if (audioStream.IsValid())
			{
				FrameBudgetTaskRunner.AssetLoader.Add(delegate
				{
					audioPlayer.Stream = audioStream;
					audioPlayer.Play();
					audioPlayer.Stop();
					audioPlayer.Stream = null;
				});
			}
		}
		FrameBudgetTaskRunner.AssetLoader.Add(delegate
		{
			onComplete?.Invoke();
		});
	}
}
