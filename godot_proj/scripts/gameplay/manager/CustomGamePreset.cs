using Godot;

[GlobalClass]
public partial class CustomGamePreset : Resource
{
	[Export(PropertyHint.None, "")]
	public LocalizedString Name;

	[Export(PropertyHint.None, "")]
	public CustomGamePresetEntry[] Settings;
}
