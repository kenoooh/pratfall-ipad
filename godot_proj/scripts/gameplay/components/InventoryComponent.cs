#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InventoryComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Texture2D PlaceholderIcon;

	[Export(PropertyHint.None, "")]
	public bool HandleInput = true;

	[Export(PropertyHint.None, "")]
	public bool DropInventoryOnDeath = true;

	[Export(PropertyHint.None, "")]
	public AudioClip SwitchItemSound;

	public Func<int, bool> ShouldClearSlot;

	public Func<int, bool> ShouldSetSlotInteractable;

	public Func<int, bool> CanSelectSlotAt;

	public Action OnInventoryChanged;

	private NetworkVarInt _currentSelectedSlot = new NetworkVarInt(-1);

	private NetworkVarNode<Node3D> _interactableSlot0 = new NetworkVarNode<Node3D>();

	private NetworkVarNode<Node3D> _interactableSlot1 = new NetworkVarNode<Node3D>();

	private NetworkVarNode<Node3D> _interactableSlot2 = new NetworkVarNode<Node3D>();

	private NetworkVarNode<Node3D> _interactableSlot3 = new NetworkVarNode<Node3D>();

	private NetworkVarNode<Node3D> _interactableSlot4 = new NetworkVarNode<Node3D>();

	private int _slotCount = 4;

	private int _handSlotIndex = 3;

	private bool[] _hadValidItem;

	private static readonly StringName DropItemActionName = new StringName("drop_item");

	private static readonly StringName PrimaryActionName = new StringName("primary_action");

	private IEntity __internalEntity;

	public int CurrentSelectedSlot => _currentSelectedSlot.Value;

	public int SlotCount => _slotCount;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		_hadValidItem = new bool[_slotCount];
		Entity.NetworkComponent.RegisterVar(_interactableSlot0);
		Entity.NetworkComponent.RegisterVar(_interactableSlot1);
		Entity.NetworkComponent.RegisterVar(_interactableSlot2);
		Entity.NetworkComponent.RegisterVar(_interactableSlot3);
		Entity.NetworkComponent.RegisterVar(_interactableSlot4);
		Entity.NetworkComponent.RegisterVar(_currentSelectedSlot);
		_currentSelectedSlot.OnValueChanged += delegate
		{
			Node3D entity = GetEntity<Node3D>();
			if (Entity.NetworkComponent.HasAuthority())
			{
				SwitchItemSound.Play(entity.GlobalPosition);
			}
			UpdateCurrentSelectedSlot();
			OnInventoryChanged?.Invoke();
		};
		InteractableHolderComponent interactableHolderComponent = Entity.InteractableHolderComponent;
		interactableHolderComponent.OnHeldInteractableChanged = (Action<InteractableHolderComponent, InteractableComponent, InteractableComponent>)Delegate.Combine(interactableHolderComponent.OnHeldInteractableChanged, (Action<InteractableHolderComponent, InteractableComponent, InteractableComponent>)delegate(InteractableHolderComponent interactableHolder, InteractableComponent oldInteractable, InteractableComponent newInteractable)
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				if (newInteractable.IsValid())
				{
					SetInteractable(_currentSelectedSlot, newInteractable.GetEntity<Node3D>());
				}
				else
				{
					SetInteractable(_currentSelectedSlot, null);
				}
				UpdateUI();
				UpdateButtonPrompts();
			}
			OnInventoryChanged?.Invoke();
		});
		InteractableHolderComponent interactableHolderComponent2 = Entity.InteractableHolderComponent;
		interactableHolderComponent2.OnDroppedInteractable = (Action<InteractableHolderComponent, InteractableComponent>)Delegate.Combine(interactableHolderComponent2.OnDroppedInteractable, (Action<InteractableHolderComponent, InteractableComponent>)delegate(InteractableHolderComponent interactableHolder, InteractableComponent interactable)
		{
			if (Entity.NetworkComponent.HasAuthority() && interactable.IsValid() && interactable.CurrentInteractableHolder != interactableHolder)
			{
				int slotIndex = GetSlotIndex(interactable.GetEntity<Node3D>());
				if (slotIndex != -1)
				{
					SetInteractable(slotIndex, null);
					UpdateUI();
					UpdateButtonPrompts();
				}
			}
			OnInventoryChanged?.Invoke();
		});
		InteractableHolderComponent interactableHolderComponent3 = Entity.InteractableHolderComponent;
		interactableHolderComponent3.OnBeforePickupInteractable = (Action<InteractableHolderComponent, InteractableComponent>)Delegate.Combine(interactableHolderComponent3.OnBeforePickupInteractable, (Action<InteractableHolderComponent, InteractableComponent>)delegate(InteractableHolderComponent holder, InteractableComponent interactable)
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				if (_currentSelectedSlot.Value == _handSlotIndex && GetInteractable(_handSlotIndex).IsValid())
				{
					Entity.InteractableHolderComponent.DropCurrentlyHeldInteractable();
				}
				else if (interactable.IsValid() && interactable.IsHeavyObject)
				{
					_currentSelectedSlot.Value = _handSlotIndex;
				}
				else if (GetInteractable(_currentSelectedSlot.Value).IsValid() || _currentSelectedSlot.Value == -1 || _currentSelectedSlot.Value == _handSlotIndex)
				{
					SwitchToEmptySlotIfPossible();
				}
			}
		});
		DeathComponent deathComponent = Entity.DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, (Action)delegate
		{
			if (DropInventoryOnDeath)
			{
				DropInventory();
			}
		});
		UpdateCurrentSelectedSlot();
		GameEventBus.OnGameEventReceived += OnGameEventReceived;
		if (Entity.NetworkComponent.HasAuthority())
		{
			InventoryUIController.Instance.SetTargetPlayer(Entity as Player);
		}
	}

	private void UpdateButtonPrompts()
	{
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		ButtonPrompBarController.Instance.ClearButtonPrompts("INVENTORY");
		Node3D interactableNode = GetInteractable(_currentSelectedSlot.Value);
		if (!interactableNode.IsValid())
		{
			return;
		}
		InteractableComponent interactable = (interactableNode as IEntity).InteractableComponent;
		if (!interactable.IsValid())
		{
			return;
		}
		if (interactable.HoldingButtonPrompts != null)
		{
			ButtonPromptOptions[] holdingButtonPrompts = interactable.HoldingButtonPrompts;
			foreach (ButtonPromptOptions buttonPrompt in holdingButtonPrompts)
			{
				ButtonPrompBarController.Instance.AddButtonPrompt(buttonPrompt, "INVENTORY");
			}
		}
		if (interactable.HoldingPromptThrow)
		{
			ButtonPrompBarController.Instance.AddButtonPrompt(new ButtonPromptOptions
			{
				Description = Localization.ThrowHoldText,
				ActionName = DropItemActionName
			}, "INVENTORY");
		}
		if (interactable.HoldingPromptUse)
		{
			ButtonPrompBarController.Instance.AddButtonPrompt(new ButtonPromptOptions
			{
				Description = Localization.UseHoldText,
				ActionName = PrimaryActionName
			}, "INVENTORY");
		}
	}

	private void OnGameEventReceived(GameplayTag tag, IGameEvent eventData)
	{
		if (tag == GameplayTags.Game_Restart && !((GameEvent<bool>)(object)eventData).Value)
		{
			ClearInventory();
		}
	}

	public void ClearInventory(bool freeImmediately = false)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			for (int i = 0; i < _slotCount; i++)
			{
				if (ShouldClearSlot != null && !ShouldClearSlot(i))
				{
					continue;
				}
				int oldSlot = _currentSelectedSlot.Value;
				_currentSelectedSlot.Value = i;
				if (Entity.InteractableHolderComponent.CurrentlyHeldInteractable.IsValid())
				{
					Node3D item = Entity.InteractableHolderComponent.CurrentlyHeldInteractable.GetEntity<Node3D>();
					if (freeImmediately)
					{
						item.Free();
					}
					else
					{
						item.QueueFree();
					}
				}
				_currentSelectedSlot.Value = oldSlot;
				SetInteractable(i, null);
			}
		}
		UpdateUI();
	}

	public int GetItemCountInInventory()
	{
		int count = 0;
		for (int i = 0; i < _slotCount; i++)
		{
			if (GetInteractable(i).IsValid())
			{
				count++;
			}
		}
		return count;
	}

	public void RequestDropInventory()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			DropInventory();
		}
		else
		{
			Entity.NetworkComponent.SendEvent(136, default(NetworkEvent), NetworkMessageSendOption.Reliable, "Constants.EventIdDropInventory");
		}
	}

	public void DropInventory()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			for (int i = 0; i < _slotCount; i++)
			{
				if (ShouldClearSlot == null || ShouldClearSlot(i))
				{
					DropSlot(i);
					SetInteractable(i, null);
				}
			}
		}
		UpdateUI();
	}

	public void RemoveInteractableFromInventory(InteractableComponent interactable)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			for (int i = 0; i < _slotCount; i++)
			{
				if (GetInteractable(i) == interactable.Entity)
				{
					DropSlot(i);
					SetInteractable(i, null);
				}
			}
		}
		UpdateUI();
	}

	public void OnStart()
	{
		if (!Entity.NetworkComponent.HasAuthority())
		{
			for (int i = 0; i < _slotCount; i++)
			{
				Node3D interactable = GetInteractable(i);
				if (interactable.IsValid() && i != _currentSelectedSlot.Value)
				{
					int oldSlot = _currentSelectedSlot.Value;
					_currentSelectedSlot.Value = i;
					IEntity entity = interactable as IEntity;
					Entity.InteractableHolderComponent.PickupInteractable(entity.InteractableComponent);
					_currentSelectedSlot.Value = oldSlot;
				}
			}
		}
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		if (LevelManager.Instance.IsValid())
		{
			LevelManager instance = LevelManager.Instance;
			instance.OnPreLevelUnload = (Action)Delegate.Combine(instance.OnPreLevelUnload, new Action(OnPreLevelUnload));
			LevelManager instance2 = LevelManager.Instance;
			instance2.OnPostLevelLoad = (Action)Delegate.Combine(instance2.OnPostLevelLoad, new Action(OnPostLevelLoad));
		}
		UpdateSlotsVisibleAndEnabled();
		UpdateUI();
	}

	private void OnPreLevelUnload()
	{
		if (this.IsValid() && Entity.NetworkComponent.HasAuthority() && LevelManager.Instance.IsNextLevelHub)
		{
			ClearInventory(freeImmediately: true);
		}
	}

	private void OnPostLevelLoad()
	{
		if (this.IsValid() && Entity.NetworkComponent.HasAuthority() && WorldEntity.Instance.IsValid() && WorldEntity.Instance.IsHub)
		{
			ClearInventory();
		}
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 136 && Entity.NetworkComponent.HasAuthority())
		{
			DropInventory();
		}
		if (eventId != 160)
		{
			return;
		}
		InteractableComponent interactable = eventData.GetEvent<NetworkEventNetworkPath>().Value.GetNode<InteractableComponent>();
		if (interactable.IsValid())
		{
			Node3D node = interactable.GetEntity<Node3D>();
			if (node.IsValid())
			{
				node.Visible = true;
			}
			interactable.IsInteractable = true;
		}
	}

	public void IterateItems(Action<int, Node3D> callback)
	{
		for (int i = 0; i < _slotCount; i++)
		{
			Node3D interactable = GetInteractable(i);
			if (interactable.IsValid())
			{
				callback(i, interactable);
			}
		}
	}

	public void OnDestroy()
	{
		GameEventBus.OnGameEventReceived -= OnGameEventReceived;
		if (LevelManager.Instance.IsValid())
		{
			LevelManager instance = LevelManager.Instance;
			instance.OnPreLevelUnload = (Action)Delegate.Remove(instance.OnPreLevelUnload, new Action(OnPreLevelUnload));
			LevelManager instance2 = LevelManager.Instance;
			instance2.OnPostLevelLoad = (Action)Delegate.Remove(instance2.OnPostLevelLoad, new Action(OnPostLevelLoad));
		}
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public override void _Process(double delta)
	{
		for (int i = 0; i < _slotCount; i++)
		{
			if (GetInteractable(i).IsValid() != _hadValidItem[i])
			{
				_hadValidItem[i] = GetInteractable(i).IsValid();
				UpdateUI();
				UpdateButtonPrompts();
				OnInventoryChanged?.Invoke();
			}
		}
	}

	public override void _Input(InputEvent @event)
	{
		base._Input(@event);
		if (Entity.NetworkComponent.HasAuthority() && HandleInput && !InputManager.IsCursorVisible && !InputHelper.IsTrailerCameraActive() && !Entity.DeathComponent.IsDead())
		{
			if (Input.IsActionJustPressed(InputActions.ItemSelect1))
			{
				SetCurrentSelectedSlot(0);
			}
			if (Input.IsActionJustPressed(InputActions.ItemSelect2))
			{
				SetCurrentSelectedSlot(1);
			}
			if (Input.IsActionJustPressed(InputActions.ItemSelect3))
			{
				SetCurrentSelectedSlot(2);
			}
			if (Input.IsActionJustPressed(InputActions.ItemStash))
			{
				SetCurrentSelectedSlot(-1, toggleOff: false);
			}
			if (@event.IsActionPressed(InputActions.ItemSelectPrevious))
			{
				ScrollSelectedSlot(_currentSelectedSlot.Value, -1);
			}
			if (@event.IsActionPressed(InputActions.ItemSelectNext))
			{
				ScrollSelectedSlot(_currentSelectedSlot.Value, 1);
			}
		}
	}

	private void ScrollSelectedSlot(int current, int dir)
	{
		for (int i = 0; i < _slotCount; i++)
		{
			current = (current + dir + _slotCount) % _slotCount;
			if ((CanSelectSlotAt == null || CanSelectSlotAt(current)) && current != _handSlotIndex)
			{
				SetCurrentSelectedSlot(current);
				break;
			}
		}
	}

	public void SetCurrentSelectedSlot(int slot, bool toggleOff = true)
	{
		if (_currentSelectedSlot.Value == slot)
		{
			_currentSelectedSlot.Value = -1;
		}
		else
		{
			_currentSelectedSlot.Value = slot;
		}
	}

	public void UpdateUI()
	{
		Entity.PlayerAnimationComponent.SetHoldingItem(GetInteractable(_currentSelectedSlot));
	}

	public void SelectSlot(int slot)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_currentSelectedSlot.Value = slot;
			UpdateCurrentSelectedSlot();
		}
	}

	private void UpdateCurrentSelectedSlot()
	{
		if (_currentSelectedSlot.Value != _handSlotIndex && GetInteractable(_handSlotIndex).IsValid())
		{
			DropSlot(_handSlotIndex);
		}
		UpdateSlotsVisibleAndEnabled();
		UpdateUI();
	}

	public void DropSlot(int slot)
	{
		int oldSlot = _currentSelectedSlot.Value;
		_currentSelectedSlot.Value = slot;
		InteractableComponent interactable = Entity.InteractableHolderComponent.CurrentlyHeldInteractable;
		if (interactable.IsValid() && interactable.Entity.NetworkComponent.HasAuthority())
		{
			Entity.NetworkComponent.SendEvent(160, new NetworkEventNetworkPath(new NetworkPath(interactable, interactable.Entity.NetworkComponent)), NetworkMessageSendOption.Reliable, "Constants.EventIdDropInteractable");
		}
		Entity.InteractableHolderComponent.DropCurrentlyHeldInteractable();
		_currentSelectedSlot.Value = oldSlot;
	}

	private void UpdateSlotsVisibleAndEnabled()
	{
		try
		{
			for (int i = 0; i < _slotCount; i++)
			{
				SetSlotInteractableEnabled(i, i == _currentSelectedSlot.Value);
			}
			Node3D selected = GetInteractable(_currentSelectedSlot.Value);
			Entity.InteractableHolderComponent.OverrideCurrentlyHeldInteractable(selected.IsValid() ? (selected as IEntity).InteractableComponent : null);
			Entity.PlayerAnimationComponent.SetHoldingItem(selected);
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
	}

	private void SetSlotInteractableEnabled(int slot, bool enabled)
	{
		if (GetInteractable(slot).IsValid())
		{
			Node3D interactable = GetInteractable(slot);
			IEntity interactableEntity = interactable as IEntity;
			if (enabled)
			{
				interactable.Visible = true;
				interactableEntity.InteractableComponent.IsInteractable = ShouldSetSlotInteractable == null || ShouldSetSlotInteractable(slot);
			}
			else
			{
				interactable.Visible = false;
				interactableEntity.InteractableComponent.IsInteractable = false;
			}
		}
		OnInventoryChanged?.Invoke();
	}

	private void SwitchToEmptySlotIfPossible()
	{
		for (int i = 0; i < _slotCount; i++)
		{
			if (!GetInteractable(i).IsValid())
			{
				SelectSlot(i);
				break;
			}
		}
	}

	public Node3D GetInteractable(int slot)
	{
		return slot switch
		{
			0 => _interactableSlot0.Value as Node3D, 
			1 => _interactableSlot1.Value as Node3D, 
			2 => _interactableSlot2.Value as Node3D, 
			3 => _interactableSlot3.Value as Node3D, 
			4 => _interactableSlot4.Value as Node3D, 
			_ => null, 
		};
	}

	private void SetInteractable(int slot, Node3D interactable)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			IEntity entity = interactable as IEntity;
			if (slot == 0)
			{
				_interactableSlot0.Value = interactable;
				_interactableSlot0.ReferenceNetworkComponent = (interactable.IsValid() ? entity.NetworkComponent : null);
			}
			if (slot == 1)
			{
				_interactableSlot1.Value = interactable;
				_interactableSlot1.ReferenceNetworkComponent = (interactable.IsValid() ? entity.NetworkComponent : null);
			}
			if (slot == 2)
			{
				_interactableSlot2.Value = interactable;
				_interactableSlot2.ReferenceNetworkComponent = (interactable.IsValid() ? entity.NetworkComponent : null);
			}
			if (slot == 3)
			{
				_interactableSlot3.Value = interactable;
				_interactableSlot3.ReferenceNetworkComponent = (interactable.IsValid() ? entity.NetworkComponent : null);
			}
			if (slot == 4)
			{
				_interactableSlot4.Value = interactable;
				_interactableSlot4.ReferenceNetworkComponent = (interactable.IsValid() ? entity.NetworkComponent : null);
			}
		}
		OnInventoryChanged?.Invoke();
	}

	public int GetSlotIndex(Node3D interactable)
	{
		for (int i = 0; i < _slotCount; i++)
		{
			if (GetInteractable(i) == interactable)
			{
				return i;
			}
		}
		return -1;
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
		return ComponentType.InventoryComponent;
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
