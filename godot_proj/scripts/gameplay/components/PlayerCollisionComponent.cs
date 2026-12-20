using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<ContactListenerComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerCollisionComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public uint DamageCollisionMask = 13u;

	[Export(PropertyHint.None, "")]
	public float ImpactThresholdRigidBodies = 3.5f;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnEnterTree()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public void OnExitTree()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public void OnStart()
	{
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Combine(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 108)
		{
			ApplyCollisionEvent(eventData.GetEvent<NetworkEventVector3>().Value);
		}
	}

	private void ApplyCollisionEvent(Vector3 impulse)
	{
		RigidBody3DEntity root = GetEntity<RigidBody3DEntity>();
		if (Entity.NetworkComponent.HasAuthority() && !CustomGameManager.GetGameSettings(CustomGameSettings.DisableRagdollWhenHitByItems, defaultValue: false) && !root.PlayerBuffComponent_KnockbackResistance.IsEnabled)
		{
			root.ApplyCentralImpulseSafe(impulse);
			root.PlayerUnconsciousComponent.SetUnconsciousFor(3f);
		}
	}

	private void OnNewContact(PhysicsContact obj)
	{
		RigidBody3DEntity root = GetEntity<RigidBody3DEntity>();
		if (Entity.PlayerUnconsciousComponent.IsUnconscious)
		{
			return;
		}
		PhysicsBody3D collider = obj.Body;
		if (collider is RigidBody3DEntity body && body.NetworkComponent.IsValid() && body.NetworkComponent.HasAuthority() && body.ProjectileRagdollComponent.IsValid() && !body.ProjectileRagdollComponent.IsRested && body.ProjectileRagdollComponent.IsEnabled)
		{
			Vector3 velocity = obj.Velocity;
			Vector3 playerVelocity = root.LinearVelocity;
			float impactStrength = (velocity - playerVelocity).Dot(-obj.Normal) * body.Mass * body.ProjectileRagdollComponent.ForceMultiplier;
			if ((DamageCollisionMask & collider.CollisionLayer) != 0 && !(collider as IEntity).HasGameplayTag(GameplayTags.Collision_Ignore_Player) && impactStrength > ImpactThresholdRigidBodies)
			{
				SimulateHit(obj.Normal);
			}
		}
	}

	public void SimulateHit(Vector3 normal)
	{
		RigidBody3DEntity root = GetEntity<RigidBody3DEntity>();
		Vector3 contactNormal = normal;
		contactNormal.Y = 0.5f;
		contactNormal = contactNormal.Normalized();
		Vector3 impulse = contactNormal * root.Mass * 5f;
		if (root.NetworkComponent.HasAuthority())
		{
			ApplyCollisionEvent(impulse);
		}
		else
		{
			root.NetworkComponent.SendEvent(108, new NetworkEventVector3(impulse), NetworkMessageSendOption.Reliable, "Constants.EventIdApplyImpulse");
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
		return ComponentType.PlayerCollisionComponent;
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
