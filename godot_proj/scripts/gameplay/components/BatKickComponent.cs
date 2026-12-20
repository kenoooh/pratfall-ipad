using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class BatKickComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public float KickForce = 10f;

	[Export(PropertyHint.None, "")]
	public float KickCooldown = 3f;

	[Export(PropertyHint.None, "")]
	public AudioClip HitSound;

	private ulong _lastKickTime;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Combine(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
	}

	private void OnNewContact(PhysicsContact contact)
	{
		if (!Entity.DeathComponent.IsDead() && !PlayerManager.Instance.AreAllPlayersPaused && !((float)(Time.GetTicksMsec() - _lastKickTime) < KickCooldown * 1000f))
		{
			Player player = contact.Body as Player;
			if (player.IsValid() && !player.PlayerBuffComponent_KnockbackResistance.IsEnabled)
			{
				Node3D root = GetEntity<Node3D>();
				Vector3 knockbackDirection = player.GlobalPosition - root.GlobalPosition;
				knockbackDirection.Y = 0f;
				knockbackDirection = knockbackDirection.Normalized();
				Vector3 impulse = knockbackDirection;
				impulse.Y = 0.5f;
				impulse = impulse.Normalized();
				player.ApplyImpulseSafe(impulse * player.Mass * KickForce);
				player.PlayerUnconsciousComponent.SetUnconsciousFor(2f);
				HitSound.Play(root.GlobalPosition);
				_lastKickTime = Time.GetTicksMsec();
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
		return ComponentType.BatKickComponent;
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
