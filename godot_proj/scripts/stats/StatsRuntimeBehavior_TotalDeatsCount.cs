using Godot;

[Tool]
[GlobalClass]
public partial class StatsRuntimeBehavior_TotalDeatsCount : StatsRuntimeBehavior_BoolAccumulation
{
	protected override bool SaveInIntervals => true;

	protected override bool SaveAlways => true;

	protected override void OnStart()
	{
		base.OnStart();
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			_accumulated.Value = SavegameManager.CurrentSavegame.TotalDeaths;
		}
	}

	protected override void OnReset()
	{
		base.OnReset();
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			_accumulated.Value = SavegameManager.CurrentSavegame.TotalDeaths;
		}
	}

	protected override void OnValueAdded(int value)
	{
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			SavegameManager.CurrentSavegame.TotalDeaths += value;
		}
		base.OnValueAdded(value);
	}
}
