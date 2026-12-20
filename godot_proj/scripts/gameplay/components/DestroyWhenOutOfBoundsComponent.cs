using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class DestroyWhenOutOfBoundsComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public float Delay = 10f;

	[Export(PropertyHint.None, "")]
	public float CheckInterval = 5f;

	private float _currentDelay;

	private float _timer;

	private bool _isOutOfBounds;

	private SphereShape3D _shape;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		_shape = new SphereShape3D();
		_shape.Radius = 0.1f;
	}

	public override void _PhysicsProcess(double delta)
	{
		Node3D root = GetEntity<Node3D>();
		if (!Entity.NetworkComponent.HasAuthority() || (WorldEntity.Instance.IsValid() && !WorldEntity.Instance.IsHub))
		{
			return;
		}
		_timer += (float)delta;
		if (_timer >= CheckInterval)
		{
			_timer -= CheckInterval;
			CheckIfOutOfBounds();
		}
		if (_isOutOfBounds)
		{
			_currentDelay += (float)delta;
			if (_currentDelay > Delay)
			{
				root.QueueFree();
			}
		}
		else
		{
			_currentDelay = 0f;
		}
	}

	private void CheckIfOutOfBounds()
	{
		Node3D root = GetEntity<Node3D>();
		if (root.GetWorld3D().DirectSpaceState.IntersectShape(new PhysicsShapeQueryParameters3D
		{
			CollideWithAreas = true,
			CollideWithBodies = false,
			CollisionMask = 4096u,
			Transform = root.GlobalTransform,
			Shape = _shape
		}, 1).Count == 0)
		{
			_isOutOfBounds = true;
		}
		else
		{
			_isOutOfBounds = false;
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
		return ComponentType.DestroyWhenOutOfBoundsComponent;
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
