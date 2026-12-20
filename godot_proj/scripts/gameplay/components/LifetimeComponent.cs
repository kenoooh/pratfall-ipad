using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class LifetimeComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent OptionalInteractable;

	[Export(PropertyHint.None, "")]
	public float Duration = 5f;

	private float _lifeTime;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Process(double delta)
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		if ((!networkComponent.IsValid() || networkComponent.HasAuthority()) && (!OptionalInteractable.IsValid() || !OptionalInteractable.GetIsCurrentlyBeeingHeld(needsToBeVisible: false)))
		{
			_lifeTime += (float)delta;
			if (_lifeTime >= Duration)
			{
				Entity.DeathComponent.Kill();
			}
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
		return ComponentType.LifetimeComponent;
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
