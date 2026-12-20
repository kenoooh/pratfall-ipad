using Godot;

[GlobalClass]
public partial class CosmeticColorItemEntry : Button
{
	[Export(PropertyHint.None, "")]
	public Control SelectedControl;

	[Export(PropertyHint.None, "")]
	public Control Background;
}
