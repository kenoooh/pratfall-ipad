using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerDamageAreaComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public AudioClip HitSound;

	[Export(PropertyHint.None, "")]
	public Area3D Trigger;

	[Export(PropertyHint.None, "")]
	public ushort Damage = 20;

	[Export(PropertyHint.None, "")]
	public bool KillSelfOnHit;

	[Export(PropertyHint.None, "")]
	public float KnockbackPower = 10f;

	[Export(PropertyHint.None, "")]
	public bool ReflectOffGround;

	[Export(PropertyHint.None, "")]
	public bool DisableOnDamage = true;

	private NetworkVarBool _appliedDamage = new NetworkVarBool();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		if (Entity.ContactListenerComponent.IsValid())
		{
			ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
			contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Combine(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
		}
		if (Entity.NetworkComponent.IsValid())
		{
			Entity.NetworkComponent.RegisterVar(_appliedDamage);
		}
		else
		{
			_appliedDamage.EmitNetworkComponentError = false;
		}
		if (Trigger.IsValid())
		{
			Trigger.BodyEntered += delegate(Node3D body)
			{
				HandleCollision(body);
			};
		}
	}

	public void OnDestroy()
	{
		if (Entity.ContactListenerComponent.IsValid())
		{
			ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
			contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Remove(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
		}
	}

	private void OnNewContact(PhysicsContact obj)
	{
		HandleCollision(obj.Body);
	}

	private void HandleCollision(Node3D body)
	{
		if (_appliedDamage.Value && DisableOnDamage)
		{
			return;
		}
		if (Entity.NetworkComponent.IsValid() && Entity.NetworkComponent.HasAuthority())
		{
			_appliedDamage.Value = true;
		}
		Player player = body as Player;
		if (!player.IsValid())
		{
			return;
		}
		Node3D root = GetEntity<Node3D>();
		HitSound.Play(root.GlobalPosition);
		if (player.NetworkComponent.HasAuthority())
		{
			if (Damage > 0)
			{
				player.HitPointsComponent.TakeDamage(Damage);
			}
			Vector3 knockbackDirection = player.GlobalPosition - root.GlobalPosition;
			knockbackDirection.Y = 0f;
			knockbackDirection = knockbackDirection.Normalized();
			Vector3 impulse = knockbackDirection;
			impulse.Y = 0.5f;
			impulse = impulse.Normalized();
			if (ReflectOffGround && player.FirstPersonMovementComponent.IsGrounded)
			{
				impulse = (player.GlobalPosition - root.GlobalPosition).Slide(player.FirstPersonMovementComponent.GroundNormal).Normalized();
			}
			player.ApplyCentralImpulseSafe(impulse * player.Mass * KnockbackPower);
			if (KillSelfOnHit)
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
		return ComponentType.PlayerDamageAreaComponent;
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
