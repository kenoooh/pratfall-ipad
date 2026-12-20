using Godot;

[Tool]
[GlobalClass]
public partial class StatsRuntimeBehavior_ProgressionLevel : StatsRuntimeBehavior_Bool
{
	[Export(PropertyHint.None, "")]
	public DifficultyLevel DifficultyLevel;

	protected override bool IsValidEvent(IGameEvent eventData)
	{
		if (CustomGameManager.IsActive())
		{
			return CustomGameManager.GetGameSettings(CustomGameSettings.SelectedDifficulty, DifficultyLevel.Normal) >= DifficultyLevel;
		}
		return false;
	}

	protected override void OnSetUnlocked(bool unlocked)
	{
		base.OnSetUnlocked(unlocked);
		if (!SavegameManager.CurrentSavegame.UnlockedStatConfigs.Contains(StatsConfig.PersistentId) && DifficultyLevel >= DifficultyLevel.Normal)
		{
			RescueVictoryUIViewController.Instance.ShowOnNextPartForDifficultyLevel(DifficultyLevel);
		}
	}
}
