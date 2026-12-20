using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class RotateComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableComponent;

	[Export(PropertyHint.None, "")]
	public Vector3 AxisSpeed = new Vector3(0f, 0f, 0f);

	[Export(PropertyHint.None, "")]
	public bool Enabled;

	[Export(PropertyHint.None, "")]
	public Node3D NodeToRotate;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy ActivationStrategy;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy StopActivationStrategy;

	private float _time;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		ActivationStrategy = ActivationStrategy.Instantiate(Entity, InteractableComponent, delegate
		{
			Enabled = true;
		});
		StopActivationStrategy = StopActivationStrategy.Instantiate(Entity, InteractableComponent, delegate
		{
			Enabled = false;
		});
	}

	public void OnDestroy()
	{
		ActivationStrategy.CleanupIfNotNull();
		StopActivationStrategy.CleanupIfNotNull();
	}

	public override void _Process(double delta)
	{
		if (Enabled)
		{
			_time += (float)delta;
			NodeToRotate.RotationDegrees = _time * AxisSpeed;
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
		return ComponentType.RotateComponent;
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
