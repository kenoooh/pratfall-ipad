using Godot;

[Tool]
[GlobalClass]
public partial class StatsRuntimeBehavior_FallDamage : StatsRuntimeBehavior
{
	[Export(PropertyHint.None, "")]
	public float MinDamage = 50f;

	[Export(PropertyHint.None, "")]
	public byte FoamMaterialId;

	private NetworkVarFloat _damage = new NetworkVarFloat();

	protected override void OnStart()
	{
		base.OnStart();
		StatsRuntimeComponent.Entity.NetworkComponent.RegisterVar(_damage);
	}

	protected override void OnReset()
	{
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			_damage.Value = 0f;
		}
	}

	public override string ToString()
	{
		return $"({GetClass()}) {StatsConfig.Name} unlocked: {base.IsUnlocked} value: {_damage.Value}";
	}

	protected override bool CanUnlock()
	{
		return _damage.Value >= MinDamage;
	}

	protected override void OnGameEventReceived(GameplayTag tag, IGameEvent eventData)
	{
		base.OnGameEventReceived(tag, eventData);
		if (CanProgress() && tag.Equals(GameplayTags.Stats_Gameplay_Fall_Damage) && HasAuthority() && eventData is GameEvent<IEntity, float, MaterialConfig> @event && @event.Value1 == StatsRuntimeComponent.Entity && @event.Value3.IsValid() && @event.Value3.MaterialId == FoamMaterialId)
		{
			_damage.Value = Mathf.Max(_damage.Value, @event.Value2);
			CheckUnlock();
		}
	}
}
