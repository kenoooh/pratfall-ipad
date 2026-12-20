using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class HatFallPropellerComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Node3D Propeller;

	[Export(PropertyHint.None, "")]
	public float Dampening = 0.1f;

	[Export(PropertyHint.None, "")]
	public float RotationSpeedPerVelocity = 1f;

	[Export(PropertyHint.None, "")]
	public float MaxSpeed = 20f;

	private float _currentSpeed;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _PhysicsProcess(double delta)
	{
		float speed = GetEntity<RigidBody3D>().LinearVelocity.Length();
		_currentSpeed += (float)delta * speed * RotationSpeedPerVelocity;
		_currentSpeed -= (float)delta * Dampening;
		_currentSpeed = Mathf.Clamp(_currentSpeed, 0f, MaxSpeed);
		Propeller.RotateObjectLocal(Vector3.Up, _currentSpeed);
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
		return ComponentType.HatFallPropellerComponent;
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
