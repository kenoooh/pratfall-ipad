using Godot;

[GlobalClass]
public partial class DifficultyMode : Resource
{
	[Export(PropertyHint.None, "")]
	public DifficultyLevel Difficulty;

	[Export(PropertyHint.None, "")]
	public LocalizedString Name;

	[Export(PropertyHint.None, "")]
	public LocalizedString Description;

	[Export(PropertyHint.None, "")]
	public bool IsConsecutive;

	[Export(PropertyHint.None, "")]
	public Texture2D Icon;

	[Export(PropertyHint.None, "")]
	public Texture2D HudIcon;

	[Export(PropertyHint.None, "")]
	public CosmeticConfig[] Rewards;

	[Export(PropertyHint.None, "")]
	public CustomGamePresetEntry[] Settings;

	[Export(PropertyHint.None, "")]
	public int GoldPercentage = 100;

	[Export(PropertyHint.None, "")]
	public LocalizedString GoldPercentageDescription;

	[Export(PropertyHint.None, "")]
	public int GoldBonus;
}
