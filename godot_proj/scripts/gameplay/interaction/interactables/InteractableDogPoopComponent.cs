using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableDogPoopComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public float VelocityThreshold = 7f;

	[Export(PropertyHint.None, "")]
	public float ExplodeChance = 30f;

	[Export(PropertyHint.None, "")]
	public AudioClip HitSomethingSound;

	[Export(PropertyHint.None, "")]
	public AudioClip HitPlayerSound;

	[Export(PropertyHint.None, "")]
	public AudioClip ExplodeSound;

	[Export(PropertyHint.None, "")]
	public PackedScene PoopDecalScene;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D PoopParticles;

	[Export(PropertyHint.None, "")]
	public float PoopParticlesDuration;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Combine(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public void OnDestroy()
	{
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Remove(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 165)
		{
			NetworkExplodePoopEvent e = eventData.GetEvent<NetworkExplodePoopEvent>();
			NetworkComponent cmp = Network.ComponentManager.GetNetworkComponent(e.NetId);
			if (cmp.IsValid())
			{
				Explode(new PhysicsContact
				{
					Position = e.Pos,
					Body = cmp.GetEntity<Player>(),
					Velocity = e.Velocity
				});
			}
			else
			{
				Explode(new PhysicsContact
				{
					Position = e.Pos,
					Body = null,
					Velocity = e.Velocity
				});
			}
		}
	}

	private void OnNewContact(PhysicsContact obj)
	{
		if (obj.Velocity.Length() >= VelocityThreshold)
		{
			if (obj.Body is Player)
			{
				HitPlayerSound.Play(obj.Position);
			}
			else
			{
				HitSomethingSound.Play(obj.Position);
			}
			if ((float)GD.RandRange(0, 100) < ExplodeChance && Entity.NetworkComponent.HasAuthority())
			{
				Explode(obj);
			}
		}
	}

	private void Explode(PhysicsContact obj)
	{
		if (!LevelManager.GetActiveWorldRoot(out var worldRoot))
		{
			return;
		}
		ExplodeSound.Play(obj.Position);
		if (obj.Body is Player player)
		{
			Node3D instance = PoopDecalScene.Instantiate<Node3D>(PackedScene.GenEditState.Disabled);
			player.AddChild(instance, forceReadableName: false, InternalMode.Disabled);
			instance.GlobalPosition = obj.Position;
			instance.LookAtSafe(obj.Position + obj.Velocity.Normalized(), Vector3.Up);
			if (Entity.NetworkComponent.HasAuthority())
			{
				Entity.NetworkComponent.SendEvent(165, new NetworkExplodePoopEvent(player.NetworkComponent.NetworkId, obj.Position, obj.Velocity.Normalized()), NetworkMessageSendOption.Reliable, "Constants.EventIdExplodePoop");
			}
		}
		else
		{
			Node3D instance2 = PoopDecalScene.Instantiate<Node3D>(PackedScene.GenEditState.Disabled);
			worldRoot.AddChild(instance2, forceReadableName: false, InternalMode.Disabled);
			instance2.GlobalPosition = obj.Position;
			instance2.LookAtSafe(obj.Position + obj.Velocity.Normalized(), Vector3.Up);
			if (Entity.NetworkComponent.HasAuthority())
			{
				Entity.NetworkComponent.SendEvent(165, new NetworkExplodePoopEvent(NetworkId.Invalid, obj.Position, obj.Velocity.Normalized()), NetworkMessageSendOption.Reliable, "Constants.EventIdExplodePoop");
			}
		}
		Node3D root = GetEntity<Node3D>();
		root.Visible = false;
		PoopParticles.Reparent(worldRoot);
		PoopParticles.Restart();
		WaitJob.Create(delegate
		{
			if (PoopParticles.IsValid())
			{
				PoopParticles.QueueFree();
			}
			if (root.IsValid() && Entity.NetworkComponent.HasAuthority())
			{
				root.QueueFree();
			}
		}, PoopParticlesDuration);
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
		return ComponentType.InteractableDogPoopComponent;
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
