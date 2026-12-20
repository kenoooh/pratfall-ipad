using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Epic.OnlineServices;
using Godot;

public partial class ManageBlockedPlayersUIViewController : UIViewControllerBase, ILifecycleHandler
{
	public static ManageBlockedPlayersUIViewController Instance;

	[Export(PropertyHint.None, "")]
	public PackedScene BlockedPlayerEntryUIPrefab;

	[Export(PropertyHint.None, "")]
	public Control ListControl;

	private List<BlockedPlayerUIControl> _spawnedControls = new List<BlockedPlayerUIControl>();

	private int _listGeneration;

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
	}

	public override void Show()
	{
		if (!IsVisible())
		{
			if (Player.LocalPlayer.IsValid())
			{
				Player.LocalPlayer.SetPauseMode(isPaused: true);
			}
			InputManager.Instance.RequestShowCursor(this);
			UpdateList();
		}
		base.Show();
	}

	public override void Hide()
	{
		if (IsVisible())
		{
			if (Player.LocalPlayer.IsValid())
			{
				Player.LocalPlayer.SetPauseMode(isPaused: false);
			}
			InputManager.Instance.ReleaseShowCursor(this);
		}
		base.Hide();
	}

	public override void OnUIUpdate(double delta)
	{
		base.OnUIUpdate(delta);
		foreach (BlockedPlayerUIControl spawnedControl in _spawnedControls)
		{
			spawnedControl.OnUIUpdate(delta);
		}
	}

	private void UpdateList()
	{
		_listGeneration++;
		foreach (BlockedPlayerUIControl spawnedControl in _spawnedControls)
		{
			spawnedControl.QueueFree();
		}
		_spawnedControls.Clear();
		List<LocalBlockListEntry> blockedPlayers = LocalBlockListManager.GetBlockedPlayers();
		foreach (LocalBlockListEntry playerEntry in blockedPlayers)
		{
			BlockedPlayerUIControl instance = BlockedPlayerEntryUIPrefab.Instantiate<BlockedPlayerUIControl>(PackedScene.GenEditState.Disabled);
			instance.LoadWithPlayer(playerEntry);
			instance.OnUnblocked = (Action)Delegate.Combine(instance.OnUnblocked, new Action(UpdateList));
			ListControl.AddChild(instance, forceReadableName: false, InternalMode.Disabled);
			_spawnedControls.Add(instance);
		}
		ResolveCurrentUserNames(blockedPlayers);
	}

	private void ResolveCurrentUserNames(List<LocalBlockListEntry> blockedPlayers)
	{
		if (!EosManager.IsInitialized || !EosManager.IsLoggedIn)
		{
			return;
		}
		List<BlockedPlayerUIControl> rows = new List<BlockedPlayerUIControl>();
		List<ProductUserId> ids = new List<ProductUserId>();
		List<string> storedNames = new List<string>();
		for (int i = 0; i < blockedPlayers.Count && i < _spawnedControls.Count; i++)
		{
			LocalBlockListEntry playerEntry = blockedPlayers[i];
			if (GamePlatformUser.IsSamePlatform(playerEntry.PlatformType, Game.Platform.GetPlatform()))
			{
				rows.Add(_spawnedControls[i]);
				ids.Add(ProductUserId.FromString(playerEntry.PlayerId));
				storedNames.Add(playerEntry.PlayerName);
			}
		}
		if (ids.Count == 0)
		{
			return;
		}
		for (int j = 0; j < rows.Count; j++)
		{
			rows[j].ApplyResolvedName("");
		}
		int generation = _listGeneration;
		EosManager.ResolveUserNames(ids, delegate(bool success, List<string> usernames)
		{
			if (this.IsValid() && generation == _listGeneration)
			{
				if (!success)
				{
					for (int k = 0; k < rows.Count; k++)
					{
						rows[k].ApplyResolvedName(storedNames[k]);
					}
				}
				else
				{
					for (int l = 0; l < usernames.Count && l < rows.Count; l++)
					{
						if (usernames[l].IsNotNullOrEmpty())
						{
							rows[l].ApplyResolvedName(usernames[l]);
						}
						else
						{
							rows[l].ApplyResolvedName(storedNames[l]);
						}
					}
				}
			}
		});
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

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
