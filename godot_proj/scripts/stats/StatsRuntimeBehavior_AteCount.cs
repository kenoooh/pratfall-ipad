using Godot;

[Tool]
[GlobalClass]
public partial class StatsRuntimeBehavior_AteCount : StatsRuntimeBehavior_BoolAccumulation
{
	protected override void OnStart()
	{
		base.OnStart();
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			_accumulated.Value = SavegameManager.CurrentSavegame.DeathByExplosionCount;
		}
	}

	protected override void OnReset()
	{
		base.OnReset();
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			_accumulated.Value = SavegameManager.CurrentSavegame.DeathByExplosionCount;
		}
	}

	protected override void OnValueAdded(int value)
	{
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			SavegameManager.CurrentSavegame.DeathByExplosionCount += value;
		}
		base.OnValueAdded(value);
	}
}
