using Godot;

public class SettingsFile
{
	[Export(PropertyHint.None, "")]
	public int Version { get; set; }

	[Export(PropertyHint.None, "")]
	public uint GameVersion { get; set; }

	public GeneralSettings General { get; set; } = new GeneralSettings();

	public VideoSettings Video { get; set; } = new VideoSettings();

	public AudioSettings Audio { get; set; } = new AudioSettings();

	public InputSettings Input { get; set; } = new InputSettings();

	public void Apply(bool isInitialApply = false)
	{
		General.Apply(isInitialApply);
		Video.Apply(isInitialApply);
		Audio.Apply(isInitialApply);
		Input.Apply(isInitialApply);
	}

	public void ResetToDefaults()
	{
		General = new GeneralSettings();
		Video = new VideoSettings();
		Audio = new AudioSettings();
		Input = new InputSettings();
		Apply();
	}
}
