using Godot;

[Tool]
[GlobalClass]
public partial class StatsRuntimeBehavior_GoldCollectedCount : StatsRuntimeBehavior_IntAccumulation
{
	protected override bool SaveInIntervals => true;

	protected override void OnStart()
	{
		base.OnStart();
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			_accumulated.Value = SavegameManager.CurrentSavegame.TotalCollectedGold;
		}
	}

	protected override void OnReset()
	{
		base.OnReset();
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			_accumulated.Value = SavegameManager.CurrentSavegame.TotalCollectedGold;
		}
	}

	protected override void OnValueAdded(int value)
	{
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			SavegameManager.CurrentSavegame.TotalCollectedGold += value;
		}
		base.OnValueAdded(value);
	}
}
