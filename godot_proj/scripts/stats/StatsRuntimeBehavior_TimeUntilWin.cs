using Godot;

[Tool]
[GlobalClass]
public partial class StatsRuntimeBehavior_TimeUntilWin : StatsRuntimeBehavior_Bool
{
	[Export(PropertyHint.None, "")]
	public float MaxSecondsUntilWin = 10f;

	private double _duration;

	protected override void OnReset()
	{
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			_duration = 0.0;
		}
	}

	public override string ToString()
	{
		return $"({GetClass()}) {StatsConfig.Name} unlocked: {base.IsUnlocked} value: {_duration}";
	}

	protected override bool CanUnlock()
	{
		if (base.CanUnlock())
		{
			return _duration <= (double)MaxSecondsUntilWin;
		}
		return false;
	}

	protected override void OnUpdate(double delta)
	{
		_duration += delta;
		base.OnUpdate(delta);
	}

	public override bool GetProgress(out float current, out float max)
	{
		current = (float)_duration;
		max = MaxSecondsUntilWin;
		return false;
	}
}
