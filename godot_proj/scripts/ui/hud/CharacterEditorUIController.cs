using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
public partial class CharacterEditorUIController : UIViewControllerBase, ILifecycleHandler
{
	public static CharacterEditorUIController Instance;

	[Export(PropertyHint.None, "")]
	public PackedScene CharacterEditorCameraScene;

	[Export(PropertyHint.None, "")]
	public CosmeticColorSlotGrid PlayerColorGrid;

	[Export(PropertyHint.None, "")]
	public CosmeticColorSlotGrid NoseColorGrid;

	[Export(PropertyHint.None, "")]
	public CosmeticColorSlotGrid ShirtColorGrid;

	[Export(PropertyHint.None, "")]
	public CosmeticColorSlotGrid PantsColorGrid;

	[Export(PropertyHint.None, "")]
	public CosmeticColorSlotGrid ShoeColorGrid;

	[Export(PropertyHint.None, "")]
	public CosmeticSlotGrid[] CosmeticSlotGrids;

	[Export(PropertyHint.None, "")]
	public ScrollContainer ScrollContainer;

	[Export(PropertyHint.None, "")]
	public Control FinishButton;

	[Export(PropertyHint.None, "")]
	public Control RandomizeButton;

	[Export(PropertyHint.None, "")]
	public Control CosmeticDetails;

	[Export(PropertyHint.None, "")]
	public Label CosmeticDetailsName;

	[Export(PropertyHint.None, "")]
	public TextureRect CosmeticDetailsUnlocked;

	[Export(PropertyHint.None, "")]
	public Texture2D LockedIcon;

	[Export(PropertyHint.None, "")]
	public Texture2D UnlockedIcon;

	[Export(PropertyHint.None, "")]
	public Label CosmeticDetailsUnlockedByName;

	[Export(PropertyHint.None, "")]
	public Label CosmeticDetailsUnlockedBy;

	[Export(PropertyHint.None, "")]
	public Control CosmeticDetailsUnlockedContainer;

	[Export(PropertyHint.None, "")]
	public Label CosmeticDetailsNotInDemo;

	[Export(PropertyHint.None, "")]
	public ProgressBar CosmeticDetailsProgress;

	[Export(PropertyHint.None, "")]
	public Label CosmeticDetailsProgressLabel;

	[Export(PropertyHint.None, "")]
	public Control CreatorCodePanel;

	[Export(PropertyHint.None, "")]
	public LineEdit CreatorCodeLineEdit;

	[Export(PropertyHint.None, "")]
	public Button CreatorCodeButton;

	[Export(PropertyHint.None, "")]
	public PackedScene PresetControlScene;

	[Export(PropertyHint.None, "")]
	public Control PresetParent;

	[Export(PropertyHint.None, "")]
	public Control CreatorCodeInDescription;

	[Export(PropertyHint.None, "")]
	public Button CreatePresetButton;

	[Export(PropertyHint.None, "")]
	public TabBar CharacterEditorTabBar;

	[Export(PropertyHint.None, "")]
	public Control[] CharacterEditorTabBarItems;

	[Export(PropertyHint.None, "")]
	public Control[] TabDefaultFocusContainer;

	[Export(PropertyHint.None, "")]
	public FlagCosmeticConfig FlagCosmeticConfig;

	private CharacterEditorCamera _characterEditorCamera;

