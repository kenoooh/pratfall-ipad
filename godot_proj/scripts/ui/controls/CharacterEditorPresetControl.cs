using Godot;

[GlobalClass]
public partial class CharacterEditorPresetControl : HBoxContainer
{
	[Export(PropertyHint.None, "")]
	public Button Button;

	[Export(PropertyHint.None, "")]
	public Button DeleteButton;
}
