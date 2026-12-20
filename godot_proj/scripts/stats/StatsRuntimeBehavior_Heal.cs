using Godot;

[Tool]
[GlobalClass]
public partial class StatsRuntimeBehavior_Heal : StatsRuntimeBehavior_FloatAccumulation
{
	private NetworkVarFloat _healthHealed = new NetworkVarFloat();

	protected override void OnStart()
	{
		base.OnStart();
		StatsRuntimeComponent.Entity.NetworkComponent.RegisterVar(_healthHealed);
	}

	protected override void OnReset()
	{
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			_healthHealed.Value = 0f;
		}
	}

	public override string ToString()
	{
		return $"({GetClass()}) {StatsConfig.Name} unlocked: {base.IsUnlocked} value: {_healthHealed.Value}";
	}

	protected override GameplayTag GetEventTag()
	{
		return GameplayTags.Stats_Gameplay_Heal;
	}

	protected override void OnValueAdded(float value)
	{
		_healthHealed.Value += value;
	}

	protected override float GetTotalValue()
	{
		return _healthHealed.Value;
	}
}
