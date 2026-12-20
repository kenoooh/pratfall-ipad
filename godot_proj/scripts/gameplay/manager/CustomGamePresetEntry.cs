using Godot;

[GlobalClass]
public partial class CustomGamePresetEntry : Resource
{
	[Export(PropertyHint.None, "")]
	public CustomGameSettings Setting;

	[Export(PropertyHint.None, "")]
	public int Value;
}
