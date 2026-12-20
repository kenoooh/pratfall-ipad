using Godot;

[Tool]
[GlobalClass]
public partial class StatsRuntimeBehavior_DepthReached_Health : StatsRuntimeBehavior_DepthReached
{
	[Export(PropertyHint.None, "")]
	public float MaxHealthLeft = 0.05f;

	protected override bool IsValidEvent(IGameEvent eventData)
	{
		if (eventData is GameEvent<IEntity, float> @event && @event.Value1.HitPointsComponent.GetHitPoints() > 0 && @event.Value1.HitPointsComponent.GetNormalizedHitPoints() <= MaxHealthLeft)
		{
			return true;
		}
		return false;
	}
}
