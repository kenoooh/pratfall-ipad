using Godot;

[Tool]
[GlobalClass]
public partial class StatsRuntimeBehavior_PlayerCatchCount : StatsRuntimeBehavior_BoolAccumulation
{
	[Export(PropertyHint.None, "")]
	public bool ApplyToSaveGame = true;

	protected override bool SaveInIntervals => true;

	protected override bool SaveAlways => true;

	protected override void OnStart()
	{
		base.OnStart();
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			_accumulated.Value = SavegameManager.CurrentSavegame.PlayerCatchCount;
		}
	}

	protected override void OnReset()
	{
		base.OnReset();
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			_accumulated.Value = SavegameManager.CurrentSavegame.PlayerCatchCount;
		}
	}

	protected override void OnValueAdded(int value)
	{
		if (ApplyToSaveGame && StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			SavegameManager.CurrentSavegame.PlayerCatchCount += value;
		}
		base.OnValueAdded(value);
	}
}
