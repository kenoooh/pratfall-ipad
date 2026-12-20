using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class ContactListenerComponent : Node, IComponent, ILifecycleHandler
{
	public Action<PhysicsContact> OnNewContact;

	public Action<PhysicsDirectBodyState3D> OnIntegrateForces;

	public Func<PhysicsContact, bool> GetIsConfirmed;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void TriggerNewContact(PhysicsContact contact)
	{
		if (contact.IsConfirmed && contact.Position.IsFinite())
		{
			OnNewContact?.Invoke(contact);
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
		return ComponentType.ContactListenerComponent;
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
