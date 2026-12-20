using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerBuffComponent_BouncyPlayer : PlayerBuffComponentBase, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public float Bounce = 0.5f;

	[Export(PropertyHint.None, "")]
	public Node3D Shoes;

	[Export(PropertyHint.None, "")]
	public float SoundVelocityThreshold = 1f;

	[Export(PropertyHint.None, "")]
	public AudioClip BounceSound;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Ready()
	{
		RegisterNetworkVars(Entity);
	}

	public void OnStart()
	{
		RegisterEvents();
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Combine(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
	}

	public void OnDestroy()
	{
		UnregisterEvents();
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Remove(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
	}

	protected override void OnEffectStart()
	{
		GetEntity<Player>().FirstPersonMovementComponent.PhysicsMaterial.Bounce = Bounce;
		Shoes.SetVisible(visible: true);
	}

	protected override void OnEffectEnd()
	{
		GetEntity<Player>().FirstPersonMovementComponent.PhysicsMaterial.Bounce = 0f;
		Shoes.SetVisible(visible: false);
	}

	private void OnNewContact(PhysicsContact obj)
	{
		if (base.IsEnabled && obj.Velocity.Length() >= SoundVelocityThreshold)
		{
			BounceSound.Play(obj.Position);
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
		return ComponentType.PlayerBuffComponent_BouncyPlayer;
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
