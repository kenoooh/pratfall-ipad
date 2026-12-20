using Godot;

[GlobalClass]
public partial class RandomWeightedScene : Resource
{
	[Export(PropertyHint.None, "")]
	public PackedScene Scene;

	[Export(PropertyHint.None, "")]
	public int Weight = 100;

	[Export(PropertyHint.None, "")]
	public int WeightAdvantage = 100;

	[Export(PropertyHint.None, "")]
	public int WeightDisadvantage = 100;

	[Export(PropertyHint.None, "")]
	public bool CanDropSingleplayer = true;

	[Export(PropertyHint.None, "")]
	public int OnlyDropAboveDepth = -1;

	[Export(PropertyHint.None, "")]
	public bool OnlyInStandardAndProgression;

	[Export(PropertyHint.None, "")]
	public CustomGameSettings SettingsType;

	public int GetWeight(DropType type = DropType.Normal)
	{
		if (PlayerManager.Instance.IsValid() && PlayerManager.Instance.GetAllPlayer().Count == 1 && !CanDropSingleplayer)
		{
			return 0;
		}
		if (OnlyDropAboveDepth > 0 && PlayerDropAdvantageComponent.GetLowestNonDeadPlayerY() * -1f > (float)OnlyDropAboveDepth)
		{
			return 0;
		}
		if (!CustomGameManager.GetGameSettings(SettingsType, defaultValue: true))
		{
			return 0;
		}
		if (OnlyInStandardAndProgression && GameModeManager.Instance.IsValid())
		{
			GameModeBaseConfig gamemode = GameModeManager.Instance.GetCurrentMode();
			if (gamemode.IsValid() && gamemode.ModeType != GameModeType.Default && gamemode.ModeType != GameModeType.Progression)
			{
				return 0;
			}
		}
		return type switch
		{
			DropType.Normal => Weight, 
			DropType.Advantage => WeightAdvantage, 
			DropType.Disadvantage => WeightDisadvantage, 
			_ => 0, 
		};
	}
}
