using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<ContactListenerComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class NetworkContactComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableComponent;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy Activation;

	private NetworkVarBool _networkedEnabled = new NetworkVarBool();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_networkedEnabled);
		Activation = Activation.Instantiate(Entity, InteractableComponent, delegate
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				_networkedEnabled.Value = true;
			}
		});
	}

	public void OnStart()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Combine(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
		ContactListenerComponent contactListenerComponent2 = Entity.ContactListenerComponent;
		contactListenerComponent2.GetIsConfirmed = (Func<PhysicsContact, bool>)Delegate.Combine(contactListenerComponent2.GetIsConfirmed, (Func<PhysicsContact, bool>)((PhysicsContact contact) => !_networkedEnabled.Value || Entity.NetworkComponent.HasAuthority()));
	}

	public void OnDestroy()
	{
		Activation.CleanupIfNotNull();
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Remove(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
	}

	private void OnNewContact(PhysicsContact obj)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			Entity.NetworkComponent.SendEvent(141, new NetworkTriggerContactEvent(obj.Position, obj.Normal, obj.Velocity), NetworkMessageSendOption.Reliable, "Constants.EventIdTriggerContact");
		}
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 141)
		{
			NetworkTriggerContactEvent e = eventData.GetEvent<NetworkTriggerContactEvent>();
			PhysicsContact contact = default(PhysicsContact);
			contact.Position = e.Pos;
			contact.Normal = e.Normal;
			contact.Velocity = e.Velocity;
			contact.Body = null;
			contact.IsConfirmed = true;
			contact.Rid = 0uL;
			Entity.ContactListenerComponent.TriggerNewContact(contact);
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
		return ComponentType.NetworkContactComponent;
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
