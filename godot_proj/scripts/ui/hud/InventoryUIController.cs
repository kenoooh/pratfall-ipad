using System;
using Godot;

public partial class InventoryUIController : Node
{
	public static InventoryUIController Instance;

	[Export(PropertyHint.None, "")]
	public Control HandSlotSpacer;

	[Export(PropertyHint.None, "")]
	public InventorySlot[] Slots;

	[Export(PropertyHint.None, "")]
	public int HandSlot = 3;

	private int _lastHighlight = -1;

	private Player _targetPlayer;

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
		if (HandSlotSpacer.IsValid())
		{
			HandSlotSpacer.Visible = false;
		}
		if (Slots != null && HandSlot >= 0 && HandSlot < Slots.Length && Slots[HandSlot].IsValid())
		{
			Slots[HandSlot].Visible = false;
		}
	}

	public void SetTargetPlayer(Player player)
	{
		if (_targetPlayer != player)
		{
			if (_targetPlayer.IsValid())
			{
				InventoryComponent inventoryComponent = _targetPlayer.InventoryComponent;
				inventoryComponent.OnInventoryChanged = (Action)Delegate.Remove(inventoryComponent.OnInventoryChanged, new Action(OnInventoryChanged));
			}
			_targetPlayer = player;
			if (_targetPlayer.IsValid())
			{
				InventoryComponent inventoryComponent2 = _targetPlayer.InventoryComponent;
				inventoryComponent2.OnInventoryChanged = (Action)Delegate.Combine(inventoryComponent2.OnInventoryChanged, new Action(OnInventoryChanged));
			}
			UpdateUI();
		}
	}

	private void OnInventoryChanged()
	{
		UpdateUI();
	}

	private void UpdateUI()
	{
		if (!_targetPlayer.IsValid())
		{
			return;
		}
		InventoryComponent inventoryComponent = _targetPlayer.InventoryComponent;
		for (int i = -1; i < inventoryComponent.SlotCount; i++)
		{
			Node3D interactable = inventoryComponent.GetInteractable(i);
			if (i == inventoryComponent.CurrentSelectedSlot)
			{
				SetSlotHighlight(i, interactable.IsValid());
			}
			if (interactable.IsValid())
			{
				IEntity interactableEntity = interactable as IEntity;
				IconComponent iconComponent = interactableEntity.IconComponent;
				if (iconComponent.IsValid())
				{
					SetSlotIcon(i, iconComponent.Icon, interactableEntity.InteractableComponent.GetInteractableName());
				}
				else
				{
					SetSlotIcon(i, inventoryComponent.PlaceholderIcon, "");
				}
			}
			else
			{
				SetSlotIcon(i, null, "");
			}
		}
	}

	private void SetSlotHighlight(int slot, bool isValidInteractable)
	{
		if (Slots == null || Slots.Length == 0)
		{
			return;
		}
		if (slot != _lastHighlight)
		{
			_lastHighlight = slot;
			UISoundManager.Instance.Play(UISoundType.Hover);
		}
		for (int i = 0; i < Slots.Length; i++)
		{
			if (Slots[i].IsValid())
			{
				Slots[i].SetHighlight(i == slot);
			}
		}
		bool isHandSlotVisible = (slot == HandSlot) & isValidInteractable;
		if (HandSlot >= 0 && HandSlot < Slots.Length && Slots[HandSlot].IsValid())
		{
			Slots[HandSlot].Visible = isHandSlotVisible;
		}
		if (HandSlotSpacer.IsValid())
		{
			HandSlotSpacer.Visible = isHandSlotVisible;
		}
	}

	private void SetSlotIcon(int slot, Texture2D icon, string text)
	{
		if (slot < 0 || Slots == null || slot >= Slots.Length || !Slots[slot].IsValid())
		{
			return;
		}
		InventorySlot inventorySlot = Slots[slot];
		if (inventorySlot.Icon.IsValid())
		{
			inventorySlot.Icon.Texture = icon;
		}
		if (inventorySlot.Label.IsValid())
		{
			inventorySlot.Label.Text = text;
		}
	}
}
