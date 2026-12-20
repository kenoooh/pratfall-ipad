using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

[GlobalClass]
public partial class CosmeticSlotGrid : MarginContainer
{
	[Export(PropertyHint.None, "")]
	public CosmeticSlotType SlotType;

	[Export(PropertyHint.None, "")]
	public PackedScene CosmeticItemEntryScene;

	[Export(PropertyHint.None, "")]
	public GridContainer GridControl;

	[Export(PropertyHint.None, "")]
	public Label Label;

	private List<CosmeticItemEntry> _addedControls = new List<CosmeticItemEntry>();

	public Action<CosmeticConfig, bool> OnClickedCosmetic;

	private static readonly StringName StyleButtonCosmetic = new StringName("button_cosmetic");

	private static readonly StringName StyleButtonCosmeticLock = new StringName("button_cosmetic_lock");

	private static readonly StringName StyleButtonCosmeticVending = new StringName("button_cosmetic_vending");

	public Control FirstControl => _addedControls[0];

	public List<CosmeticItemEntry> AddedControls => _addedControls;

	public void UpdateUI()
	{
		foreach (CosmeticItemEntry addedControl in _addedControls)
		{
			addedControl.QueueFree();
		}
		_addedControls.Clear();
		bool foundSelectedCosmetic = false;
		IPersistentId[] allPersistendIds = PersistentIds.GetAllPersistendIds();
		foreach (IPersistentId persistentId in allPersistendIds)
		{
			CosmeticConfig cosmeticConfig = persistentId as CosmeticConfig;
			if (cosmeticConfig == null || cosmeticConfig.SlotType != SlotType || !cosmeticConfig.IsVisible())
			{
				continue;
			}
			CosmeticItemEntry entry = (CosmeticItemEntry)CosmeticItemEntryScene.Instantiate(PackedScene.GenEditState.Disabled);
			entry.CosmeticConfig = cosmeticConfig;
			if (cosmeticConfig.IsLocallyUnlocked())
			{
				entry.SetButtonIcon(null);
				if (cosmeticConfig.ButtonIcon.IsValid())
				{
					entry.ItemIcon.Texture = cosmeticConfig.ButtonIcon;
					entry.Text = "";
				}
				else
				{
					entry.Text = (_addedControls.Count + 1).ToString();
					if (cosmeticConfig.ForceDisplayId != -1)
					{
						entry.Text = cosmeticConfig.ForceDisplayId.ToString();
					}
				}
				if (cosmeticConfig.IsVendingMachineCosmetic)
				{
					entry.SetThemeTypeVariation(StyleButtonCosmeticVending);
				}
				else
				{
					entry.SetThemeTypeVariation(StyleButtonCosmetic);
				}
				entry.SpecialMarker.Visible = cosmeticConfig.IsSpecialCosmetic;
				if (cosmeticConfig.SpecialCosmeticIcon.IsValid())
				{
					entry.SpecialMarker.Texture = cosmeticConfig.SpecialCosmeticIcon;
				}
				if (IsNewlyUnlocked(cosmeticConfig))
				{
					entry.NewControl.Visible = true;
				}
			}
			else
			{
				entry.SpecialMarker.Visible = false;
				entry.SetButtonIcon(entry.LockedIcon);
				entry.Text = "";
				entry.SetThemeTypeVariation(StyleButtonCosmeticLock);
			}
			entry.Pressed += delegate
			{
				OnEntryPressed(cosmeticConfig, entry);
			};
			bool selected = SavegameManager.CurrentSavegame.EquippedCosmeticConfigs.Contains(persistentId.PersistentId);
			entry.ToggleMode = selected;
			entry.SetPressedNoSignal(selected);
			if (selected)
			{
				foundSelectedCosmetic = true;
			}
			DeferredManager.Instance.Schedule(delegate
			{
				GridControl.AddChild(entry, forceReadableName: false, InternalMode.Disabled);
			});
			_addedControls.Add(entry);
		}
		if (!foundSelectedCosmetic && _addedControls.Count > 0)
		{
			_addedControls[0].ToggleMode = true;
			_addedControls[0].SetPressedNoSignal(pressed: true);
		}
		if (_addedControls.Count > 1)
		{
			DeferredManager.Instance.Schedule(delegate
			{
				_addedControls[0].FocusNeighborLeft = "../" + _addedControls.Last().Name;
				_addedControls.Last().FocusNeighborRight = "../" + _addedControls.First().Name;
			});
		}
	}

	private bool IsNewlyUnlocked(CosmeticConfig cosmeticConfig)
	{
		if (cosmeticConfig.IsVendingMachineCosmetic)
		{
			return SavegameManager.CurrentSavegame.NewlyUnlockedStats.Contains(cosmeticConfig.PersistentId);
		}
		if (!cosmeticConfig.Requirement.IsValid())
		{
			return false;
		}
		return SavegameManager.CurrentSavegame.NewlyUnlockedStats.Contains(cosmeticConfig.Requirement.PersistentId);
	}

	public void UpdateSelected()
	{
		bool hasSelected = false;
		foreach (CosmeticItemEntry cosmeticItemEntry in _addedControls)
		{
			bool selected = (cosmeticItemEntry.ToggleMode = SavegameManager.CurrentSavegame.EquippedCosmeticConfigs.Contains(cosmeticItemEntry.CosmeticConfig.PersistentId));
			cosmeticItemEntry.SetPressedNoSignal(selected);
			if (selected)
			{
				hasSelected = true;
			}
		}
		if (!hasSelected && _addedControls.Count > 0)
		{
			_addedControls[0].ToggleMode = true;
			_addedControls[0].SetPressedNoSignal(pressed: true);
		}
	}

	public void Randomize()
	{
		for (int i = 0; i < 50; i++)
		{
			int index = GD.RandRange(0, _addedControls.Count - 1);
			if (_addedControls[index].CosmeticConfig.IsLocallyUnlocked())
			{
				OnEntryPressed(_addedControls[index].CosmeticConfig, _addedControls[index], showDetails: false);
				break;
			}
		}
	}

	private void OnEntryPressed(CosmeticConfig cosmeticConfig, CosmeticItemEntry entry, bool showDetails = true)
	{
		OnClickedCosmetic?.Invoke(cosmeticConfig, showDetails);
		if (Player.LocalPlayer.IsValid() && Player.LocalPlayer.PlayerCosmeticsComponent.IsValid())
		{
			Player.LocalPlayer.PlayerCosmeticsComponent.ApplyCosmeticConfig(cosmeticConfig);
		}
		entry.NewControl.Visible = false;
		if (IsNewlyUnlocked(cosmeticConfig))
		{
			if (cosmeticConfig.Requirement.IsValid())
			{
				if (SavegameManager.CurrentSavegame.NewlyUnlockedStats.Contains(cosmeticConfig.Requirement.PersistentId))
				{
					SavegameManager.CurrentSavegame.NewlyUnlockedStats.Remove(cosmeticConfig.Requirement.PersistentId);
				}
			}
			else if (cosmeticConfig.IsVendingMachineCosmetic && SavegameManager.CurrentSavegame.NewlyUnlockedStats.Contains(cosmeticConfig.PersistentId))
			{
				SavegameManager.CurrentSavegame.NewlyUnlockedStats.Remove(cosmeticConfig.PersistentId);
			}
		}
		foreach (CosmeticItemEntry addedControl in _addedControls)
		{
			addedControl.ToggleMode = addedControl == entry;
			addedControl.SetPressedNoSignal(addedControl == entry);
		}
	}
}
