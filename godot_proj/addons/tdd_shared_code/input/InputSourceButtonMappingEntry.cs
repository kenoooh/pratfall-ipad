using Godot;

[GlobalClass]
public partial class InputSourceButtonMappingEntry : Resource
{
	[Export(PropertyHint.None, "")]
	public InputEvent InputEvent;

	[Export(PropertyHint.None, "")]
	public Texture2D Icon;
}
