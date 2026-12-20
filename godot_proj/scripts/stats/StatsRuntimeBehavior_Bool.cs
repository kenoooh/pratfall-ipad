using Godot;

[Tool]
[GlobalClass]
public partial class StatsRuntimeBehavior_Bool : StatsRuntimeBehavior
{
	[Export(PropertyHint.None, "")]
	public GameplayTag EventTag;

	[Export(PropertyHint.None, "")]
	public StatsConfig[] ToDisqualify;

	[Export(PropertyHint.None, "")]
	public bool IsSpecificEntity = true;

	private NetworkVarBool _value = new NetworkVarBool();

	protected override void OnStart()
	{
		base.OnStart();
		StatsRuntimeComponent.Entity.NetworkComponent.RegisterVar(_value);
	}

	protected override void OnReset()
	{
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			_value.Value = false;
		}
	}

	public override string ToString()
	{
		return $"({GetClass()}) {StatsConfig.Name} unlocked: {base.IsUnlocked} value: {_value.Value}";
	}

	protected override bool CanUnlock()
	{
		return _value.Value;
	}

	protected virtual bool IsValidEvent(IGameEvent eventData)
	{
		return true;
	}

	protected override void OnGameEventReceived(GameplayTag tag, IGameEvent eventData)
	{
		base.OnGameEventReceived(tag, eventData);
		if (!CanProgress() || !tag.Equals(EventTag) || !HasAuthority() || !IsValidEvent(eventData))
		{
			return;
		}
		if (ToDisqualify != null)
		{
			StatsConfig[] toDisqualify = ToDisqualify;
			foreach (StatsConfig statsConfig in toDisqualify)
			{
				if (StatsRuntimeComponent.Entity.StatsRuntimeComponent.IsUnlocked(statsConfig))
				{
					return;
				}
			}
		}
		if (eventData is GameEvent<IEntity> @event)
		{
			if (!IsSpecificEntity || @event.Value == StatsRuntimeComponent.Entity)
			{
				_value.Value = true;
				CheckUnlock();
			}
		}
		else
		{
			_value.Value = true;
			CheckUnlock();
		}
	}
}
