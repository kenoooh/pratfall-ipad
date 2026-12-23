using System;
using System.Collections.Generic;
using Godot;
using Godot.Collections;

[RequireComponent<PlayerAnimationComponent>]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractionComponent : Node3D, IComponent
{
	private static bool IsMobileRuntime => Game.IsRunningOnMobile || OS.GetName() == "Android" || OS.GetName() == "iOS";

	public enum InteractionType : byte
	{
		Interaction = 0,
		PrimaryAction = 1,
		Rotation = 3,
		RequestInteraction = 4,
		AnswerInteractionRequest = 5
	}

	private static readonly StringName IgnoreInteractCollisionName = new StringName("ignore_interact_collision");

	[Export(PropertyHint.None, "")]
	public Area3D InteractionArea;

	[Export(PropertyHint.None, "")]
	public InteractableHolderComponent InteractableHolder;

	[Export(PropertyHint.None, "")]
	public CollisionShape3D HoldingCollider;

	[Export(PropertyHint.None, "")]
	public CollisionShape3D InteractionAreaCollider;

	[Export(PropertyHint.None, "")]
	public bool CheckForObstructions = true;

	[Export(PropertyHint.None, "")]
	public float ThrowPowerPerSecondHeld = 20f;

	[Export(PropertyHint.None, "")]
	public float ThrowHeldMaxSeconds = 1f;

	[Export(PropertyHint.None, "")]
	public float ThrowHeldMinSeconds = 0.2f;

	[Export(PropertyHint.None, "")]
	public float GamepadInteractionRadius = 0.28f;

	[Export(PropertyHint.None, "")]
	public float MouseInteractionRadius = 0.112f;

	public Func<InteractableComponent, bool> CanDropInteractable;

	private InteractableComponent _lastInteractable;

	private double _currentInteractionDuration;

	private bool _waitForInteractionActionUp;

	private bool _isDroppingInput;

	private float _droppingInputHoldDuration;

	private float _primaryActionHoldDuration;

	private List<Area3D> _cachedInteractableOverlap = new List<Area3D>();

	private readonly List<Area3D> _cachedOverlappingAreas = new List<Area3D>();

	private Func<InteractableComponent, bool> _isNotHeldInteractableFilter;

	private readonly ButtonPromptOptions InteractButtonPrompt = new ButtonPromptOptions();

	private NetworkInteractionEvent _interactionEvent;

	private static readonly StringName InteractActionName = new StringName("interact");

	private readonly StringName NodeGroupDetailInteract = new StringName("interact_comparison");

	private IEntity __internalEntity;

	public bool IsEnabled { get; set; } = true;

	public InteractableComponent CurrentlyHeldInteractable => InteractableHolder.CurrentlyHeldInteractable;

	public InteractableComponent LookAtInteractable => _lastInteractable;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Ready()
	{
		base._Ready();
		InteractableHolderComponent interactableHolder = InteractableHolder;
		interactableHolder.OnHeldInteractableChanged = (Action<InteractableHolderComponent, InteractableComponent, InteractableComponent>)Delegate.Combine(interactableHolder.OnHeldInteractableChanged, (Action<InteractableHolderComponent, InteractableComponent, InteractableComponent>)delegate(InteractableHolderComponent holder, InteractableComponent oldInteractable, InteractableComponent newInteractable)
		{
			if (newInteractable.IsValid() || oldInteractable.IsValid())
			{
				Entity.PlayerAnimationComponent.PlayPickupOneShot();
			}
			Entity.PlayerAnimationComponent.SetHoldingItem(newInteractable.IsValid() ? newInteractable.GetEntity<Node3D>() : null);
			if (HoldingCollider.IsValid())
			{
				HoldingCollider.Disabled = !newInteractable.IsValid();
			}
			_primaryActionHoldDuration = 0f;
			_droppingInputHoldDuration = 0f;
			_isDroppingInput = false;
		});
		if (Entity.NetworkComponent.HasAuthority())
		{
			PlayerHudController.Instance.ClearInteraction();
		}
		UpdateInteractionAreaCollider();
	}

	public override void _EnterTree()
	{
		base._EnterTree();
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		InputManager.OnLastInputSourceChanged = (Action<InputSource>)Delegate.Combine(InputManager.OnLastInputSourceChanged, new Action<InputSource>(OnLastInputSourceChanged));
	}

	private void OnLastInputSourceChanged(InputSource obj)
	{
		UpdateInteractionAreaCollider();
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		InputManager.OnLastInputSourceChanged = (Action<InputSource>)Delegate.Remove(InputManager.OnLastInputSourceChanged, new Action<InputSource>(OnLastInputSourceChanged));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId != 100)
		{
			return;
		}
		NetworkInteractionEvent interactionEvent = eventData.GetEvent<NetworkInteractionEvent>();
		InteractableComponent interactable = interactionEvent.NetPath.GetNode<InteractableComponent>();
		if (!interactable.IsValid())
		{
			return;
		}
		switch ((InteractionType)(byte)interactionEvent.Type)
		{
		case InteractionType.Interaction:
			if (!interactable.CanBePickedUp)
			{
				Entity.PlayerAnimationComponent.PlayInteractOneShot();
			}
			interactable.TriggerInteraction(this);
			break;
		case InteractionType.PrimaryAction:
			interactable.TriggerPrimaryAction(this);
			break;
		case InteractionType.RequestInteraction:
			if (!interactable.HasTriggeredInteraction && LevelManager.Instance.NetworkComponent.HasAuthority())
			{
				interactable.HasTriggeredInteraction = true;
				SendInteractionNetworkMessage(interactable, InteractionType.AnswerInteractionRequest, interactionEvent.PlayerId);
			}
			break;
		case InteractionType.AnswerInteractionRequest:
			if (interactionEvent.PlayerId == Player.LocalPlayer.GetPlayerId())
			{
				StartInteractionInternal(interactable, comesFromNetwork: true);
			}
			break;
		case (InteractionType)2:
		case InteractionType.Rotation:
			break;
		}
	}

	private void UpdateInteractionAreaCollider()
	{
		if (!InteractionAreaCollider.IsValid() || InteractionAreaCollider.Shape is not CylinderShape3D interactionShape)
		{
			return;
		}
		// Touch has no mouse cursor. Use the more forgiving gamepad radius so
		// nearby mission objects and counters still show an interaction prompt.
		interactionShape.Radius = IsMobileRuntime || InputManager.IsInputSourceGamepad(InputManager.LastInputSource)
			? GamepadInteractionRadius
			: MouseInteractionRadius;
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		if (InputManager.IsCursorVisible || !Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		HandlePrimaryAndSecondaryInputOnHeldInteractable(delta);
		if (IsEnabled)
		{
			HandleRotationInput(delta);
			HandleInteractionInput(delta);
			HandleDropInteractableInput((float)delta);
		}
		else
		{
			if (_lastInteractable.IsValid())
			{
				_lastInteractable.IsHighlighted = false;
				_lastInteractable = null;
			}
			PlayerHudController.Instance.ThrowPowerProgressBar.Visible = false;
			PlayerHudController.Instance.InteractProgressBar.Visible = false;
			PlayerHudController.Instance.ClearInteraction();
			_droppingInputHoldDuration = 0f;
			_isDroppingInput = false;
		}
		PlayerHudController.Instance.PrimaryActionProgressBar.Visible = _primaryActionHoldDuration > 0f;
	}

	public override void _PhysicsProcess(double delta)
	{
		base._PhysicsProcess(delta);
		if (!InputManager.IsCursorVisible && Entity.NetworkComponent.HasAuthority() && IsEnabled)
		{
			UpdateLookAtInteractable();
		}
	}

	private void HandleDropInteractableInput(float delta)
	{
		if (InteractableHolder.IsHoldingItem && (CanDropInteractable == null || CanDropInteractable(InteractableHolder.CurrentlyHeldInteractable)))
		{
			bool isTrailerCamera = InputHelper.IsTrailerCameraActive();
			if (isTrailerCamera)
			{
				_isDroppingInput = false;
			}
			if (Input.IsActionJustPressed(InputActions.DropItem) && !isTrailerCamera)
			{
				_isDroppingInput = true;
				_droppingInputHoldDuration = 0f;
			}
			if (_isDroppingInput && Input.IsActionPressed(InputActions.DropItem))
			{
				_droppingInputHoldDuration += delta;
			}
			if (_isDroppingInput && Input.IsActionJustReleased(InputActions.DropItem))
			{
				_isDroppingInput = false;
				float throwPower = ThrowPowerPerSecondHeld * Mathf.Min(ThrowHeldMaxSeconds, _droppingInputHoldDuration);
				throwPower *= InteractableHolder.CurrentlyHeldInteractable.ThrowPowerMultiplier;
				bool isThrow = _droppingInputHoldDuration >= ThrowHeldMinSeconds;
				InteractableHolder.DropCurrentlyHeldInteractable(isThrow ? throwPower : 0f);
				if (isThrow)
				{
					float charge = Mathf.Min(_droppingInputHoldDuration, ThrowHeldMaxSeconds) / ThrowHeldMaxSeconds;
					VibrationHelper.Vibrate(0.2f, 0.2f + 0.4f * charge, 0.08f);
				}
				_droppingInputHoldDuration = 0f;
			}
		}
		else
		{
			_droppingInputHoldDuration = 0f;
		}
		bool showThrowPower = _droppingInputHoldDuration >= ThrowHeldMinSeconds;
		TextureProgressBar throwPowerBar = PlayerHudController.Instance.ThrowPowerProgressBar;
		throwPowerBar.Visible = showThrowPower;
		if (showThrowPower)
		{
			throwPowerBar.Value = (_droppingInputHoldDuration - ThrowHeldMinSeconds) / ThrowHeldMaxSeconds;
		}
	}

	private void HandleRotationInput(double delta)
	{
		InteractableComponent targetInteractable = _lastInteractable;
		if (targetInteractable == null || !Input.IsActionJustPressed(InputActions.Rotate))
		{
			return;
		}
		if (!targetInteractable.IsRotatable && targetInteractable.CurrentInteractableHolder.IsValid())
		{
			InteractableComponent interactable = Helper.GetChildOfType<InteractableComponent>(targetInteractable.CurrentInteractableHolder.GetParent());
			if (interactable.IsValid())
			{
				targetInteractable = interactable;
			}
		}
		if (targetInteractable.IsRotatable)
		{
			RequestRotation(targetInteractable);
		}
	}

	private void RequestRotation(InteractableComponent targetInteractable)
	{
		targetInteractable.Entity.NetworkComponent.RequestAuthority(delegate
		{
			if (targetInteractable.Entity.NetworkComponent.HasAuthority())
			{
				if (targetInteractable.IsNetworked)
				{
					SendInteractionNetworkMessage(targetInteractable, InteractionType.Rotation, 0);
				}
				targetInteractable.TriggerRotation(this);
			}
		});
	}

	public void TriggerPrimaryAction()
	{
		if (CurrentlyHeldInteractable.CanTriggerPrimaryAction == null || CurrentlyHeldInteractable.CanTriggerPrimaryAction(this, CurrentlyHeldInteractable))
		{
			if (CurrentlyHeldInteractable.IsNetworked)
			{
				SendInteractionNetworkMessage(CurrentlyHeldInteractable, InteractionType.PrimaryAction, 0);
			}
			CurrentlyHeldInteractable.TriggerPrimaryAction(this);
		}
	}

	private void HandlePrimaryAndSecondaryInputOnHeldInteractable(double delta)
	{
		if (!IsEnabled && InteractableHolder.IsHoldingItem && !InteractableHolder.CurrentlyHeldInteractable.UsableWhenDead)
		{
			return;
		}
		if (InteractableHolder.IsHoldingItem)
		{
			if (InteractableHolder.CurrentlyHeldInteractable.PrimaryActionHoldDuration > 0f)
			{
				if ((Input.IsActionPressed(InputActions.PrimaryAction) && !InputHelper.IsTrailerCameraActive()) || CurrentlyHeldInteractable.AutoPrimaryAction)
				{
					if (CurrentlyHeldInteractable.CanTriggerPrimaryAction != null && !CurrentlyHeldInteractable.CanTriggerPrimaryAction(this, CurrentlyHeldInteractable))
					{
						_primaryActionHoldDuration = 0f;
					}
					else
					{
						if (!(_primaryActionHoldDuration < CurrentlyHeldInteractable.PrimaryActionHoldDuration))
						{
							return;
						}
						if (CurrentlyHeldInteractable.PrimaryActionDurationTriggerOnStart && _primaryActionHoldDuration == 0f)
						{
							TriggerPrimaryAction();
						}
						_primaryActionHoldDuration += (float)delta;
						PlayerHudController.Instance.PrimaryActionProgressBar.Value = _primaryActionHoldDuration / CurrentlyHeldInteractable.PrimaryActionHoldDuration;
						if (_primaryActionHoldDuration >= CurrentlyHeldInteractable.PrimaryActionHoldDuration)
						{
							TriggerPrimaryAction();
							if (CurrentlyHeldInteractable.PrimaryActionDurationLooping)
							{
								_primaryActionHoldDuration -= CurrentlyHeldInteractable.PrimaryActionHoldDuration;
							}
						}
					}
				}
				else
				{
					_primaryActionHoldDuration = 0f;
				}
			}
			else if (Input.IsActionJustPressed(InputActions.PrimaryAction) && !InputHelper.IsTrailerCameraActive())
			{
				TriggerPrimaryAction();
			}
		}
		else
		{
			_primaryActionHoldDuration = 0f;
		}
	}

	private void HandleInteractionInput(double delta)
	{
		if (_lastInteractable.IsValid())
		{
			bool autoInteract = _lastInteractable.IsChest && SettingsManager.Current.Input.AutoOpenChest;
			if (InputHelper.IsInteractActionPressed() | autoInteract)
			{
				if ((!_waitForInteractionActionUp | autoInteract) && _lastInteractable.CanInteractWith(this))
				{
					double currentInteractionDuration = _currentInteractionDuration;
					_currentInteractionDuration += delta;
					bool startInteraction = _lastInteractable.HoldDuration <= 0f;
					if (currentInteractionDuration < (double)_lastInteractable.HoldDuration && _currentInteractionDuration >= (double)_lastInteractable.HoldDuration)
					{
						startInteraction = true;
					}
					PlayerHudController.Instance.InteractProgressBar.Visible = _lastInteractable.HoldDuration > 0f;
					PlayerHudController.Instance.InteractProgressBar.Value = _currentInteractionDuration / (double)_lastInteractable.HoldDuration;
					if (startInteraction)
					{
						StartInteraction(_lastInteractable);
						_waitForInteractionActionUp = true;
					}
				}
				else
				{
					PlayerHudController.Instance.InteractProgressBar.Visible = false;
				}
			}
			else
			{
				PlayerHudController.Instance.InteractProgressBar.Visible = false;
				_currentInteractionDuration = 0.0;
				_waitForInteractionActionUp = false;
			}
		}
		else
		{
			PlayerHudController.Instance.InteractProgressBar.Visible = false;
		}
	}

	public void UpdateLookAtInteractableHud()
	{
		if (_lastInteractable.IsValid())
		{
			PlayerHudController.Instance.UpdateInteraction(_lastInteractable.GetInteractableName(), _lastInteractable.GetDetailInteractableText != null, _lastInteractable.GetDetailInteractableText?.Invoke(this, _lastInteractable));
		}
	}

	private void UpdateLookAtInteractable()
	{
		if (_isNotHeldInteractableFilter == null)
		{
			_isNotHeldInteractableFilter = IsNotHeldInteractable;
		}
		InteractableComponent interactable = GetInteractableInRay(_isNotHeldInteractableFilter);
		if (interactable == _lastInteractable)
		{
			return;
		}
		if (_lastInteractable.IsValid())
		{
			_lastInteractable.IsHighlighted = false;
		}
		PlayerHudController.Instance.ClearInteraction();
		if (interactable != null)
		{
			PlayerHudController.Instance.UpdateInteraction(interactable.GetInteractableName(), interactable.GetDetailInteractableText != null, interactable.GetDetailInteractableText?.Invoke(this, interactable));
			if (interactable.LookAtButtonPrompt.IsValid())
			{
				PlayerHudController.Instance.UpdateInteractionButtonPrompt(interactable.LookAtButtonPrompt);
			}
			else if (interactable.CanBePickedUp || interactable.ShowPickupInteractionAnyways)
			{
				InteractButtonPrompt.Description = Localization.PickupText;
				InteractButtonPrompt.ActionName = InteractActionName;
				PlayerHudController.Instance.UpdateInteractionButtonPrompt(InteractButtonPrompt);
			}
		}
		if (interactable.IsValid())
		{
			interactable.IsHighlighted = true;
		}
		_lastInteractable = interactable;
		_currentInteractionDuration = 0.0;
	}

	private bool IsNotHeldInteractable(InteractableComponent interactable)
	{
		return interactable != CurrentlyHeldInteractable;
	}

	private void StartInteraction(InteractableComponent interactable)
	{
		if (interactable.RequestAuthorityOnInteraction)
		{
			interactable.Entity.NetworkComponent.RequestAuthority(delegate
			{
				if (interactable.Entity.NetworkComponent.HasAuthority())
				{
					StartInteractionInternal(interactable, comesFromNetwork: false);
				}
			});
		}
		else
		{
			StartInteractionInternal(interactable, comesFromNetwork: false);
		}
	}

	private void StartInteractionInternal(InteractableComponent interactable, bool comesFromNetwork)
	{
		if (!comesFromNetwork && interactable.IsNetworked && interactable.EnsureInteractionOnlyOnce)
		{
			if (interactable.HasTriggeredInteraction)
			{
				return;
			}
			if (!LevelManager.Instance.NetworkComponent.HasAuthority())
			{
				SendInteractionNetworkMessage(interactable, InteractionType.RequestInteraction, Player.LocalPlayer.GetPlayerId());
				return;
			}
		}
		if (interactable.IsNetworked)
		{
			SendInteractionNetworkMessage(interactable, InteractionType.Interaction, 0);
		}
		interactable.TriggerLocalInteraction(this);
		interactable.TriggerInteraction(this);
		if (interactable.CanBePickedUp)
		{
			InteractableHolder.PickupInteractable(interactable);
			VibrationHelper.Vibrate(0.25f, 0f, 0.05f);
		}
		else
		{
			Entity.PlayerAnimationComponent.PlayInteractOneShot();
		}
	}

	private InteractableComponent GetInteractableInRay(Func<InteractableComponent, bool> filter = null)
	{
		List<Area3D> results = _cachedOverlappingAreas;
		results.Clear();
		Array<Area3D> overlappingAreas = InteractionArea.GetOverlappingAreas();
		using ((Godot.Collections.Array?)overlappingAreas)
		{
			for (int i = 0; i < overlappingAreas.Count; i++)
			{
				Area3D area = overlappingAreas[i];
				if (area.IsValid())
				{
					results.Add(area);
				}
			}
		}
		_cachedInteractableOverlap.Clear();
		_cachedInteractableOverlap.EnsureCapacity(results.Count);
		Vector3 originPos = GetEntity<Node3D>().GlobalPosition;
		Vector3 holderPos = GetEntity<Player>().InteractableHolderComponent.HoldTransform.GlobalPosition;
		bool useDetailedComparison = false;
		foreach (Area3D item in results)
		{
			if (item.IsInGroup(NodeGroupDetailInteract))
			{
				useDetailedComparison = true;
				break;
			}
		}
		while (results.Count > 0)
		{
			float dist = float.MaxValue;
			int targetIndex = -1;
			for (int j = 0; j < results.Count; j++)
			{
				float newDist = 0f;
				newDist = ((!useDetailedComparison) ? (results[j].GlobalPosition - originPos).LengthSquared() : (results[j].GlobalPosition - holderPos).LengthSquared());
				if (newDist < dist)
				{
					dist = newDist;
					targetIndex = j;
				}
			}
			if (targetIndex >= 0 && targetIndex < results.Count)
			{
				_cachedInteractableOverlap.Add(results[targetIndex]);
				results.RemoveAt(targetIndex);
			}
			else
			{
				results.RemoveAt(0);
			}
		}
		foreach (Area3D result in _cachedInteractableOverlap)
		{
			if (result.IsValid() && result.GetParentNode3D() is InteractableComponent interactable && IsVisibleAsInteraction(interactable) && (filter == null || filter(interactable)) && IsInteractableUnobstructed(interactable, result))
			{
				return interactable;
			}
		}
		return null;
	}

	private bool IsVisibleAsInteraction(InteractableComponent interactable)
	{
		if (!interactable.IsVisibleAsInteraction(this))
		{
			return false;
		}
		if (InteractableHolder.CurrentlyHeldInteractable.IsValid() && Helper.IsParentOf(interactable, InteractableHolder.CurrentlyHeldInteractable.GetEntity<Node3D>()))
		{
			return false;
		}
		return true;
	}

	private bool IsInteractableUnobstructed(InteractableComponent interactable, Area3D hitArea)
	{
		if (!CheckForObstructions)
		{
			return true;
		}
		if (!interactable.CheckForObstructions)
		{
			return true;
		}
		PhysicsDirectSpaceState3D directSpaceState = GetWorld3D().DirectSpaceState;
		Vector3 from = GetEntity<Player>().Camera.GlobalPosition;
		Vector3 to = hitArea.GlobalPosition;
		BoxShape3D shape = new BoxShape3D
		{
			Size = new Vector3(0.05f, 0.05f, (to - from).Length())
		};
		Transform3D shapeXform = new Transform3D
		{
			Origin = (from + to) * 0.5f
		};
		shapeXform = ((!Vector3.Up.Cross((to - shapeXform.Origin).Normalized()).IsZeroApprox()) ? shapeXform.LookingAtSafe(to, Vector3.Up) : shapeXform.LookingAtSafe(to, Vector3.Forward));
		PhysicsShapeQueryParameters3D query = new PhysicsShapeQueryParameters3D
		{
			Shape = shape,
			Transform = shapeXform,
			CollisionMask = 4u,
			CollideWithBodies = true,
			CollideWithAreas = true
		};
		foreach (Dictionary result in directSpaceState.IntersectShape(query, 64))
		{
			if (result[Constants.ColliderKey].Obj is Node collider)
			{
				CollisionShape3D hitShape = GetCollisionShape(collider, (long)result[Constants.ShapeKey].Obj);
				if (hitShape != null && !hitShape.IsInGroup(IgnoreInteractCollisionName))
				{
					return false;
				}
			}
		}
		return true;
	}

	private CollisionShape3D GetCollisionShape(Node node, long index)
	{
		int currentIndex = 0;
		foreach (Node child in node.GetChildren())
		{
			if (child is CollisionShape3D shapeNode)
			{
				if (currentIndex == index)
				{
					return shapeNode;
				}
				currentIndex++;
			}
		}
		return null;
	}

	private void SendInteractionNetworkMessage(InteractableComponent interactable, InteractionType type, byte originId = 0)
	{
		_interactionEvent.NetPath = new NetworkPath(interactable, interactable.Entity.NetworkComponent);
		_interactionEvent.Type = (int)type;
		_interactionEvent.PlayerId = originId;
		Network.EventManager.SendEvent(Entity.NetworkComponent, 100, _interactionEvent, NetworkMessageSendOption.Reliable, "Constants.EventIdInteraction");
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.InteractionComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
