using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class AlignWithVelocityComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableComponent;

	[Export(PropertyHint.None, "")]
	public bool StopAligningOnContact = true;

	[Export(PropertyHint.None, "")]
	public bool RotateAfterAlign;

	[Export(PropertyHint.None, "")]
	public float RotationSpeed = 360f;

	private bool _align;

	private float _rotationValue;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Combine(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
		InteractableComponent interactableComponent = InteractableComponent;
		interactableComponent.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Combine(interactableComponent.OnDropped, new Action<InteractableComponent, InteractableHolderComponent, bool>(OnDropped));
		InteractableComponent interactableComponent2 = InteractableComponent;
		interactableComponent2.OnPickedUp = (Action<InteractableComponent, InteractableHolderComponent>)Delegate.Combine(interactableComponent2.OnPickedUp, new Action<InteractableComponent, InteractableHolderComponent>(OnPickup));
	}

	public void OnDestroy()
	{
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Remove(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
		InteractableComponent interactableComponent = InteractableComponent;
		interactableComponent.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Remove(interactableComponent.OnDropped, new Action<InteractableComponent, InteractableHolderComponent, bool>(OnDropped));
		InteractableComponent interactableComponent2 = InteractableComponent;
		interactableComponent2.OnPickedUp = (Action<InteractableComponent, InteractableHolderComponent>)Delegate.Remove(interactableComponent2.OnPickedUp, new Action<InteractableComponent, InteractableHolderComponent>(OnPickup));
	}

	private void OnNewContact(PhysicsContact obj)
	{
		if (StopAligningOnContact)
		{
			_align = false;
		}
	}

	private void OnDropped(InteractableComponent interactable, InteractableHolderComponent holder, bool wasThrown)
	{
		if (wasThrown)
		{
			_align = true;
		}
	}

	private void OnPickup(InteractableComponent interactable, InteractableHolderComponent holder)
	{
		_align = false;
	}

	public override void _PhysicsProcess(double delta)
	{
		if (!_align)
		{
			return;
		}
		RigidBody3DEntity root = GetEntity<RigidBody3DEntity>();
		if (root.LinearVelocity.Length() > 0.01f)
		{
			root.LookAtSafe(root.GlobalPosition - root.LinearVelocity.Normalized(), Vector3.Up);
		}
		if (RotateAfterAlign)
		{
			_rotationValue += (float)((double)RotationSpeed * delta);
			if (!root.LinearVelocity.IsZeroApprox())
			{
				root.GlobalRotate(root.LinearVelocity.Normalized(), Mathf.DegToRad(_rotationValue));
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
		return ComponentType.AlignWithVelocityComponent;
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
