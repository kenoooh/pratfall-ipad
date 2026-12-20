using System;
using System.Collections.Generic;
using Godot;
#if !IOS && !DISABLE_STEAMWORKS
using Steamworks;
#endif

[GlobalClass]
public partial class ModUIViewController : UIViewControllerBase
{
	[Export(PropertyHint.None, "")]
	public Control ModEntriesParent;

	[Export(PropertyHint.None, "")]
	public PackedScene ModEntryPrefab;

	[Export(PropertyHint.None, "")]
	public Label DetailTitleLabel;

	[Export(PropertyHint.None, "")]
	public Label DetailSubtitleLabel;

	[Export(PropertyHint.None, "")]
	public Label DetailBodyLabel;

	[Export(PropertyHint.None, "")]
	public ButtonPromptControl BackButtonPrompt;

	[Export(PropertyHint.None, "")]
	public Control ShowGamepadControl;

	[Export(PropertyHint.None, "")]
	public Control ShowKeyboardControl;

	private readonly List<ModEntryUIController> _entries = new List<ModEntryUIController>(16);

	private readonly Dictionary<string, int> _indexMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

	private ModEntryUIController _selectedEntry;

	private InputSource _lastInputSource;

	public override void _EnterTree()
	{
		base._EnterTree();
		if (BackButtonPrompt.IsValid())
		{
			ButtonPromptControl backButtonPrompt = BackButtonPrompt;
			backButtonPrompt.OnButtonPressed = (Action<ButtonPromptControl>)Delegate.Combine(backButtonPrompt.OnButtonPressed, new Action<ButtonPromptControl>(OnButtonPressed));
		}
	}

	public override void ViewDidAppear()
	{
		base.ViewDidAppear();
		ModManager.OnModsLoaded = (Action)Delegate.Combine(ModManager.OnModsLoaded, new Action(CreateEntries));
		CreateEntries();
	}

	public override void ViewDidDisappear()
	{
		base.ViewDidDisappear();
		ModManager.OnModsLoaded = (Action)Delegate.Remove(ModManager.OnModsLoaded, new Action(CreateEntries));
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		if (BackButtonPrompt.IsValid())
		{
			ButtonPromptControl backButtonPrompt = BackButtonPrompt;
			backButtonPrompt.OnButtonPressed = (Action<ButtonPromptControl>)Delegate.Remove(backButtonPrompt.OnButtonPressed, new Action<ButtonPromptControl>(OnButtonPressed));
		}
	}

	private void OnButtonPressed(ButtonPromptControl prompt)
	{
		CloseModUI();
	}

	private void OnButtonPressed(ModEntryUIController entry)
	{
		if (entry.IsValid())
		{
			ToggleEntry(entry);
			SortEntries();
		}
	}

	private void OnSteamWorkshopButtonPressed()
	{
#if !IOS && !DISABLE_STEAMWORKS
		if (SteamClient.IsValid)
		{
			SteamFriends.OpenWebOverlay($"https://steamcommunity.com/app/{SteamClient.AppId}/workshop/browse/");
		}
#endif
	}

	private void OnSteamWorkshopItemButtonPressed()
	{
#if !IOS && !DISABLE_STEAMWORKS
		if (SteamClient.IsValid && _selectedEntry != null && _selectedEntry.Manifest != null && _selectedEntry.Manifest.SteamWorkshopManifest != null)
		{
			SteamWorkshopManifest manifest = _selectedEntry.Manifest.SteamWorkshopManifest;
			if (manifest.WorkshopId != 0L)
			{
				SteamFriends.OpenWebOverlay($"steam://url/CommunityFilePage/{manifest.WorkshopId}");
			}
		}
#endif
	}

	private void OnModEntrySelected(ModEntryUIController entry)
	{
		if (entry.IsValid())
		{
			SetModDetail(entry, entry.Manifest);
		}
	}

	private void CloseModUI()
	{
		WaitFrameJob.Create(delegate
		{
			if (this.IsValid())
			{
				Hide();
			}
		}, 1uL);
	}

	public override void OnUIUpdate(double delta)
	{
		base.OnUIUpdate(delta);
		if (InputManager.IsCursorVisible)
		{
			UpdateInputChange();
		}
	}

	public override void _Input(InputEvent inputEvent)
	{
		base._Input(inputEvent);
		if (!IsVisible() || !InputManager.IsCursorVisible || !inputEvent.IsActionPressed(InputActions.UiCancel))
		{
			return;
		}
		WaitFrameJob.Create(delegate
		{
			if (this.IsValid())
			{
				GetViewport().SetInputAsHandled();
				Hide();
			}
		}, 1uL);
	}

	private void UpdateInputChange()
	{
		InputSource inputSource = InputManager.LastInputSource;
		if (inputSource != _lastInputSource)
		{
			if (InputManager.IsInputSourceGamepad(inputSource))
			{
				ShowKeyboardControl.Visible = false;
				ShowGamepadControl.Visible = true;
			}
			if (InputManager.IsInputSourceKeyboardOrMouse(inputSource))
			{
				ShowGamepadControl.Visible = false;
				ShowKeyboardControl.Visible = true;
			}
		}
	}

