using Godot;

[Tool]
[GlobalClass]
public partial class StatsRuntimeBehavior_FinishStandard : StatsRuntimeBehavior_Bool
{
	protected override void OnSetUnlocked(bool unlocked)
	{
		base.OnSetUnlocked(unlocked);
		if (!SavegameManager.CurrentSavegame.UnlockedStatConfigs.Contains(StatsConfig.PersistentId))
		{
			RescueVictoryUIViewController.Instance.ShowOnNextPartForDifficultyLevel(DifficultyLevel.Normal);
		}
	}
}
