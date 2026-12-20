using Godot;

[GlobalClass]
public partial class AchievementSummaryEntryControl : MarginContainer
{
	[Export(PropertyHint.None, "")]
	public TextureRect Icon;

	[Export(PropertyHint.None, "")]
	public Label Title;
}
