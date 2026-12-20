using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class StickyComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableComponent;

	[Export(PropertyHint.None, "")]
	public bool AlignOnStick;

	[Export(PropertyHint.None, "")]
	public bool OnlyStickyAfterThrow = true;

	[Export(PropertyHint.None, "")]
	public bool FakeReparentToStuckObject = true;

	[Export(PropertyHint.None, "")]
	public bool KillOnStick;

	[Export(PropertyHint.None, "")]
	public bool DisableColliderOnStick = true;

	[Export(PropertyHint.None, "")]
	public AudioClip StickSound;

	[Export(PropertyHint.None, "")]
	public GameplayTag GameEventTagOnStick;

	public Action<Node3D> OnStuckToObject;

	public Action<StickyComponent, PhysicsContact> OnStuck;

	private bool _thrown;

	private Transform3D _localStuckTransform;

	private Node3D _stuckToObject;

	private NetworkVarBool _isStuck = new NetworkVarBool();

	private List<CollisionShape3D> _disabledCollisionShapes = new List<CollisionShape3D>();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_isStuck);
		_isStuck.OnValueChanged += delegate(bool b)
		{
			if (b && DisableColliderOnStick)
			{
				Helper.IterateChildrenRecursively(GetEntity<Node3D>(), (Node n) => false, delegate(CollisionShape3D collider)
				{
					if (!collider.Disabled)
					{
						collider.Disabled = true;
						_disabledCollisionShapes.Add(collider);
					}
				});
			}
			else if (!b && DisableColliderOnStick)
			{
				foreach (CollisionShape3D disabledCollisionShape in _disabledCollisionShapes)
				{
					disabledCollisionShape.Disabled = false;
				}
				_disabledCollisionShapes.Clear();
			}
		};
	}

	public void OnStart()
	{
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Combine(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
		if (InteractableComponent.IsValid())
		{
			InteractableComponent interactableComponent = InteractableComponent;
			interactableComponent.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Combine(interactableComponent.OnDropped, new Action<InteractableComponent, InteractableHolderComponent, bool>(OnDropped));
			InteractableComponent interactableComponent2 = InteractableComponent;
			interactableComponent2.OnPickedUp = (Action<InteractableComponent, InteractableHolderComponent>)Delegate.Combine(interactableComponent2.OnPickedUp, new Action<InteractableComponent, InteractableHolderComponent>(OnPickedUp));
		}
	}

	public void OnDestroy()
	{
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Remove(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
		if (InteractableComponent.IsValid())
		{
			InteractableComponent interactableComponent = InteractableComponent;
			interactableComponent.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Remove(interactableComponent.OnDropped, new Action<InteractableComponent, InteractableHolderComponent, bool>(OnDropped));
			InteractableComponent interactableComponent2 = InteractableComponent;
			interactableComponent2.OnPickedUp = (Action<InteractableComponent, InteractableHolderComponent>)Delegate.Remove(interactableComponent2.OnPickedUp, new Action<InteractableComponent, InteractableHolderComponent>(OnPickedUp));
		}
	}

	public override void _Process(double delta)
	{
		if (_stuckToObject.IsValid() && _stuckToObject.IsInsideTree())
		{
			Node3D root = GetEntity<Node3D>();
			Transform3D transform = _stuckToObject.GlobalTransform * _localStuckTransform;
			if (transform.IsFinite())
			{
				root.GlobalTransform = transform;
			}
		}
	}

	private void OnDropped(InteractableComponent interactable, InteractableHolderComponent holder, bool wasThrown)
	{
		if (wasThrown)
		{
			_thrown = true;
		}
		else
		{
			_thrown = false;
		}
	}

	private void OnPickedUp(InteractableComponent arg1, InteractableHolderComponent arg2)
	{
		_stuckToObject = null;
		if (Entity.NetworkComponent.HasAuthority())
		{
			_isStuck.Value = false;
		}
	}

	private void OnNewContact(PhysicsContact obj)
	{
		RigidBody3DEntity root = GetEntity<RigidBody3DEntity>();
		if ((OnlyStickyAfterThrow && !_thrown) || (obj.Body.IsValid() && obj.Body.CollisionLayer == 16))
		{
			return;
		}
		_isStuck.Value = true;
		StickSound.Play(obj.Position);
		if (AlignOnStick && _thrown)
		{
			root.GlobalPosition = obj.Position;
			root.LookAtSafe(obj.Position + obj.Normal, Vector3.Up);
			root.Freeze = true;
		}
		else
		{
			root.Freeze = true;
		}
		OnStuck?.Invoke(this, obj);
		if (root.Freeze && FakeReparentToStuckObject && !_stuckToObject.IsValid())
		{
			_stuckToObject = obj.Body;
			if (_stuckToObject.IsValid())
			{
				_localStuckTransform = _stuckToObject.GlobalTransform.AffineInverse() * root.GlobalTransform;
				OnStuckToObject?.Invoke(_stuckToObject);
				if (GameEventTagOnStick.IsValid())
				{
					GameEventBus.Instance.SendEvent(GameEventTagOnStick, new GameEvent<IEntity, Node3D>(Entity, _stuckToObject));
				}
			}
		}
		if (KillOnStick)
		{
			Entity.DeathComponent.Kill();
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
		return ComponentType.StickyComponent;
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
