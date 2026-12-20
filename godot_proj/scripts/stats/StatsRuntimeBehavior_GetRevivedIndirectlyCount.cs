using Godot;

[Tool]
[GlobalClass]
public partial class StatsRuntimeBehavior_GetRevivedIndirectlyCount : StatsRuntimeBehavior_BoolAccumulation
{
	protected override bool SaveInIntervals => true;

	protected override bool SaveAlways => true;

	protected override void OnStart()
	{
		base.OnStart();
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			_accumulated.Value = SavegameManager.CurrentSavegame.IndirectRevivesCount;
		}
	}

	protected override void OnReset()
	{
		base.OnReset();
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			_accumulated.Value = SavegameManager.CurrentSavegame.IndirectRevivesCount;
		}
	}

	protected override void OnValueAdded(int value)
	{
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			SavegameManager.CurrentSavegame.IndirectRevivesCount += value;
		}
		base.OnValueAdded(value);
	}
}
