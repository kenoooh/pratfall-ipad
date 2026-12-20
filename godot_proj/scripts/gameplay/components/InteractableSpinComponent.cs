using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableSpinComponent : Node, IComponent, ILifecycleHandler
{
	[ExportCategory("Mappings")]
	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableComponent;

	[Export(PropertyHint.None, "")]
	public RigidBody3D RigidBody3D;

	[ExportCategory("Settings")]
	[Export(PropertyHint.None, "")]
	public Vector3 SpinVelocity;

	[Export(PropertyHint.None, "")]
	public float Randomize;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy SpinActivation;

	private float _startGravityScale;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		_startGravityScale = RigidBody3D.GravityScale;
		SpinActivation = SpinActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			if (Randomize != 0f)
			{
				RigidBody3D.AngularVelocity = new Vector3(GetRandomizedValue(SpinVelocity.X), GetRandomizedValue(SpinVelocity.Y), GetRandomizedValue(SpinVelocity.Z));
			}
			else
			{
				RigidBody3D.AngularVelocity = SpinVelocity;
			}
		});
	}

	private float GetRandomizedValue(float spin)
	{
		float randomOffset = (float)GD.RandRange(0f - Randomize, Randomize);
		float randomDirection = Mathf.Sign(GD.Randf() - 0.5f);
		return spin * randomDirection + randomOffset;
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
		return ComponentType.InteractableSpinComponent;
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
