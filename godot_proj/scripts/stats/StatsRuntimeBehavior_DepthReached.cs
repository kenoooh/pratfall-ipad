using Godot;

[Tool]
[GlobalClass]
public partial class StatsRuntimeBehavior_DepthReached : StatsRuntimeBehavior_FloatMax
{
	private NetworkVarFloat _depthReached = new NetworkVarFloat();

	protected override void OnStart()
	{
		base.OnStart();
		StatsRuntimeComponent.Entity.NetworkComponent.RegisterVar(_depthReached);
	}

	protected override void OnReset()
	{
		if (StatsRuntimeComponent.Entity.NetworkComponent.HasAuthority())
		{
			_depthReached.Value = 0f;
		}
	}

	public override string ToString()
	{
		return $"({GetClass()}) {StatsConfig.Name} unlocked: {base.IsUnlocked} value: {_depthReached.Value}";
	}

	protected override GameplayTag GetEventTag()
	{
		return GameplayTags.Stats_Gameplay_Depth_Reached;
	}

	protected override float GetMaxValue()
	{
		return _depthReached.Value;
	}

	protected override void OnValueChanged(float value)
	{
		_depthReached.Value = value;
	}
}
