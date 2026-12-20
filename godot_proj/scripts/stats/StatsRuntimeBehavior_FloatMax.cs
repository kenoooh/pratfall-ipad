using Godot;

[Tool]
[GlobalClass]
public abstract partial class StatsRuntimeBehavior_FloatMax : StatsRuntimeBehavior
{
	[Export(PropertyHint.None, "")]
	public float MinValue = 10f;

	public override string ToString()
	{
		return $"({GetClass()}) {StatsConfig.Name} unlocked: {base.IsUnlocked} value: {GetMaxValue()}";
	}

	protected override bool CanUnlock()
	{
		return GetMaxValue() >= MinValue;
	}

	protected virtual bool IsValidEvent(IGameEvent eventData)
	{
		return true;
	}

	protected override void OnGameEventReceived(GameplayTag tag, IGameEvent eventData)
	{
		base.OnGameEventReceived(tag, eventData);
		if (CanProgress() && tag.IsValid() && tag.Equals(GetEventTag()) && HasAuthority() && IsValidEvent(eventData) && eventData is GameEvent<IEntity, float> @event && @event.Value1 == StatsRuntimeComponent.Entity && GetMaxValue() < @event.Value2)
		{
			OnValueChanged(@event.Value2);
			CheckUnlock();
		}
	}

	protected virtual GameplayTag GetEventTag()
	{
		return null;
	}

	protected virtual float GetMaxValue()
	{
		return 0f;
	}

	protected virtual void OnValueChanged(float value)
	{
	}
}
