using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableHolderComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Node3D HoldTransform;

	[Export(PropertyHint.None, "")]
	public NodePath InteractableSlot_RightHand;

	[Export(PropertyHint.None, "")]
	public NodePath InteractableSlot_LeftHand;

	[Export(PropertyHint.None, "")]
	public bool SnapToTransform = true;

	[Export(PropertyHint.None, "")]
	public bool HasCollisionForHoldingObjects = true;

	[Export(PropertyHint.None, "")]
	public AudioClip ThrowItemSound;

	public Action<InteractableHolderComponent, InteractableComponent, InteractableComponent> OnHeldInteractableChanged;

	public Action<InteractableHolderComponent, InteractableComponent> OnDroppedInteractable;

	public Action<InteractableHolderComponent, InteractableComponent> OnBeforePickupInteractable;

	private static readonly StringName IgnoreInteractCollisionName = new StringName("ignore_interact_collision");

	private NetworkVarNode<InteractableComponent> _currentlyHeldInteractable = new NetworkVarNode<InteractableComponent>();

	private InteractableComponent _previousHeldInteractable;

	private IEntity __internalEntity;

	public InteractableComponent CurrentlyHeldInteractable => (InteractableComponent)_currentlyHeldInteractable.Value;

	public bool IsHoldingItem => CurrentlyHeldInteractable.IsValid();

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_currentlyHeldInteractable);
		_currentlyHeldInteractable.OnValueChanged += delegate(InteractableComponent interactable)
		{
			InteractableComponent previousHeldInteractable = _previousHeldInteractable;
			_previousHeldInteractable = interactable;
			OnHeldInteractableChanged?.Invoke(this, previousHeldInteractable, interactable);
		};
	}

	public void OverrideCurrentlyHeldInteractable(InteractableComponent interactableComponent)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			if (CurrentlyHeldInteractable.IsValid())
			{
				CurrentlyHeldInteractable.TriggerOnDisabled(this);
			}
			_currentlyHeldInteractable.ReferenceNetworkComponent = (interactableComponent.IsValid() ? interactableComponent.Entity.NetworkComponent : null);
			_currentlyHeldInteractable.Value = interactableComponent;
			if (interactableComponent.IsValid())
			{
				CurrentlyHeldInteractable.TriggerOnEnabled(this);
			}
		}
	}

	public void DropCurrentlyHeldInteractable(float throwPower = 0f)
	{
		InteractableComponent interactable = CurrentlyHeldInteractable;
		if (!interactable.IsValid() || !interactable.Entity.NetworkComponent.HasAuthority() || !interactable.IsValid())
		{
			return;
		}
		interactable.SetCurrentInteractableHolder(null, throwPower);
		IEntity entity = interactable.Entity;
		RigidBody3D rBody = entity as RigidBody3D;
		if (rBody == null)
		{
			return;
		}
		RigidBody3D root = GetEntity<RigidBody3D>();
		rBody.LinearVelocity = root.LinearVelocity;
		if (!(throwPower > 0f))
		{
			return;
		}
		Node3D holdTransform = HoldTransform;
		ThrowItemSound.Play(holdTransform.GlobalPosition);
		Vector3 impulse = holdTransform.GlobalTransform.Basis.Z * throwPower * rBody.Mass;
		rBody.ApplyCentralImpulseSafe(impulse);
		if (holdTransform.GlobalPosition.IsFinite())
		{
			rBody.GlobalPosition = holdTransform.GlobalPosition;
		}
		rBody.ResetPhysicsInterpolation();
		rBody.LookAtSafe(holdTransform.GlobalPosition - holdTransform.GlobalTransform.Basis.Z, Vector3.Up);
		if (rBody is RigidBody3DEntity rigidBody3DEntity)
		{
			rigidBody3DEntity.IgnoreNextIntegrateForces = true;
		}
		rBody.AddCollisionExceptionWith(GetEntity<Node3D>());
		WaitJob.Create(delegate
		{
			if (rBody.IsValid() && this.IsValid())
			{
				rBody.RemoveCollisionExceptionWith(GetEntity<Node3D>());
			}
		}, interactable.IgnoreCollisionOnThrowDuration);
		if (interactable.BrieflyShrinkColliderOnThrow)
		{
			List<(CollisionShape3D, Vector3)> shapesShrunk = new List<(CollisionShape3D, Vector3)>();
			Helper.IterateChildrenRecursively(interactable.GetEntity<Node3D>(), (Node node) => false, delegate(CollisionShape3D node)
			{
				shapesShrunk.Add((node, node.Scale));
				node.Scale = Vector3.One * 0.1f;
			});
			WaitJob.Create(delegate
			{
				if (interactable.IsValid())
				{
					foreach (var (collisionShape3D, scale) in shapesShrunk)
					{
						if (collisionShape3D.IsValid())
						{
							collisionShape3D.Scale = scale;
						}
					}
				}
			}, 0.5);
		}
		Entity.PlayerAnimationComponent.PlayThrowItem();
	}

	public void PickupInteractable(InteractableComponent interactable)
	{
		if (interactable.Entity.NetworkComponent.HasAuthority())
		{
			interactable.SetCurrentInteractableHolder(this);
		}
	}

	public void InternalDropInteractable(InteractableComponent interactable)
	{
		if (!interactable.IsValid())
		{
			return;
		}
		if (interactable.Entity.NetworkTransformComponent.IsValid())
		{
			interactable.Entity.NetworkTransformComponent.Enabled = true;
		}
		interactable.SetCollisionEnabled(enabled: true);
		LevelManager.GetActiveWorldRoot(out var levelMangerRoot);
		Node worldRoot = levelMangerRoot;
		if (interactable.IsPersistentObject)
		{
			worldRoot = LevelManager.Instance.PersistentWorldRoot;
		}
		if (!worldRoot.IsValid())
		{
			worldRoot = Game.RootNode;
		}
		Node3D node = interactable.GetEntity<Node3D>();
		node.Reparent(worldRoot);
		node.Scale = Vector3.One;
		if (HoldTransform.GlobalPosition.IsFinite())
		{
			node.GlobalPosition = HoldTransform.GlobalPosition;
		}
		if (Entity.NetworkComponent.HasAuthority())
		{
			if (_currentlyHeldInteractable.Value == interactable)
			{
				_currentlyHeldInteractable.ReferenceNetworkComponent = null;
				_currentlyHeldInteractable.Value = null;
			}
			else
			{
				OnDroppedInteractable?.Invoke(this, interactable);
			}
		}
	}

	public void InternalPickupInteractable(InteractableComponent interactable)
	{
		if (interactable.IsValid())
		{
			OnBeforePickupInteractable?.Invoke(this, interactable);
		}
		interactable.SetCollisionEnabled(enabled: false);
		if (!interactable.IsValid())
		{
			return;
		}
		if (interactable.Entity.NetworkTransformComponent.IsValid())
		{
			interactable.Entity.NetworkTransformComponent.Enabled = false;
		}
		Node3D interactableRoot = interactable.GetEntity<Node3D>();
		Node3D holdTransform = GetHoldTransformForSlotType(interactable.SlotType);
		interactableRoot.Reparent(holdTransform);
		if (SnapToTransform)
		{
			if (interactable.SocketTransform.IsValid())
			{
				Transform3D localTransform = interactableRoot.GlobalTransform.AffineInverse() * interactable.SocketTransform.GlobalTransform;
				Transform3D transform = holdTransform.GlobalTransform * localTransform.AffineInverse();
				if (transform.IsFinite())
				{
					interactableRoot.GlobalTransform = transform;
				}
			}
			else
			{
				interactableRoot.Position = Vector3.Zero;
				interactableRoot.Rotation = Vector3.Zero;
			}
		}
		List<InteractableColliderTrackingComponent> colliderTrackers = new List<InteractableColliderTrackingComponent>();
		List<InteractableColliderTrackingComponent> allTrackers = new List<InteractableColliderTrackingComponent>();
		Node3D root = Helper.GetParentOfType<Node3D>(this);
		Helper.IterateChildrenRecursively(interactableRoot, (Node node) => !(node is CollisionObject3D), delegate(CollisionShape3D shape)
		{
			InteractableColliderTrackingComponent item = CreateColliderCopyAndTracker(interactable, shape, root);
			colliderTrackers.Add(item);
			allTrackers.Add(item);
		});
		Helper.IterateParentsRecursively(interactableRoot.GetParent(), (Node node) => true, delegate(Node node)
		{
			InteractableComponent childOfType = Helper.GetChildOfType<InteractableComponent>(node);
			if (childOfType.IsValid() && childOfType.CurrentInteractableHolder.IsValid())
			{
				PhysicsBody3D parentOfType = Helper.GetParentOfType<PhysicsBody3D>(childOfType.CurrentInteractableHolder);
				foreach (InteractableColliderTrackingComponent current in colliderTrackers)
				{
					InteractableColliderTrackingComponent item = CreateColliderCopyAndTracker(childOfType, current.ShapeCopy, parentOfType);
					allTrackers.Add(item);
				}
			}
		});
		foreach (InteractableColliderTrackingComponent item2 in allTrackers)
		{
			item2.ShapeCopy.Disabled = !HasCollisionForHoldingObjects;
		}
		if (Entity.NetworkComponent.HasAuthority())
		{
			_currentlyHeldInteractable.ReferenceNetworkComponent = interactable.Entity.NetworkComponent;
			_currentlyHeldInteractable.Value = interactable;
		}
	}

	public Node3D GetHoldTransformForSlotType(InteractableSlotType slotType)
	{
		if (slotType == InteractableSlotType.LeftHand && InteractableSlot_LeftHand != null)
		{
			Node3D node = GetNode<Node3D>(InteractableSlot_LeftHand);
			if (node.IsValid())
			{
				return node;
			}
		}
		if (slotType == InteractableSlotType.RightHand && InteractableSlot_RightHand != null)
		{
			Node3D node2 = GetNode<Node3D>(InteractableSlot_RightHand);
			if (node2.IsValid())
			{
				return node2;
			}
		}
		return HoldTransform;
	}

	private InteractableColliderTrackingComponent CreateColliderCopyAndTracker(InteractableComponent interactable, CollisionShape3D shape, Node3D root)
	{
		CollisionShape3D shapeCopy = (CollisionShape3D)shape.Duplicate();
		root.AddChild(shapeCopy, forceReadableName: false, InternalMode.Disabled);
		if (shape.GlobalTransform.IsFinite())
		{
			shapeCopy.GlobalTransform = shape.GlobalTransform;
		}
		shapeCopy.AddToGroup(IgnoreInteractCollisionName);
		InteractableColliderTrackingComponent previousTracker = Helper.GetChildOfType(shape.GetParent(), (InteractableColliderTrackingComponent interactableColliderTrackingComponent) => interactableColliderTrackingComponent.ShapeCopy == shape);
		InteractableColliderTrackingComponent tracker = new InteractableColliderTrackingComponent
		{
			OriginalShape = shape,
			OriginalInteractable = interactable,
			ShapeCopy = shapeCopy,
			CurrentInteractable = interactable
		};
		if (previousTracker.IsValid())
		{
			tracker.OriginalShape = previousTracker.OriginalShape;
			tracker.OriginalInteractable = previousTracker.OriginalInteractable;
		}
		tracker.SimulatedParentNode = tracker.OriginalShape.GetParent() as Node3D;
		tracker.SimulatedLocalTransform = tracker.SimulatedParentNode.GlobalTransform.AffineInverse() * shape.GlobalTransform;
		tracker.SetupDropCallback();
		root.AddChild(tracker, forceReadableName: false, InternalMode.Disabled);
		return tracker;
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
		return ComponentType.InteractableHolderComponent;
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
