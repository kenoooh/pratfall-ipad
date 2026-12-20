using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableBounceComponent : Node, IComponent, ILifecycleHandler
{
	[ExportCategory("Mappings")]
	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableComponent;

	[Export(PropertyHint.None, "")]
	public RigidBody3D RigidBody3D;

	[Export(PropertyHint.None, "")]
	public AudioClip BounceSound;

	[Export(PropertyHint.None, "")]
	public float SoundVelocityThreshold = 1f;

	[ExportCategory("Settings")]
	[Export(PropertyHint.None, "")]
	public float TargetBounce;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy ChangeBounceActivation;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy ResetBounceActivation;

	[Export(PropertyHint.None, "")]
	public ActivationStrategy EnableBounceSoundActivation;

	private float _startBounce;

	private bool _playSoundOnContact;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		if (RigidBody3D.PhysicsMaterialOverride != null)
		{
			_startBounce = RigidBody3D.GetPhysicsMaterialOverride().GetBounce();
			RigidBody3D.PhysicsMaterialOverride = (PhysicsMaterial)RigidBody3D.PhysicsMaterialOverride.Duplicate();
		}
		else
		{
			RigidBody3D.PhysicsMaterialOverride = new PhysicsMaterial();
			_startBounce = 0f;
		}
		ChangeBounceActivation = ChangeBounceActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			RigidBody3D.GetPhysicsMaterialOverride().SetBounce(TargetBounce);
		});
		ResetBounceActivation = ResetBounceActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			RigidBody3D.GetPhysicsMaterialOverride().SetBounce(_startBounce);
		});
		EnableBounceSoundActivation = EnableBounceSoundActivation.Instantiate(Entity, InteractableComponent, delegate
		{
			_playSoundOnContact = true;
		});
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Combine(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
	}

	public void OnDestroy()
	{
		ChangeBounceActivation.CleanupIfNotNull();
		ResetBounceActivation.CleanupIfNotNull();
		EnableBounceSoundActivation.CleanupIfNotNull();
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Remove(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
	}

	private void OnNewContact(PhysicsContact obj)
	{
		if (_playSoundOnContact && obj.Velocity.Length() >= SoundVelocityThreshold)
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
		return ComponentType.InteractableBounceComponent;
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
