using Godot;

[Tool]
[GlobalClass]
public partial class StatsRuntimeBehavior_WormChasedAwayCount : StatsRuntimeBehavior_BoolAccumulation
{
	protected override bool SaveInIntervals => true;

	protected override void OnStart()
	{
		base.OnStart();
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			_accumulated.Value = SavegameManager.CurrentSavegame.TotalWormsChasedAway;
		}
	}

	protected override void OnReset()
	{
		base.OnReset();
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			_accumulated.Value = SavegameManager.CurrentSavegame.TotalWormsChasedAway;
		}
	}

	protected override void OnValueAdded(int value)
	{
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			SavegameManager.CurrentSavegame.TotalWormsChasedAway += value;
		}
		base.OnValueAdded(value);
	}
}