	private List<CharacterEditorPresetControl> _presetControls = new List<CharacterEditorPresetControl>();

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
	}

	public void OnStart()
	{
		if (LevelManager.Instance.IsValid())
		{
			LevelManager instance = LevelManager.Instance;
			instance.OnPostLevelLoad = (Action)Delegate.Combine(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
		}
	}

	public void OnDestroy()
	{
		if (LevelManager.Instance.IsValid())
		{
			LevelManager instance = LevelManager.Instance;
			instance.OnPostLevelLoad = (Action)Delegate.Remove(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
		}
	}

	private void OnPostLevelLoad()
	{
		if (IsVisible())
		{
			Hide();
		}
	}

	public void OnReady()
	{
		// Mobile scene exports can omit serialized NodePath references. Keep the
		// gameplay scene alive when the optional character editor UI is incomplete.
		if (!PlayerColorGrid.IsValid() || !NoseColorGrid.IsValid() || SavegameManager.CurrentSavegame == null)
		{
			GD.PushWarning("Character editor UI references are unavailable; skipping character editor initialization.");
			return;
		}
		PlayerColorGrid.IsCurrentlySelectedColor = (int i) => i == SavegameManager.CurrentSavegame.PlayerColorIndex;
		CosmeticColorSlotGrid playerColorGrid = PlayerColorGrid;
		playerColorGrid.OnSelectedColor = (Action<CosmeticColorSlotGrid, int>)Delegate.Combine(playerColorGrid.OnSelectedColor, (Action<CosmeticColorSlotGrid, int>)delegate(CosmeticColorSlotGrid grid, int i)
		{
			if (Player.LocalPlayer.IsValid())
			{
				Player.LocalPlayer.SetColor(i);
			}
			UpdateDetails(show: false, null);
		});
		NoseColorGrid.IsCurrentlySelectedColor = (int i) => i == SavegameManager.CurrentSavegame.NoseColorIndex;
		CosmeticColorSlotGrid noseColorGrid = NoseColorGrid;
		noseColorGrid.OnSelectedColor = (Action<CosmeticColorSlotGrid, int>)Delegate.Combine(noseColorGrid.OnSelectedColor, (Action<CosmeticColorSlotGrid, int>)delegate(CosmeticColorSlotGrid grid, int i)
		{
			UpdateDetails(show: false, null);
			SavegameManager.CurrentSavegame.NoseColorIndex = i;
			if (Player.LocalPlayer.IsValid() && Player.LocalPlayer.PlayerCosmeticsComponent.IsValid())
			{
				Player.LocalPlayer.PlayerCosmeticsComponent.ApplyLocalColorsToNetwork();
			}
		});
		ShirtColorGrid.IsCurrentlySelectedColor = (int i) => i == SavegameManager.CurrentSavegame.ShirtColorIndex;
		CosmeticColorSlotGrid shirtColorGrid = ShirtColorGrid;
		shirtColorGrid.OnSelectedColor = (Action<CosmeticColorSlotGrid, int>)Delegate.Combine(shirtColorGrid.OnSelectedColor, (Action<CosmeticColorSlotGrid, int>)delegate(CosmeticColorSlotGrid grid, int i)
		{
			UpdateDetails(show: false, null);
			SavegameManager.CurrentSavegame.ShirtColorIndex = i;
			if (Player.LocalPlayer.IsValid() && Player.LocalPlayer.PlayerCosmeticsComponent.IsValid())
			{
				Player.LocalPlayer.PlayerCosmeticsComponent.ApplyLocalColorsToNetwork();
			}
		});
		PantsColorGrid.IsCurrentlySelectedColor = (int i) => i == SavegameManager.CurrentSavegame.PantsColorIndex;
		CosmeticColorSlotGrid pantsColorGrid = PantsColorGrid;
		pantsColorGrid.OnSelectedColor = (Action<CosmeticColorSlotGrid, int>)Delegate.Combine(pantsColorGrid.OnSelectedColor, (Action<CosmeticColorSlotGrid, int>)delegate(CosmeticColorSlotGrid grid, int i)
		{
			UpdateDetails(show: false, null);
			SavegameManager.CurrentSavegame.PantsColorIndex = i;
			if (Player.LocalPlayer.IsValid() && Player.LocalPlayer.PlayerCosmeticsComponent.IsValid())
			{
				Player.LocalPlayer.PlayerCosmeticsComponent.ApplyLocalColorsToNetwork();
			}
		});
		ShoeColorGrid.IsCurrentlySelectedColor = (int i) => i == SavegameManager.CurrentSavegame.ShoeColorIndex;
		CosmeticColorSlotGrid shoeColorGrid = ShoeColorGrid;
		shoeColorGrid.OnSelectedColor = (Action<CosmeticColorSlotGrid, int>)Delegate.Combine(shoeColorGrid.OnSelectedColor, (Action<CosmeticColorSlotGrid, int>)delegate(CosmeticColorSlotGrid grid, int i)
		{
			UpdateDetails(show: false, null);
			SavegameManager.CurrentSavegame.ShoeColorIndex = i;
			if (Player.LocalPlayer.IsValid() && Player.LocalPlayer.PlayerCosmeticsComponent.IsValid())
			{
				Player.LocalPlayer.PlayerCosmeticsComponent.ApplyLocalColorsToNetwork();
			}
		});
		PlayerColorGrid.UpdateUI();
		NoseColorGrid.UpdateUI();
		ShirtColorGrid.UpdateUI();
		PantsColorGrid.UpdateUI();
		ShoeColorGrid.UpdateUI();
		CosmeticSlotGrid[] cosmeticSlotGrids = CosmeticSlotGrids;
		foreach (CosmeticSlotGrid obj in cosmeticSlotGrids)
		{
			obj.OnClickedCosmetic = (Action<CosmeticConfig, bool>)Delegate.Combine(obj.OnClickedCosmetic, (Action<CosmeticConfig, bool>)delegate(CosmeticConfig config, bool showDetails)
			{
				if (showDetails)
				{
					UpdateDetails(show: true, config);
				}
				if (Player.LocalPlayer.IsValid() && Player.LocalPlayer.PlayerCosmeticsComponent.IsValid())
				{
					Player.LocalPlayer.PlayerCosmeticsComponent.CheckCosmeticsForUnlocked(config.SlotType);
				}
				CosmeticSlotGrid[] cosmeticSlotGrids2 = CosmeticSlotGrids;
				for (int i = 0; i < cosmeticSlotGrids2.Length; i++)
				{
					cosmeticSlotGrids2[i].UpdateSelected();
				}
			});
		}
		UpdatePresets();
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	public override void _Input(InputEvent inputEvent)
	{
		base._Input(inputEvent);
		if (!IsVisible() || !InputManager.IsCursorVisible)
		{
			return;
		}
		HandleTabBar(CharacterEditorTabBar);
		if (inputEvent.IsActionReleased(InputActions.UiCancel))
		{
			WaitFrameJob.Create(delegate
			{
				if (this.IsValid())
				{
					GetViewport().SetInputAsHandled();
					OnCloseButtonClicked();
				}
			}, 1uL);
		}
		if (!Game.Platform.IsSupportingVirtualKeyboard() || !CreatorCodeLineEdit.HasFocus() || !Input.IsActionJustPressed(InputActions.UiAccept))
		{
			return;
		}
		Game.Platform.ShowVirtualKeyboard(Localization.JoinUITextFieldText, CreatorCodeLineEdit.Text, 125, delegate(string text)
		{
			if (text != null && this.IsValid())
			{
				CreatorCodeLineEdit.SetText(text);
			}
		});
	}

	public void HandleTabBar(TabBar tabBar)
	{
		if (!CreatorCodeLineEdit.IsEditing())
		{
			if (Input.IsActionJustPressed(InputActions.UiTabNext))
			{
				int currentTabIndex = tabBar.CurrentTab;
				currentTabIndex = (currentTabIndex + 1) % tabBar.TabCount;
				tabBar.SetCurrentTab(currentTabIndex);
			}
			if (Input.IsActionJustPressed(InputActions.UiTabPrev))
			{
				int currentTabIndex2 = tabBar.CurrentTab;
				currentTabIndex2 = (currentTabIndex2 - 1 + tabBar.TabCount) % tabBar.TabCount;
				tabBar.SetCurrentTab(currentTabIndex2);
			}
		}
	}

	private void UpdateCharacterEditorTabViews()
	{
		int currentTab = CharacterEditorTabBar.GetCurrentTab();
		for (int i = 0; i < CharacterEditorTabBar.TabCount; i++)
		{
			CharacterEditorTabBarItems[i].SetVisible(i == currentTab);
		}
	}

	public override void Show()
	{
		if (!IsVisible())
		{
			Network.VoiceManager.EnableLocalVoicePlayerComponentUpdate = true;
			InputManager.Instance.RequestShowCursor(this);
			PlayerHudController.Instance.SetVisible(isVisible: false);
			Player.LocalPlayer.SetNodesHiddenLocally(hidden: false);
			UpdateDetails(show: false, null);
			Player.LocalPlayer.PlayerHandSlotComponent.SetCurrentSlot(Player.LocalPlayer.PlayerHandSlotComponent.PickaxeSlot);
			if (LevelManager.GetActiveWorldRoot(out var worldRoot))
			{
				_characterEditorCamera = (CharacterEditorCamera)CharacterEditorCameraScene.Instantiate(PackedScene.GenEditState.Disabled);
				worldRoot.AddChild(_characterEditorCamera, forceReadableName: false, InternalMode.Disabled);
			}
			Player.LocalPlayer.FirstPersonMovementComponent.SetVerticalRotation(0f);
			Player.LocalPlayer.TalkAnimationBlendComponent.ShowMouthOpenABit = true;
			CosmeticSlotGrid[] cosmeticSlotGrids = CosmeticSlotGrids;
			for (int i = 0; i < cosmeticSlotGrids.Length; i++)
			{
				cosmeticSlotGrids[i].UpdateUI();
			}
			WaitFrameJob.Create(delegate
			{
				if (this.IsValid())
				{
					PlayerColorGrid.FirstControl.GrabFocus();
					for (int k = 0; k < PlayerColorGrid.AddedControls.Count; k++)
					{
						CosmeticColorItemEntry cosmeticColorItemEntry = PlayerColorGrid.AddedControls[k];
						if (k < PlayerColorGrid.GridControl.Columns)
						{
							cosmeticColorItemEntry.FocusNeighborTop = cosmeticColorItemEntry.GetPathTo(FinishButton);
						}
					}
					BindNavigationFirstRowToFinishButton(CosmeticSlotType.Eyebrows);
					BindNavigationFirstRowToFinishButton(CosmeticSlotType.Hat);
					BindNavigationFirstRowToFinishButton(CosmeticSlotType.Shirt);
					BindNavigationFirstRowToFinishButton(CosmeticSlotType.Pickaxe);
					FinishButton.FocusNeighborBottom = FinishButton.GetPathTo(PlayerColorGrid.FirstControl);
					RandomizeButton.FocusNeighborBottom = RandomizeButton.GetPathTo(PlayerColorGrid.FirstControl);
					CreatorCodeButton.FocusNeighborBottom = CreatorCodeButton.GetPathTo(PlayerColorGrid.FirstControl);
					CreatePresetButton.FocusNeighborTop = CreatePresetButton.GetPathTo(FinishButton);
				}
			}, 1uL);
			ScrollContainer.SetVScroll(0);
		}
		base.Show();
	}

	public override void Hide()
	{
		if (IsVisible())
		{
			if (Player.LocalPlayer.IsValid() && Player.LocalPlayer.PlayerCosmeticsComponent.IsValid())
			{
				Player.LocalPlayer.PlayerCosmeticsComponent.CheckCosmeticsForUnlocked();
			}
			SavegameManager.Save();
			Network.VoiceManager.EnableLocalVoicePlayerComponentUpdate = false;
			InputManager.Instance.ReleaseShowCursor(this);
			PlayerHudController.Instance.SetVisible(isVisible: true);
			if (Player.LocalPlayer.IsValid())
			{
				Player.LocalPlayer.SetNodesHiddenLocally(hidden: true);
				Player.LocalPlayer.TalkAnimationBlendComponent.ShowMouthOpenABit = false;
			}
			if (_characterEditorCamera.IsValid())
			{
				_characterEditorCamera.QueueFree();
				_characterEditorCamera = null;
			}
		}
		base.Hide();
	}

	private CosmeticSlotGrid GetCosmeticSlotGrid(CosmeticSlotType type)
	{
		CosmeticSlotGrid[] cosmeticSlotGrids = CosmeticSlotGrids;
		foreach (CosmeticSlotGrid cosmeticSlotGrid in cosmeticSlotGrids)
		{
			if (cosmeticSlotGrid.SlotType == type)
			{
				return cosmeticSlotGrid;
			}
		}
		return null;
	}

	private void BindNavigationFirstRowToFinishButton(CosmeticSlotType type)
	{
		CosmeticSlotGrid grid = GetCosmeticSlotGrid(type);
		for (int i = 0; i < grid.AddedControls.Count; i++)
		{
			CosmeticItemEntry cosmeticItemEntry = grid.AddedControls[i];
			if (i < grid.GridControl.Columns)
			{
				cosmeticItemEntry.FocusNeighborTop = cosmeticItemEntry.GetPathTo(FinishButton);
			}
		}
	}

	private void UpdateDetails(bool show, CosmeticConfig cosmeticConfig)
	{
		CreatorCodeInDescription.Visible = false;
		if (!cosmeticConfig.IsValid())
		{
			if (!show)
			{
				CosmeticDetails.Visible = false;
			}
			return;
		}
		if (!show)
		{
			CosmeticDetails.Visible = false;
			return;
		}
		CosmeticDetails.Visible = true;
		CosmeticDetailsName.Text = cosmeticConfig.GetDisplayName();
		CosmeticDetailsNotInDemo.Visible = false;
		CosmeticDetailsProgress.Visible = false;
		CosmeticDetailsUnlocked.Texture = (cosmeticConfig.IsLocallyUnlocked() ? UnlockedIcon : LockedIcon);
		if (cosmeticConfig.IsVendingMachineCosmetic)
		{
			CosmeticDetailsUnlocked.Visible = true;
			CosmeticDetailsUnlockedContainer.Visible = true;
			CosmeticDetailsUnlockedBy.Text = (cosmeticConfig.IsSeasonalEventCosmetic ? Localization.GetUnlockedBySeasonalEventText(cosmeticConfig.SeasonalEvent) : Localization.UnlockedByVendingMachineText);
			CosmeticDetailsUnlockedByName.Text = "";
			CosmeticDetailsProgress.Visible = false;
			return;
		}
		if (cosmeticConfig.Requirement.IsValid() && Player.LocalPlayer.IsValid())
		{
			CosmeticDetailsUnlocked.Visible = true;
			CosmeticDetailsUnlockedContainer.Visible = true;
			CosmeticDetailsUnlockedBy.Text = string.Format(Localization.UnlockedByText, TranslationServer.Translate(new StringName(cosmeticConfig.Requirement.Description)));
			CosmeticDetailsUnlockedByName.Text = TranslationServer.Translate(new StringName(cosmeticConfig.Requirement.Name));
			{
				foreach (StatsRuntimeBehavior behavior in Player.LocalPlayer.StatsRuntimeComponent.GetStatBehaviors())
				{
					if (behavior.StatsConfig == cosmeticConfig.Requirement)
					{
						if (behavior.StatsConfig.ShowProgressbarIfAvailable && behavior.GetProgress(out var progress, out var max))
						{
							CosmeticDetailsProgress.Visible = true;
							CosmeticDetailsProgress.Value = progress / max * 100f;
							CosmeticDetailsProgressLabel.Text = $"{progress}/{max}";
						}
						break;
					}
				}
				return;
			}
		}
		if (cosmeticConfig == FlagCosmeticConfig)
		{
			CosmeticDetailsUnlocked.Visible = false;
			CosmeticDetailsUnlockedContainer.Visible = true;
			CosmeticDetailsUnlockedBy.Text = Localization.FlagShirtDescriptionText;
			CosmeticDetailsUnlockedByName.Text = "";
			CreatorCodeInDescription.Visible = true;
		}
		else
		{
			CosmeticDetailsUnlocked.Visible = false;
			CosmeticDetailsUnlockedContainer.Visible = false;
		}
	}

	private void SetTabActive(int index)
	{
		UpdateCharacterEditorTabViews();
		if (InputManager.LastInputType == InputType.Gamepad)
		{
			((Control)TabDefaultFocusContainer[index].GetChild(0)).GrabFocus();
		}
		UpdateDetails(show: false, null);
		UpdatePresets();
	}

	private void Randomize()
	{
		PlayerColorGrid.Randomize();
		NoseColorGrid.Randomize();
		ShirtColorGrid.Randomize();
		PantsColorGrid.Randomize();
		ShoeColorGrid.Randomize();
		CosmeticSlotGrid[] cosmeticSlotGrids = CosmeticSlotGrids;
		for (int i = 0; i < cosmeticSlotGrids.Length; i++)
		{
			cosmeticSlotGrids[i].Randomize();
		}
		UpdatePresets();
	}

	private void OnCloseButtonClicked()
	{
		Hide();
	}

	private void OnRandomizeButtonClicked()
	{
		Randomize();
	}

	private void ToggleCreatorCodePanel()
	{
		CreatorCodePanel.Visible = !CreatorCodePanel.Visible;
		if (CreatorCodePanel.Visible)
		{
			CreatorCodeLineEdit.GrabFocus();
		}
	}

	private void OnCancelCreatorCodeClicked()
	{
		CreatorCodePanel.Visible = false;
		CreatorCodeButton.GrabFocus();
	}

	private void OnCreatorCodeLineEditSubmitted(string text)
	{
		OnApplyCreatorCodeClicked();
	}

	private void OnApplyCreatorCodeClicked()
	{
		string code = CreatorCodeLineEdit.Text;
		if (code.IsNullOrEmpty())
		{
			return;
		}
		CosmeticConfig cosmetic = null;
		IPersistentId[] allPersistendIds = PersistentIds.GetAllPersistendIds();
		for (int i = 0; i < allPersistendIds.Length; i++)
		{
			if (allPersistendIds[i] is CosmeticConfig cosmeticConfig && cosmeticConfig.CreatorCode == code.ToUpper())
			{
				cosmetic = cosmeticConfig;
			}
		}
		if (cosmetic == null && FlagCosmeticConfig.GetFlagWithRegion(code.ToUpper()).IsValid())
		{
			cosmetic = FlagCosmeticConfig;
			Player.LocalPlayer.SetFlagRegion(code.ToUpper());
			SavegameManager.CurrentSavegame.FlagRegion = code.ToUpper();
		}
		if (!cosmetic.IsValid())
		{
			return;
		}
		CreatorCodeLineEdit.Text = "";
		if (!SavegameManager.CurrentSavegame.UnlockedCreatorCodes.Contains(code) && cosmetic != FlagCosmeticConfig)
		{
			ToastUIController.Instance.Show(string.Format(Localization.ToastUnlockedCreatorCodesText, cosmetic.GetDisplayName()));
			SavegameManager.CurrentSavegame.UnlockedCreatorCodes.Add(code);
		}
		if (cosmetic.IsValid() && this.IsValid())
		{
			Player.LocalPlayer.PlayerCosmeticsComponent.ApplyCosmeticConfig(cosmetic);
			CosmeticSlotGrid[] cosmeticSlotGrids = CosmeticSlotGrids;
			for (int i = 0; i < cosmeticSlotGrids.Length; i++)
			{
				cosmeticSlotGrids[i].UpdateUI();
			}
			UpdateDetails(show: true, cosmetic);
		}
	}

	private void UpdatePresets()
	{
		if (SavegameManager.CurrentSavegame == null)
		{
			return;
		}
		foreach (CharacterEditorPresetControl presetControl2 in _presetControls)
		{
			presetControl2.QueueFree();
		}
		_presetControls.Clear();
		List<List<string>> presets = SavegameManager.CurrentSavegame.SavedCharacterEditorPresets;
		for (int i = 0; i < presets.Count; i++)
		{
			int index = i;
			CharacterEditorPresetControl presetControl = PresetControlScene.Instantiate<CharacterEditorPresetControl>(PackedScene.GenEditState.Disabled);
			presetControl.Button.Pressed += delegate
			{
				ApplyPreset(index);
				if (index < _presetControls.Count && _presetControls[index].IsValid())
				{
					_presetControls[index].Button.GrabFocus();
				}
				else
				{
					CreatePresetButton.GrabFocus();
				}
			};
			presetControl.DeleteButton.Pressed += delegate
			{
				if (SavegameManager.CurrentSavegame.SavedCharacterEditorPresets.Count > index)
				{
					SavegameManager.CurrentSavegame.SavedCharacterEditorPresets.RemoveAt(index);
				}
				UpdatePresets();
				CreatePresetButton.GrabFocus();
			};
			bool isSelected = IsPresetCurrentlySelected(index);
			presetControl.Button.ToggleMode = isSelected;
			presetControl.Button.ButtonPressed = isSelected;
			presetControl.Button.Text = string.Format(Localization.PresetText, i + 1);
			PresetParent.AddChild(presetControl, forceReadableName: false, InternalMode.Disabled);
			_presetControls.Add(presetControl);
		}
	}

	private void ApplyPreset(int index)
	{
		List<string> preset = SavegameManager.CurrentSavegame.SavedCharacterEditorPresets[index];
		SavegameManager.CurrentSavegame.PlayerColorIndex = int.Parse(preset[0]);
		SavegameManager.CurrentSavegame.NoseColorIndex = int.Parse(preset[1]);
		SavegameManager.CurrentSavegame.ShirtColorIndex = int.Parse(preset[2]);
		SavegameManager.CurrentSavegame.PantsColorIndex = int.Parse(preset[3]);
		SavegameManager.CurrentSavegame.ShoeColorIndex = int.Parse(preset[4]);
		SavegameManager.CurrentSavegame.EquippedCosmeticConfigs.Clear();
		for (int i = 0; i <= 9; i++)
		{
			Player.LocalPlayer.PlayerCosmeticsComponent.ApplyCosmeticConfig(Player.LocalPlayer.PlayerCosmeticsComponent.GetDefaultCosmeticConfig((CosmeticSlotType)i));
		}
		for (int j = 5; j < preset.Count; j++)
		{
			Player.LocalPlayer.PlayerCosmeticsComponent.ApplyCosmeticConfig(PersistentIds.GetPersistentId<CosmeticConfig>(preset[j]));
		}
		Player.LocalPlayer.PlayerCosmeticsComponent.CheckCosmeticsForUnlocked();
		Player.LocalPlayer.PlayerCosmeticsComponent.ApplyLocalColorsToNetwork();
		Player.LocalPlayer.PlayerCosmeticsComponent.UpdateColors();
		Player.LocalPlayer.SetColor(SavegameManager.CurrentSavegame.PlayerColorIndex, save: false);
		PlayerColorGrid.UpdateUI();
		NoseColorGrid.UpdateUI();
		ShirtColorGrid.UpdateUI();
		PantsColorGrid.UpdateUI();
		ShoeColorGrid.UpdateUI();
		CosmeticSlotGrid[] cosmeticSlotGrids = CosmeticSlotGrids;
		for (int k = 0; k < cosmeticSlotGrids.Length; k++)
		{
			cosmeticSlotGrids[k].UpdateSelected();
		}
		UpdatePresets();
	}

	private bool IsPresetCurrentlySelected(int index)
	{
		List<string> preset = SavegameManager.CurrentSavegame.SavedCharacterEditorPresets[index];
		if (SavegameManager.CurrentSavegame.PlayerColorIndex.ToString() != preset[0])
		{
			return false;
		}
		if (SavegameManager.CurrentSavegame.NoseColorIndex.ToString() != preset[1])
		{
			return false;
		}
		if (SavegameManager.CurrentSavegame.ShirtColorIndex.ToString() != preset[2])
		{
			return false;
		}
		if (SavegameManager.CurrentSavegame.PantsColorIndex.ToString() != preset[3])
		{
			return false;
		}
		if (SavegameManager.CurrentSavegame.ShoeColorIndex.ToString() != preset[4])
		{
			return false;
		}
		foreach (string config in SavegameManager.CurrentSavegame.EquippedCosmeticConfigs)
		{
			if (!config.Contains("_DEFAULT_") && !preset.Contains(config))
			{
				return false;
			}
		}
		for (int i = 5; i < preset.Count; i++)
		{
			if (!preset[i].Contains("_DEFAULT_") && !SavegameManager.CurrentSavegame.EquippedCosmeticConfigs.Contains(preset[i]))
			{
				return false;
			}
		}
		return true;
	}

	private void OnAddPresetClicked()
	{
		List<string> preset = new List<string>();
		preset.Add(SavegameManager.CurrentSavegame.PlayerColorIndex.ToString());
		preset.Add(SavegameManager.CurrentSavegame.NoseColorIndex.ToString());
		preset.Add(SavegameManager.CurrentSavegame.ShirtColorIndex.ToString());
		preset.Add(SavegameManager.CurrentSavegame.PantsColorIndex.ToString());
		preset.Add(SavegameManager.CurrentSavegame.ShoeColorIndex.ToString());
		preset.AddRange(SavegameManager.CurrentSavegame.EquippedCosmeticConfigs);
		SavegameManager.CurrentSavegame.SavedCharacterEditorPresets.Add(preset);
		UpdatePresets();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
