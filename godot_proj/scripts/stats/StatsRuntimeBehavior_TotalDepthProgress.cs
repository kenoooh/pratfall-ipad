using Godot;

[Tool]
[GlobalClass]
public partial class StatsRuntimeBehavior_TotalDepthProgress : StatsRuntimeBehavior_IntAccumulation
{
	[Export(PropertyHint.None, "")]
	public bool AppliesToSavegame;

	protected override bool SaveInIntervals => true;

	protected override void OnStart()
	{
		base.OnStart();
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			_accumulated.Value = SavegameManager.CurrentSavegame.DepthDescendedAmount;
		}
	}

	protected override void OnReset()
	{
		base.OnReset();
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			_accumulated.Value = SavegameManager.CurrentSavegame.DepthDescendedAmount;
		}
	}

	protected override void OnValueAdded(int value)
	{
		if (AppliesToSavegame && StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			SavegameManager.CurrentSavegame.DepthDescendedAmount += value;
		}
		base.OnValueAdded(value);
	}
}
