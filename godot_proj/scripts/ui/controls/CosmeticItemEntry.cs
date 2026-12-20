using Godot;

[GlobalClass]
public partial class CosmeticItemEntry : Button
{
	[Export(PropertyHint.None, "")]
	public Control SelectedControl;

	[Export(PropertyHint.None, "")]
	public Control NewControl;

	[Export(PropertyHint.None, "")]
	public CosmeticConfig CosmeticConfig;

	[Export(PropertyHint.None, "")]
	public Texture2D LockedIcon;

	[Export(PropertyHint.None, "")]
	public TextureRect SpecialMarker;

	[Export(PropertyHint.None, "")]
	public TextureRect ItemIcon;
}
