using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableGravityComponent : Node, IComponent, ILifecycleHandler
{
	[ExportCategory("Mappings")]
	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableComponent;

	[Export(PropertyHint.None, "")]
	public RigidBody3D RigidBody3D;

	[ExportCategory("Settings")]
	[Export(PropertyHint.None, "")]
	public float TargetGravityScale;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy ChangeGravityActivation;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy ResetGravityActivation;

	private float _startGravityScale;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		_startGravityScale = RigidBody3D.GravityScale;
		ChangeGravityActivation = ChangeGravityActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			RigidBody3D.GravityScale = TargetGravityScale;
		});
		ResetGravityActivation = ResetGravityActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			RigidBody3D.GravityScale = _startGravityScale;
		});
	}

	public void OnDestroy()
	{
		ChangeGravityActivation.CleanupIfNotNull();
		ResetGravityActivation.CleanupIfNotNull();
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
		return ComponentType.InteractableGravityComponent;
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
