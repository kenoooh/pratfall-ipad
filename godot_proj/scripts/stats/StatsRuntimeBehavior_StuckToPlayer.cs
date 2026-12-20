using Godot;

[Tool]
[GlobalClass]
public partial class StatsRuntimeBehavior_StuckToPlayer : StatsRuntimeBehavior_Bool
{
	protected override bool IsValidEvent(IGameEvent eventData)
	{
		if (eventData is GameEvent<IEntity, Node3D> e && e.Value2 is Player && e.Value2 != Player.LocalPlayer && e.Value1.IsEntityValid() && e.Value1.NetworkComponent.IsValid() && e.Value1.NetworkComponent.HasAuthority())
		{
			return true;
		}
		return false;
	}
}
