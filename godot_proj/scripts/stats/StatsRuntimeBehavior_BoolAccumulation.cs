using Godot;

[Tool]
[GlobalClass]
public partial class StatsRuntimeBehavior_BoolAccumulation : StatsRuntimeBehavior
{
	[Export(PropertyHint.None, "")]
	public GameplayTag EventTag;

	[Export(PropertyHint.None, "")]
	public int MinValue = 3;

	private double _lastSaveTime;

	protected NetworkVarInt _accumulated = new NetworkVarInt();

	protected virtual bool SaveInIntervals => false;

	protected virtual bool SaveAlways => false;

	protected override void OnStart()
	{
		base.OnStart();
		StatsRuntimeComponent.Entity.NetworkComponent.RegisterVar(_accumulated);
	}

	protected override void OnReset()
	{
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			_accumulated.Value = 0;
		}
	}

	public override string ToString()
	{
		return $"({GetClass()}) {StatsConfig.Name} unlocked: {base.IsUnlocked} value: {GetTotalValue()}";
	}

	protected override bool CanUnlock()
	{
		return GetTotalValue() >= (float)MinValue;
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
		if (eventData is GameEvent<IEntity> @event)
		{
			if (@event.Value == StatsRuntimeComponent.Entity)
			{
				OnValueAdded(1);
				CheckUnlock();
			}
		}
		else
		{
			OnValueAdded(1);
			CheckUnlock();
		}
	}

	protected virtual float GetTotalValue()
	{
		return _accumulated.Value;
	}

	protected virtual void OnValueAdded(int value)
	{
		_accumulated.Value += value;
		if ((SaveInIntervals || SaveAlways) && StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority() && (SaveAlways || (double)Time.GetTicksMsec() - _lastSaveTime > 60000.0))
		{
			SavegameManager.Save();
			_lastSaveTime = Time.GetTicksMsec();
		}
	}

	public override bool GetProgress(out float current, out float max)
	{
		current = GetTotalValue();
		max = MinValue;
		return true;
	}
}
