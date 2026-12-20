using Godot;

[Tool]
[GlobalClass]
public abstract partial class StatsRuntimeBehavior_FloatAccumulation : StatsRuntimeBehavior
{
	[Export(PropertyHint.None, "")]
	public float MinTotalValue = 100f;

	public override string ToString()
	{
		return $"({GetClass()}) {StatsConfig.Name} unlocked: {base.IsUnlocked} value: {GetTotalValue()}";
	}

	protected override bool CanUnlock()
	{
		return GetTotalValue() >= MinTotalValue;
	}

	protected override void OnGameEventReceived(GameplayTag tag, IGameEvent eventData)
	{
		base.OnGameEventReceived(tag, eventData);
		if (CanProgress() && tag.Equals(GetEventTag()) && HasAuthority() && eventData is GameEvent<IEntity, float> @event && @event.Value1 == StatsRuntimeComponent.Entity)
		{
			OnValueAdded(@event.Value2);
			CheckUnlock();
		}
	}

	protected virtual GameplayTag GetEventTag()
	{
		return null;
	}

	protected virtual float GetTotalValue()
	{
		return 0f;
	}

	protected virtual void OnValueAdded(float value)
	{
	}

	public override bool GetProgress(out float current, out float max)
	{
		current = GetTotalValue();
		max = MinTotalValue;
		return true;
	}
}