	private void CreateEntries()
	{
		ClearEntries();
		foreach (ModManifest mod in ModManager.Mods)
		{
			ModEntryUIController entry = ModEntryPrefab.Instantiate<ModEntryUIController>(PackedScene.GenEditState.Disabled);
			entry.SetManifest(mod);
			entry.SetLoaded(ModManager.IsModEnabled(mod));
			entry.OnButtonPressed = (Action<ModEntryUIController>)Delegate.Combine(entry.OnButtonPressed, new Action<ModEntryUIController>(OnButtonPressed));
			entry.OnFocus = (Action<ModEntryUIController>)Delegate.Combine(entry.OnFocus, new Action<ModEntryUIController>(OnModEntrySelected));
			ModEntriesParent.AddChild(entry, forceReadableName: false, InternalMode.Disabled);
			_entries.Add(entry);
		}
		SortEntries();
		if (_entries.Count > 0)
		{
			ModEntryUIController entry2 = _entries[0];
			if (entry2.IsValid())
			{
				entry2.GrabFocus();
			}
		}
		else if (BackButtonPrompt.IsValid())
		{
			BackButtonPrompt.GrabFocus();
		}
	}

	private void ToggleEntry(ModEntryUIController entry)
	{
		if (entry.IsValid() && entry.Manifest != null)
		{
			ModManifest manifest = entry.Manifest;
			if (ModManager.IsModEnabled(manifest))
			{
				ModManager.DisableMod(manifest);
				entry.SetLoaded(isLoaded: false);
			}
			else
			{
				ModManager.EnableMod(manifest);
				entry.SetLoaded(isLoaded: true);
			}
		}
	}

	private void SortEntries()
	{
		if (_entries.Count == 0)
		{
			return;
		}
		_indexMap.Clear();
		for (int i = 0; i < ModManager.LoadedMods.Count; i++)
		{
			string name = ModManager.LoadedMods[i];
			if (!string.IsNullOrEmpty(name))
			{
				_indexMap.TryAdd(name, i);
			}
		}
		_entries.Sort(delegate(ModEntryUIController a, ModEntryUIController b)
		{
			ModManifest modManifest = a?.Manifest;
			ModManifest modManifest2 = b?.Manifest;
			if (modManifest == null && modManifest2 == null)
			{
				return 0;
			}
			if (modManifest == null)
			{
				return 1;
			}
			if (modManifest2 == null)
			{
				return -1;
			}
			bool flag = !string.IsNullOrEmpty(modManifest.DirectoryName) && _indexMap.ContainsKey(modManifest.DirectoryName);
			bool flag2 = !string.IsNullOrEmpty(modManifest2.DirectoryName) && _indexMap.ContainsKey(modManifest2.DirectoryName);
			if (flag & flag2)
			{
				return _indexMap[modManifest.DirectoryName].CompareTo(_indexMap[modManifest2.DirectoryName]);
			}
			if (flag)
			{
				return -1;
			}
			if (flag2)
			{
				return 1;
			}
			string strA = (string.IsNullOrEmpty(modManifest.Name) ? modManifest.DirectoryName : modManifest.Name);
			string strB = (string.IsNullOrEmpty(modManifest2.Name) ? modManifest2.DirectoryName : modManifest2.Name);
			return string.Compare(strA, strB, StringComparison.OrdinalIgnoreCase);
		});
		for (int i2 = 0; i2 < _entries.Count; i2++)
		{
			ModEntryUIController entry = _entries[i2];
			if (entry.IsValid())
			{
				if (entry.GetParent() == ModEntriesParent)
				{
					ModEntriesParent.MoveChild(entry, i2);
					continue;
				}
				ModEntriesParent.AddChild(entry, forceReadableName: false, InternalMode.Disabled);
				ModEntriesParent.MoveChild(entry, i2);
			}
		}
	}

	private void ClearEntries()
	{
		foreach (ModEntryUIController entry in _entries)
		{
			entry.QueueFree();
		}
		_entries.Clear();
	}

	private void SetModDetail(ModEntryUIController entry, ModManifest manifest)
	{
		if (_selectedEntry == entry)
		{
			return;
		}
		_selectedEntry = entry;
		if (manifest != null)
		{
			DetailTitleLabel.Text = manifest.Name;
			if (manifest.IsSteamWorkshopMod)
			{
				DetailSubtitleLabel.Text = $"{manifest.Author} - {manifest.Version} - {Localization.SteamWorkshopText}";
			}
			else
			{
				DetailSubtitleLabel.Text = manifest.Author + " - " + manifest.Version;
			}
			DetailBodyLabel.Text = manifest.Description;
		}
		else
		{
			DetailTitleLabel.Text = string.Empty;
			DetailSubtitleLabel.Text = string.Empty;
			DetailBodyLabel.Text = string.Empty;
		}
	}
}
