using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerPingingComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public float Range = 40f;

	[Export(PropertyHint.None, "")]
	public float PingDuration = 3f;

	[Export(PropertyHint.None, "")]
	public PackedScene PingScene;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Process(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority() || InputManager.IsCursorVisible || !Input.IsActionJustPressed(InputActions.Ping) || InputHelper.IsTrailerCameraActive())
		{
			return;
		}
		MainThreadDispatcher.Instance.EnqueuePhysics(delegate
		{
			if (this.IsValid())
			{
				Ping();
			}
		});
	}

	private void Ping()
	{
		Vector3 origin = Entity.FirstPersonMovementComponent.Camera.GlobalPosition;
		Vector3 dir = -Entity.FirstPersonMovementComponent.Camera.GlobalBasis.Z;
		if (PhysicsHelper.RaycastGround(GetWorld3D().DirectSpaceState, origin, origin + dir * Range, out var pos, out var normal, out var _) && pos.IsFinite())
		{
			Node3D node = Network.ComponentManager.SpawnNetworkPrefab(PingScene).RootNode as Node3D;
			node.GlobalPosition = pos;
			node.LookAtSafe(pos + normal, dir);
			DeferredManager.Instance.ScheduleDestroy(PingDuration, node);
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.PlayerPingingComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
