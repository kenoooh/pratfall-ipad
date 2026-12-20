using System;
using System.Collections.Generic;
using Godot;
using Godot.Collections;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableComponent : Node3D, IComponent
{
	private static bool LoggingEnabled;

	[Export(PropertyHint.None, "")]
	public bool IsNetworked = true;

	[Export(PropertyHint.None, "")]
	public Node3D SocketTransform;

	[Export(PropertyHint.None, "")]
	public InteractableSlotType SlotType;

	[Export(PropertyHint.None, "")]
	public bool IsGun;

	[Export(PropertyHint.None, "")]
	public bool IsChest;

	[Export(PropertyHint.None, "")]
	public string InteractableName;

	[Export(PropertyHint.None, "")]
	public LocalizedString LocalizedInteractableName;

	[Export(PropertyHint.None, "")]
	public float HoldDuration;

	[Export(PropertyHint.None, "")]
	public bool AutoPrimaryAction;

	[Export(PropertyHint.None, "")]
	public float PrimaryActionHoldDuration;

	[Export(PropertyHint.None, "")]
	public bool PrimaryActionDurationLooping;

	[Export(PropertyHint.None, "")]
	public bool PrimaryActionDurationTriggerOnStart;

	[Export(PropertyHint.None, "")]
	public bool IsInteractable = true;

	[Export(PropertyHint.None, "")]
	public bool IsRotatable;

	[Export(PropertyHint.None, "")]
	public bool CanBePickedUp;

	[Export(PropertyHint.None, "")]
	public bool ShowPickupInteractionAnyways;

	[Export(PropertyHint.None, "")]
	public bool BrieflyShrinkColliderOnThrow;

	[Export(PropertyHint.None, "")]
	public bool RequestAuthorityOnInteraction;

	[Export(PropertyHint.None, "")]
	public bool EnsureInteractionOnlyOnce;

	[Export(PropertyHint.None, "")]
	public bool CheckForObstructions;

	[Export(PropertyHint.None, "")]
	public bool ShowOutline = true;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D[] OutlineOverrideMeshes;

	[Export(PropertyHint.None, "")]
	public float OutlineThickness = 0.02f;

	[Export(PropertyHint.None, "")]
	public bool SnapToGroundOnDrop;

	[Export(PropertyHint.None, "")]
	public uint SnapGroundCollisionMask = 5u;

	[Export(PropertyHint.None, "")]
	public float SnapToGroundOffset = 0.2f;

	[Export(PropertyHint.None, "")]
	public bool IsPersistentObject;

	[Export(PropertyHint.None, "")]
	public bool IsHeavyObject;

	[Export(PropertyHint.None, "")]
	public float ThrowPowerMultiplier = 1f;

	[Export(PropertyHint.None, "")]
	public bool UsableWhenDead;

	[Export(PropertyHint.None, "")]
	public float IgnoreCollisionOnThrowDuration = 0.5f;

	[ExportGroup("Button Prompts", "")]
	[Export(PropertyHint.None, "")]
	public bool HoldingPromptThrow;

	[Export(PropertyHint.None, "")]
	public bool HoldingPromptUse;

	[Export(PropertyHint.None, "")]
	public ButtonPromptOptions[] HoldingButtonPrompts;

	[Export(PropertyHint.None, "")]
	public ButtonPromptOptions LookAtButtonPrompt;

	[ExportGroup("Audio", "")]
	[Export(PropertyHint.None, "")]
	public AudioClip InteractSound;

	[Export(PropertyHint.None, "")]
	public float InteractSoundUnitSize = 1f;

	[Export(PropertyHint.None, "")]
	public AudioClip PrimaryActionSound;

	[Export(PropertyHint.None, "")]
	public float PrimaryActionSoundUnitSize = 1f;

	[Export(PropertyHint.None, "")]
	public AudioClip PickupSound;

	[Export(PropertyHint.None, "")]
	public float PickupSoundUnitSize = 1f;

	[Export(PropertyHint.None, "")]
	public AudioClip DropSound;

	[Export(PropertyHint.None, "")]
	public float DropSoundUnitSize = 1f;

	public bool HasTriggeredInteraction;

	public Action<InteractionComponent, InteractableComponent> OnLocalInteraction;

	public Action<InteractionComponent, InteractableComponent> OnInteraction;

	public Func<InteractionComponent, InteractableComponent, bool> CanInteractCondition;

	public Func<InteractionComponent, InteractableComponent, bool> IsVisibleAsInteractionCondition;

	public Func<InteractionComponent, InteractableComponent, string> GetDetailInteractableText;

	public Action<InteractableComponent, InteractableHolderComponent> OnPickedUp;

	public Action<InteractableComponent, InteractableHolderComponent, bool> OnDropped;

	public Func<InteractionComponent, InteractableComponent, bool> CanTriggerPrimaryAction;

	public Action<InteractionComponent, InteractableComponent> OnPrimaryAction;

	public Action<InteractableComponent, InteractableHolderComponent> OnDisabled;

	public Action<InteractableComponent, InteractableHolderComponent> OnEnabled;

	public Action<InteractableComponent, InteractableHolderComponent> OnCurrentInteractablHolderChanged;

	public Action<InteractionComponent, InteractableComponent> OnRotation;

	private bool _isHighlighted;

	private List<MeshInstance3D> _outlineMeshes = new List<MeshInstance3D>();

	private NetworkVarNode<InteractableHolderComponent> _currentInteractableHolder = new NetworkVarNode<InteractableHolderComponent>();

	private InteractableHolderComponent _previousInteractableHolder;

	private NetworkVarFloat _throwPower = new NetworkVarFloat();

	private uint _initialCollisionLayer;

	private uint _initialCollisionMask;

	private float _initialGravity;

	private StandardMaterial3D _outlineMaterialStencil;

	private ShaderMaterial _outlineMaterialNoStencil;

	public readonly StringName IgnoreHighlightNodeGroup = new StringName("ignore_highlight");

	public readonly StringName OutlineSizeStringName = new StringName("outline_size");

	public readonly StringName OutlineColorStringName = new StringName("outline_color");

	private IEntity __internalEntity;

	public InteractableHolderComponent CurrentInteractableHolder => (InteractableHolderComponent)_currentInteractableHolder.Value;

	public bool IsHighlighted
	{
		get
		{
			return _isHighlighted;
		}
		set
		{
			if (_isHighlighted != value)
			{
				_isHighlighted = value;
				UpdateHighlight();
			}
		}
	}

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public string GetInteractableName()
	{
		if (LocalizedInteractableName.IsValid())
		{
			return LocalizedInteractableName.GetLocalizedValue();
		}
		return InteractableName;
	}

	public bool GetIsCurrentlyBeeingHeld(bool needsToBeVisible = true)
	{
		if (CurrentInteractableHolder.IsValid())
		{
			if (!needsToBeVisible)
			{
				return true;
			}
			return CurrentInteractableHolder.CurrentlyHeldInteractable == this;
		}
		return false;
	}

	public void SetCollisionEnabled(bool enabled)
	{
		if (Entity is PhysicsBody3D rbody)
		{
			rbody.CollisionLayer = (enabled ? _initialCollisionLayer : 0u);
			rbody.CollisionMask = (enabled ? _initialCollisionMask : 0u);
		}
		if (Entity is RigidBody3D rigidBody)
		{
			rigidBody.GravityScale = (enabled ? _initialGravity : 0f);
			rigidBody.Freeze = !enabled;
			if (!enabled)
			{
				rigidBody.LinearVelocity = Vector3.Zero;
				rigidBody.AngularVelocity = Vector3.Zero;
			}
		}
	}

	public override void _EnterTree()
	{
		RegisterComponent();
	}

	public override void _Ready()
	{
		if (Entity is PhysicsBody3D pbody)
		{
			_initialCollisionLayer = pbody.CollisionLayer;
			_initialCollisionMask = pbody.CollisionMask;
		}
		if (Entity is RigidBody3D rigidBody)
		{
			_initialGravity = rigidBody.GravityScale;
		}
		Entity.NetworkComponent.RegisterVar(_throwPower);
		Entity.NetworkComponent.RegisterVar(_currentInteractableHolder);
		_currentInteractableHolder.OnValueChanged += delegate(InteractableHolderComponent component)
		{
			if (_previousInteractableHolder.IsValid())
			{
				_previousInteractableHolder.InternalDropInteractable(this);
				TriggerOnDropped(_previousInteractableHolder, (float)_throwPower > 0f);
			}
			_previousInteractableHolder = component;
			if (component.IsValid())
			{
				component.InternalPickupInteractable(this);
				TriggerOnPickedUp(component);
			}
			OnCurrentInteractablHolderChanged?.Invoke(this, component);
		};
		if (ShowOutline)
		{
			_outlineMaterialStencil = GD.Load<StandardMaterial3D>("res://materials/interactable_outline_overlay.tres");
			_outlineMaterialNoStencil = GD.Load<ShaderMaterial>("res://assets/materials/outline_material.tres");
		}
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnAuthorityRequested = (NetworkComponent.AuthorityRequestCallback)Delegate.Combine(networkComponent.OnAuthorityRequested, (NetworkComponent.AuthorityRequestCallback)delegate
		{
			if (!CurrentInteractableHolder.IsValid())
			{
				return true;
			}
			if (GetIsCurrentlyBeeingHeld(needsToBeVisible: false))
			{
				if (CurrentInteractableHolder.Entity.NetworkComponent.HasAuthority())
				{
					CurrentInteractableHolder.InternalDropInteractable(this);
				}
				return true;
			}
			return false;
		});
	}

	public void SetCurrentInteractableHolder(InteractableHolderComponent holder, float throwPower = 0f)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_throwPower.Value = throwPower;
			if (holder.IsValid())
			{
				_currentInteractableHolder.ReferenceNetworkComponent = holder.Entity.NetworkComponent;
			}
			else
			{
				_currentInteractableHolder.ReferenceNetworkComponent = null;
			}
			_currentInteractableHolder.Value = holder;
		}
	}

	public bool IsVisibleAsInteraction(InteractionComponent interactionComponent)
	{
		if (IsInteractable && (IsVisibleAsInteractionCondition == null || IsVisibleAsInteractionCondition(interactionComponent, this)))
		{
			return true;
		}
		return false;
	}

	public bool CanInteractWith(InteractionComponent interactionComponent)
	{
		if (IsInteractable && (CanInteractCondition == null || CanInteractCondition(interactionComponent, this)))
		{
			return true;
		}
		return false;
	}

	public void TriggerLocalInteraction(InteractionComponent interactionComponent)
	{
		_ = LoggingEnabled;
		OnLocalInteraction?.Invoke(interactionComponent, this);
	}

	public void TriggerInteraction(InteractionComponent interactionComponent)
	{
		HasTriggeredInteraction = true;
		_ = LoggingEnabled;
		InteractSound.Play(GetEntity<Node3D>().GlobalPosition);
		OnInteraction?.Invoke(interactionComponent, this);
	}

	public void TriggerOnPickedUp(InteractableHolderComponent interactableHolderComponent)
	{
		_ = LoggingEnabled;
		if (interactableHolderComponent.Entity.NetworkComponent.HasAuthority())
		{
			if (PickupSound.IsValid())
			{
				PickupSound.Play(GetEntity<Node3D>().GlobalPosition);
			}
			else
			{
				CollisionSoundManager.Instance.GenericPickupSound.Play(GetEntity<Node3D>().GlobalPosition);
			}
		}
		OnPickedUp?.Invoke(this, interactableHolderComponent);
	}

	public void TriggerOnDropped(InteractableHolderComponent interactableHolderComponent, bool wasThrown)
	{
		_ = LoggingEnabled;
		if (interactableHolderComponent.Entity.NetworkComponent.HasAuthority())
		{
			if (DropSound.IsValid())
			{
				DropSound.Play(GetEntity<Node3D>().GlobalPosition);
			}
			else
			{
				CollisionSoundManager.Instance.GenericDropSound.Play(GetEntity<Node3D>().GlobalPosition);
			}
		}
		if (SnapToGroundOnDrop && !wasThrown)
		{
			SnapToGround();
		}
		OnDropped?.Invoke(this, interactableHolderComponent, wasThrown);
	}

	public void TriggerRotation(InteractionComponent interactionComponent)
	{
		_ = LoggingEnabled;
		OnRotation?.Invoke(interactionComponent, this);
	}

	private void UpdateHighlight()
	{
		if (!ShowOutline)
		{
			return;
		}
		if (IsHighlighted)
		{
			if (Game.Platform.IsSupportingStencilShaders())
			{
				if (OutlineOverrideMeshes != null && OutlineOverrideMeshes.Length != 0)
				{
					MeshInstance3D[] outlineOverrideMeshes = OutlineOverrideMeshes;
					foreach (MeshInstance3D outlineOverrideMesh in outlineOverrideMeshes)
					{
						_outlineMaterialStencil.StencilOutlineThickness = OutlineThickness / outlineOverrideMesh.GetGlobalBasis().Scale.Length();
						outlineOverrideMesh.SetMaterialOverlay(_outlineMaterialStencil);
					}
					return;
				}
				Helper.IterateChildrenRecursively(GetParent(), delegate(Node node)
				{
					if (node is PhysicsBody3D)
					{
						return false;
					}
					return (!(node.GetParent() is MeshInstance3D) || node is MeshInstance3D) ? true : false;
				}, delegate(MeshInstance3D node)
				{
					if (!node.IsInGroup(IgnoreHighlightNodeGroup))
					{
						_outlineMaterialStencil.StencilOutlineThickness = OutlineThickness / node.GetGlobalBasis().Scale.Length();
						node.SetMaterialOverlay(_outlineMaterialStencil);
					}
				});
				return;
			}
			if (_outlineMeshes.Count == 0)
			{
				List<MeshInstance3D> meshesToCopy = new List<MeshInstance3D>();
				if (OutlineOverrideMeshes != null && OutlineOverrideMeshes.Length != 0)
				{
					meshesToCopy.AddRange(OutlineOverrideMeshes);
				}
				else
				{
					Helper.IterateChildrenRecursively(GetParent(), delegate(Node node)
					{
						if (node is PhysicsBody3D)
						{
							return false;
						}
						return (!(node.GetParent() is MeshInstance3D) || node is MeshInstance3D) ? true : false;
					}, delegate(MeshInstance3D node)
					{
						if (!node.IsInGroup(IgnoreHighlightNodeGroup))
						{
							if (Game.Platform.IsSupportingStencilShaders())
							{
								_outlineMaterialStencil.StencilOutlineThickness = OutlineThickness / node.GetGlobalBasis().Scale.Length();
								node.SetMaterialOverlay(_outlineMaterialStencil);
							}
							else
							{
								meshesToCopy.Add(node);
							}
						}
					});
				}
				foreach (MeshInstance3D meshInstance3D in meshesToCopy)
				{
					if (meshInstance3D.IsValid())
					{
						MeshInstance3D copy = new MeshInstance3D();
						if (meshInstance3D.Mesh.IsValid())
						{
							copy.Mesh = (Mesh)meshInstance3D.Mesh.Duplicate();
						}
						copy.Position = meshInstance3D.Position;
						copy.Rotation = meshInstance3D.Rotation;
						copy.Scale = meshInstance3D.Scale;
						copy.Visible = meshInstance3D.Visible;
						meshInstance3D.AddChild(copy, forceReadableName: false, InternalMode.Disabled);
						copy.Position = Vector3.Zero;
						copy.Rotation = Vector3.Zero;
						copy.Scale = Vector3.One;
						for (int i2 = 0; i2 < copy.GetSurfaceOverrideMaterialCount(); i2++)
						{
							ShaderMaterial mat = (ShaderMaterial)_outlineMaterialNoStencil.Duplicate();
							mat.SetShaderParameter(OutlineSizeStringName, 7f / copy.GlobalTransform.Basis.Scale.X);
							mat.SetShaderParameter(OutlineColorStringName, Colors.White);
							copy.SetSurfaceOverrideMaterial(i2, mat);
						}
						_outlineMeshes.Add(copy);
					}
				}
			}
			{
				foreach (MeshInstance3D meshInstance3D2 in _outlineMeshes)
				{
					if (meshInstance3D2.IsValid())
					{
						meshInstance3D2.Visible = true;
					}
				}
				return;
			}
		}
		if (Game.Platform.IsSupportingStencilShaders())
		{
			if (OutlineOverrideMeshes != null && OutlineOverrideMeshes.Length != 0)
			{
				MeshInstance3D[] outlineOverrideMeshes = OutlineOverrideMeshes;
				for (int i = 0; i < outlineOverrideMeshes.Length; i++)
				{
					outlineOverrideMeshes[i].SetMaterialOverlay(null);
				}
				return;
			}
			Helper.IterateChildrenRecursively(GetParent(), delegate(Node node)
			{
				if (node is PhysicsBody3D)
				{
					return false;
				}
				return (!(node.GetParent() is MeshInstance3D) || node is MeshInstance3D) ? true : false;
			}, delegate(MeshInstance3D node)
			{
				if (!node.IsInGroup(IgnoreHighlightNodeGroup))
				{
					node.SetMaterialOverlay(null);
				}
			});
			return;
		}
		foreach (MeshInstance3D meshInstance3D3 in _outlineMeshes)
		{
			if (meshInstance3D3.IsValid())
			{
				meshInstance3D3.Visible = false;
			}
		}
	}

	private void SnapToGround()
	{
		PhysicsDirectSpaceState3D directSpaceState = GetWorld3D().DirectSpaceState;
		PhysicsRayQueryParameters3D rayQuery = new PhysicsRayQueryParameters3D
		{
			From = GetEntity<Node3D>().GlobalPosition,
			To = GetEntity<Node3D>().GlobalPosition + Vector3.Down * 10f,
			CollisionMask = SnapGroundCollisionMask
		};
		Dictionary result = directSpaceState.IntersectRay(rayQuery);
		if (result.Count > 0)
		{
			Vector3 hitPoint = (Vector3)result[Constants.PositionVariantKey];
			GetEntity<Node3D>().GlobalPosition = hitPoint + Vector3.Up * SnapToGroundOffset;
		}
	}

	public void TriggerPrimaryAction(InteractionComponent interactionComponent)
	{
		PrimaryActionSound.Play(GetEntity<Node3D>().GlobalPosition);
		OnPrimaryAction?.Invoke(interactionComponent, this);
	}

	public void TriggerOnEnabled(InteractableHolderComponent interactableHolder)
	{
		OnEnabled?.Invoke(this, interactableHolder);
	}

	public void TriggerOnDisabled(InteractableHolderComponent interactableHolder)
	{
		OnDisabled?.Invoke(this, interactableHolder);
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.InteractableComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
