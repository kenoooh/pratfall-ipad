using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<ContactListenerComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class CollisionSoundComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public bool Enabled = true;

	[Export(PropertyHint.None, "")]
	public float VelocityThreshold = 0.9f;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		RigidBody3DEntity entity = GetEntity<RigidBody3DEntity>();
		entity.ContactMonitor = true;
		entity.MaxContactsReported = 3;
		ContactListenerComponent contactListenerComponent = entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Combine(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(HandleCollision));
	}

	private void HandleCollision(PhysicsContact contact)
	{
		RigidBody3DEntity root = GetEntity<RigidBody3DEntity>();
		IEntity otherEntity = contact.Body as IEntity;
		if (Enabled && PhysicsHelper.IsProperPhysicsCollision(contact, VelocityThreshold) && (otherEntity == null || !otherEntity.CollisionSoundComponent.IsValid() || contact.Body.GetInstanceId() <= root.GetInstanceId()))
		{
			GameplayTag tag1 = GetMaterialTag(Entity.GameplayTagComponent);
			GameplayTag tag2 = GameplayTags.Material_None;
			if (otherEntity != null && otherEntity.GameplayTagComponent.IsValid())
			{
				tag2 = GetMaterialTag(otherEntity.GameplayTagComponent);
			}
			CollisionSoundEntry soundEntry = CollisionSoundManager.Instance.GetSoundEntryFor(tag1, tag2);
			AudioStream sound = CollisionSoundManager.Instance.GenericCollisionSound;
			if (soundEntry != null)
			{
				sound = soundEntry.Sound;
			}
			AudioManager.Instance.PlaySound(sound, contact.Position, new AudioManagerPlayOptions
			{
				BusName = Constants.BusNameEffects
			});
		}
	}

	private GameplayTag GetMaterialTag(GameplayTagComponent tagComponent)
	{
		if (CollisionSoundManager.Instance.IsValid() && CollisionSoundManager.Instance.MaterialTags != null)
		{
			GameplayTag[] materialTags = CollisionSoundManager.Instance.MaterialTags;
			foreach (GameplayTag tag in materialTags)
			{
				if (tagComponent.HasTag(tag))
				{
					return tag;
				}
			}
		}
		return GameplayTags.Material_None;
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
		return ComponentType.CollisionSoundComponent;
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
