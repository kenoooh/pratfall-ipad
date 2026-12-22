#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Collections;
#if !IOS && !DISABLE_STEAMWORKS
using Steamworks;
#endif

[GlobalClass]
public partial class PauseMenuUIViewController : UIViewControllerBase, ILifecycleHandler
{
	public static PauseMenuUIViewController Instance;

	public static Action OnShow;

	public static Action OnHide;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public PackedScene OptionsUiPrefab;

	[Export(PropertyHint.None, "")]
	public PackedScene PlayerVoiceUiPrefab;

	[Export(PropertyHint.None, "")]
	public Node PlayerVoiceUiRoot;

	[Export(PropertyHint.None, "")]
	public Control PlayerVoiceUiPanel;

	[Export(PropertyHint.None, "")]
	public Button DebugMenuButton;

	[Export(PropertyHint.None, "")]
	public Button ContinueButton;

	[Export(PropertyHint.None, "")]
	public Button QuickRestartButton;

	[Export(PropertyHint.None, "")]
	public Button InviteButton;

	[Export(PropertyHint.None, "")]
	public Button WishlistButton;

	[Export(PropertyHint.None, "")]
	public Button KillSelfButton;

	[Export(PropertyHint.None, "")]
	public Button GoToParkButton;

	[Export(PropertyHint.None, "")]
	public Button MainMenuButton;

	[Export(PropertyHint.None, "")]
	public Button QuitGameButton;

	[Export(PropertyHint.None, "")]
	public Button DiscordButton;

	[Export(PropertyHint.None, "")]
	public Button CopyButton;

	[Export(PropertyHint.None, "")]
	public Control SteamVoiceRoot;

	[Export(PropertyHint.None, "")]
	public Control EosVoiceRoot;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl EosDeviceCarousel;

	[Export(PropertyHint.None, "")]
	public Control[] RoomCodeUiNodes;

	[Export(PropertyHint.None, "")]
	public Label RoomCodeLabel;

	[Export(PropertyHint.None, "")]
	public Texture2D ShowIcon;

	[Export(PropertyHint.None, "")]
	public Texture2D HideIcon;

	[Export(PropertyHint.None, "")]
	public Button ShowRoomCodeButton;

	[Export(PropertyHint.None, "")]
	public Label VersionLabel;

	[Export(PropertyHint.None, "")]
	public Label NatLabel;

	[Export(PropertyHint.None, "")]
	public Label PlayerNumber;

	private readonly Array<string> _eosDeviceNames = new Array<string>();

	private readonly List<PlayerVoiceUiController> _voiceUiControllers = new List<PlayerVoiceUiController>(4);

	private bool _isInputEnabled;

	private OptionsUIViewController _optionsViewController;

	private bool _isRoomCodeVisible;

	private int _cachedPlayerCount = -1;

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
#if !IOS && !DISABLE_STEAMWORKS
		SteamFriends.OnGameOverlayActivated += SteamFriendsOnOnGameOverlayActivated;
#endif
		InputManager.OnCurrentControllerConnectionChanged = (Action<bool>)Delegate.Combine(InputManager.OnCurrentControllerConnectionChanged, new Action<bool>(OnCurrentControllerConnectionChanged));
		PlayerManager.OnPlayerJoined = (Action<Player>)Delegate.Combine(PlayerManager.OnPlayerJoined, new Action<Player>(OnPlayerJoined));
		PlayerManager.OnPlayerLeft = (Action<Player>)Delegate.Combine(PlayerManager.OnPlayerLeft, new Action<Player>(OnPlayerLeft));
	}

	public void OnStart()
	{
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Combine(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
	}

	public void OnDestroy()
	{
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Remove(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
	}

	private void OnPostLevelLoad()
	{
		if (DialogUIViewController.Instance.IsValid() && DialogUIViewController.Instance.IsVisible())
		{
			DialogUIViewController.Instance.Hide();
		}
		if (ManagePlayerUIViewController.Instance.IsValid() && ManagePlayerUIViewController.Instance.IsVisible())
		{
			ManagePlayerUIViewController.Instance.Hide();
		}
		Hide();
	}

	public override void _Ready()
	{
		base._Ready();
		VersionLabel.Text = $"{RenderingServer.GetCurrentRenderingDriverName()} | {Network.LobbyBackendType} | {Game.Version.GetVersion()}";
		ContinueButton.GrabFocus();
		if (PlayerVoiceUiPanel.IsValid())
		{
			PlayerVoiceUiPanel.Visible = Network.LobbyManager != null && Network.LobbyManager.IsSupportingMultiplayer();
		}
		if (WishlistButton.IsValid())
		{
			WishlistButton.QueueFree();
		}
		if (Game.IsRunningOnConsole || Game.IsRunningOnMobile)
		{
			DiscordButton.Visible = false;
			ContinueButton.FocusNeighborTop = MainMenuButton.GetPath();
			MainMenuButton.FocusNeighborBottom = ContinueButton.GetPath();
		}
		if (Game.IsRunningOnConsole || Game.IsRunningOnMobile)
		{
			QuitGameButton.Visible = false;
		}
		CopyButton.Visible = !Game.IsRunningOnConsole;
		EosDeviceCarousel.ShowChangedRect = false;
		EosDeviceCarousel.Title.Text = string.Empty;
		EosDeviceCarousel.Title.Visible = false;
		EosDeviceCarousel.Value.AutowrapMode = TextServer.AutowrapMode.Word;
		CarouselUIControl eosDeviceCarousel = EosDeviceCarousel;
		eosDeviceCarousel.OnValueChanged = (Action<int>)Delegate.Combine(eosDeviceCarousel.OnValueChanged, (Action<int>)delegate(int value)
		{
			if (value >= 0 && value < _eosDeviceNames.Count)
			{
				SettingsManager.Current.Audio.VoiceDeviceName = _eosDeviceNames[value];
				SettingsManager.Current.Audio.ApplyVoiceChatDeviceSettings();
				SettingsManager.SaveSettings();
			}
		});
		Network.ConnectionManager?.UpdateNatType(delegate(NetworkNatType natType)
		{
			if (natType != NetworkNatType.NotSupported && natType != NetworkNatType.Unknown && NatLabel.IsValid())
			{
				NatLabelHelper.Show(NatLabel, natType);
			}
		});
	}

	public override void ViewDidAppear()
	{
		base.ViewDidAppear();
		ContinueButton.GrabFocus();
		CheckRoomCodeUiVisibility();
		if (InviteButton.IsValid())
		{
			InviteButton.Visible = Network.LobbyManager != null && Network.LobbyManager.IsSupportingMultiplayer();
		}
		_isInputEnabled = true;
		GameModeBaseConfig gamemode = GameModeManager.Instance.GetCurrentMode();
		if (gamemode.IsValid() && WorldEntity.Instance.IsValid() && !WorldEntity.Instance.IsHub)
		{
			QuickRestartButton.Visible = gamemode.ModeType == GameModeType.Speedrun;
			if (SystemArguments.HasFlag("--QuickRestart"))
			{
				QuickRestartButton.Visible = true;
			}
		}
		else
		{
			QuickRestartButton.Visible = false;
		}
		foreach (PlayerVoiceUiController voiceUiController in _voiceUiControllers)
		{
			voiceUiController.UpdateBlockReportButtons();
			voiceUiController.UpdateUI();
		}
		UpdateVoiceSettingsUI();
	}

	public override void _ExitTree()
	{
		base._ExitTree();
#if !IOS && !DISABLE_STEAMWORKS
		SteamFriends.OnGameOverlayActivated -= SteamFriendsOnOnGameOverlayActivated;
#endif
		InputManager.OnCurrentControllerConnectionChanged = (Action<bool>)Delegate.Remove(InputManager.OnCurrentControllerConnectionChanged, new Action<bool>(OnCurrentControllerConnectionChanged));
		PlayerManager.OnPlayerJoined = (Action<Player>)Delegate.Remove(PlayerManager.OnPlayerJoined, new Action<Player>(OnPlayerJoined));
		PlayerManager.OnPlayerLeft = (Action<Player>)Delegate.Remove(PlayerManager.OnPlayerLeft, new Action<Player>(OnPlayerLeft));
	}

	private void SteamFriendsOnOnGameOverlayActivated(bool open)
	{
		if (!InputManager.IsCursorVisible && open)
		{
			Show();
		}
	}

	private void OnCurrentControllerConnectionChanged(bool connected)
	{
		if (!connected)
		{
			Show();
		}
	}

	private void OnPlayerJoined(Player player)
	{
		CreateVoiceUiController(player.LobbyMember);
	}

	private void OnPlayerLeft(Player player)
	{
		DestroyVoiceUiController(player.LobbyMember);
	}

	public override void OnUIUpdate(double delta)
	{
		base.OnUIUpdate(delta);
		if (!InputManager.IsCursorVisible || !_isInputEnabled || !this.IsValid())
		{
			return;
		}
		if (Input.IsActionJustPressed(InputActions.TogglePauseMenu))
		{
			WaitFrameJob.Create(delegate
			{
				if (this.IsValid())
				{
					Hide();
				}
			}, 1uL);
		}
		if (Input.IsActionJustPressed(InputActions.UiCancel))
		{
			WaitFrameJob.Create(delegate
			{
				if (this.IsValid())
				{
					GetViewport().SetInputAsHandled();
					OnContinueButtonClicked();
				}
			}, 1uL);
		}
		if (_cachedPlayerCount != _voiceUiControllers.Count)
		{
			_cachedPlayerCount = _voiceUiControllers.Count;
			PlayerNumber.Text = $"{_cachedPlayerCount}/{Network.LobbyManager.MaxLobbyMembers}";
		}
	}

	public override void Show()
	{
		if (!IsVisible())
		{
			KillSelfButton.Visible = !IsRespawnButtonDisabled();
			GoToParkButton.Disabled = !LevelManager.Instance.IsValid() || !LevelManager.Instance.NetworkComponent.HasAuthority();
			GoToParkButton.FocusMode = (Control.FocusModeEnum)(GoToParkButton.Disabled ? 0 : 2);
			if (WorldEntity.Instance.IsValid() && WorldEntity.Instance.IsHub)
			{
				GoToParkButton.Visible = false;
			}
			else
			{
				GoToParkButton.Visible = true;
			}
			EnsureVoiceUiControllersExist();
			if (Player.LocalPlayer.IsValid())
			{
				Player.LocalPlayer.SetPauseMode(isPaused: true);
			}
			ContinueButton.GrabFocus();
			InputManager.Instance.RequestShowCursor(this);
			OnShow?.Invoke();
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
			_isInputEnabled = true;
			InputManager.Instance.ReleaseShowCursor(this);
			OnHide?.Invoke();
		}
		base.Hide();
	}

	private void EnsureVoiceUiControllersExist()
	{
		if (Network.LobbyManager == null || !Network.LobbyManager.IsSupportingMultiplayer())
		{
			return;
		}
		CreateVoiceUiController(Network.LobbyManager.LocalLobbyMember);
		foreach (NetworkLobbyMember member in Network.LobbyManager.LobbyMembers)
		{
			if (!(member == null) && !member.IsLocal)
			{
				CreateVoiceUiController(member);
			}
		}
	}

	private void CreateVoiceUiController(NetworkLobbyMember member)
	{
		if (Network.LobbyManager.IsSupportingMultiplayer() && PlayerVoiceUiRoot.IsValid() && !(member == null) && Network.VoiceManager.GetVoicePlayer(member.Index, out var voicePlayer) && voicePlayer is NetworkVoicePlayerComponent voiceComponent)
		{
			PlayerVoiceUiController controller = GetVoiceUiController(member);
			if (!controller.IsValid())
			{
				controller = PlayerVoiceUiPrefab.Instantiate<PlayerVoiceUiController>(PackedScene.GenEditState.Disabled);
				PlayerVoiceUiRoot.AddChild(controller, forceReadableName: false, InternalMode.Disabled);
				_voiceUiControllers.Add(controller);
				controller.MuteButton.FocusNeighborLeft = ContinueButton.GetPath();
			}
			controller.SetVoiceComponent(voiceComponent, member);
		}
	}

	private void DestroyVoiceUiController(NetworkLobbyMember member)
	{
		if (Network.LobbyManager.IsSupportingMultiplayer())
		{
			PlayerVoiceUiController controller = GetVoiceUiController(member);
			if (controller.IsValid())
			{
				_voiceUiControllers.Remove(controller);
				controller.QueueFree();
			}
		}
	}

	private PlayerVoiceUiController GetVoiceUiController(NetworkLobbyMember member)
	{
		if (member == null)
		{
			return null;
		}
		foreach (PlayerVoiceUiController controller in _voiceUiControllers)
		{
			if (controller.IsValid() && controller.PlayerComponent.GetOwnerIndex() == member.Index)
			{
				return controller;
			}
		}
		return null;
	}

	private void UpdateVoiceSettingsUI()
	{
		if (Network.LobbyBackendType == NetworkBackendType.Eos)
		{
			SteamVoiceRoot.Visible = false;
			EosVoiceRoot.Visible = false;
			EosRtcManager.UpdateInputDevices(delegate(List<EosNetworkVoiceDevice> devices)
			{
				_eosDeviceNames.Clear();
				if (devices.Count > 0)
				{
					foreach (EosNetworkVoiceDevice current in devices)
					{
						_eosDeviceNames.Add(current.DeviceName);
					}
					EosVoiceRoot.Visible = true;
					EosDeviceCarousel.SetValues(_eosDeviceNames);
					EosDeviceCarousel.SetCurrentValue(GetCurrentDeviceIndex(devices), sendNotification: false);
				}
			});
		}
		else
		{
			SteamVoiceRoot.Visible = true;
			EosVoiceRoot.Visible = false;
		}
	}

	private int GetCurrentDeviceIndex(List<EosNetworkVoiceDevice> devices)
	{
		for (int i = 0; i < devices.Count; i++)
		{
			if (devices[i].DeviceName == SettingsManager.Current.Audio.VoiceDeviceName)
			{
				return i;
			}
		}
		return 0;
	}

	private void CheckRoomCodeUiVisibility()
	{
		SetRoomCodeUiVisible(isVisible: false, force: true);
		string roomCode = GetRoomCode();
		Control[] roomCodeUiNodes;
		if (!string.IsNullOrEmpty(roomCode) && Network.LobbyManager.IsLobbyOwner)
		{
			RoomCodeLabel.Text = roomCode;
			roomCodeUiNodes = RoomCodeUiNodes;
			foreach (Control node in roomCodeUiNodes)
			{
				if (node.IsValid())
				{
					node.Visible = true;
				}
			}
			return;
		}
		roomCodeUiNodes = RoomCodeUiNodes;
		foreach (Control node2 in roomCodeUiNodes)
		{
			if (node2.IsValid())
			{
				node2.Visible = false;
			}
		}
	}

	private void SetRoomCodeUiVisible(bool isVisible, bool force = false)
	{
		if (_isRoomCodeVisible != isVisible || force)
		{
			_isRoomCodeVisible = isVisible;
			RoomCodeLabel.Visible = _isRoomCodeVisible;
			ShowRoomCodeButton.Icon = (_isRoomCodeVisible ? HideIcon : ShowIcon);
		}
	}

	private static string GetRoomCode()
	{
		if (Network.LobbyManager != null && Network.LobbyManager.IsSupportingMultiplayer() && Network.LobbyManager.CurrentLobby != null)
		{
			return Network.LobbyManager.CurrentLobby.RoomCode;
		}
		return null;
	}

	private static bool CanShowRoomCode()
	{
		return SettingsManager.Current.General.LobbyVisibility == LobbyVisibilityMode.Public;
	}

	private static void ShowRoomCodeErrorDialog(Action<bool> onComplete)
	{
		DialogUIShowOptions options = new DialogUIShowOptions
		{
			Title = Localization.DialogLobbyCodeTitleText,
			Message = Localization.DialogLobbyCodeText,
			OkButtonText = Localization.DialogYesText,
			CancelButtonText = Localization.DialogNoText
		};
		DialogUIViewController.Instance.Show(options, onComplete);
	}

	private void OnGoToParkClicked()
	{
		if (_isInputEnabled)
		{
			_isInputEnabled = true;
			DialogHelper.ShowBackToParkDialog(Hide);
		}
	}

	private void OnContinueButtonClicked()
	{
		if (_isInputEnabled)
		{
			_isInputEnabled = true;
			Hide();
		}
	}

	private void OnQuickRestartButtonClicked()
	{
		if (_isInputEnabled)
		{
			_isInputEnabled = true;
			Hide();
			GameController.Instance.QuickRestart();
		}
	}

	private void OnShowInviteOverlayButtonClicked()
	{
		Network.LobbyManager?.ShowInviteOverlay();
	}

	private void OnOptionsButtonClicked()
	{
		if (_isInputEnabled)
		{
			_isInputEnabled = true;
			if (OptionsUiPrefab.IsValid())
			{
				if (!_optionsViewController.IsValid())
				{
					_optionsViewController = OptionsUiPrefab.Instantiate<OptionsUIViewController>(PackedScene.GenEditState.Disabled);
					if (_optionsViewController.IsValid() && RootLayer.IsValid())
					{
						RootLayer.AddChild(_optionsViewController, forceReadableName: false, InternalMode.Disabled);
					}
				}
				if (_optionsViewController.IsValid())
				{
					_optionsViewController.Show();
				}
			}
			else
			{
				Log.Error("Cannot open options because the options scene is not assigned.", null, null, 0);
			}
		}
	}

	private void OnDiscordButtonClicked()
	{
		if (BuildHelper.IsValid())
		{
			OS.ShellOpen("discord://-/invite/cFMHztJXDJ");
		}
		else
		{
			OS.ShellOpen("discord://-/invite/VprKvUQHKq");
		}
	}

	private void OnBackToMainMenuButtonClicked()
	{
		if (_isInputEnabled)
		{
			_isInputEnabled = true;
			DialogHelper.ShowBackToMainMenuDialog();
		}
	}

	private void OnDebugMenuButtonClicked()
	{
		if (_isInputEnabled)
		{
			_isInputEnabled = true;
			Hide();
			ControllerDebugUIController.Instance.Show();
		}
	}

	private void OnQuitButtonClicked()
	{
		if (_isInputEnabled)
		{
			_isInputEnabled = true;
			DialogHelper.ShowQuitGameDialog();
		}
	}

	private void OnKillSelfButtonClicked()
	{
		if (_isInputEnabled)
		{
			_isInputEnabled = true;
			Hide();
			if (!IsRespawnButtonDisabled())
			{
				Player.LocalPlayer.HitPointsComponent.TakeDamage(250);
			}
		}
	}

	private void OnWishlistButtonClicked()
	{
		if (Steam.OpenSteamWishlistOverlay(4244510u))
		{
			Analytics.Track("OpenSteamWishlistOverlay");
		}
	}

	private void OnSteamVoiceSettingsButtonPressed()
	{
		if (SteamVoiceSettingsHelper.Instance.IsValid())
		{
			SteamVoiceSettingsHelper.Instance.OpenSteamVoiceSettings();
		}
	}

	private void OnShowRoomCodeButtonClicked()
	{
		if (!CanShowRoomCode())
		{
			ShowRoomCodeErrorDialog(delegate(bool result)
			{
				if (result)
				{
					SettingsManager.Current.General.LobbyVisibility = LobbyVisibilityMode.Public;
					SettingsManager.Current.General.ApplyLobbyVisibility();
					SettingsManager.SaveSettings();
					OnShowRoomCodeButtonClicked();
				}
			});
		}
		else
		{
			SetRoomCodeUiVisible(!_isRoomCodeVisible);
		}
	}

	private void OnCopyRoomCodeButtonClicked()
	{
		if (!CanShowRoomCode())
		{
			ShowRoomCodeErrorDialog(delegate(bool result)
			{
				if (result)
				{
					SettingsManager.Current.General.LobbyVisibility = LobbyVisibilityMode.Public;
					SettingsManager.Current.General.ApplyLobbyVisibility();
					SettingsManager.SaveSettings();
					OnCopyRoomCodeButtonClicked();
				}
			});
			return;
		}
		string roomCode = GetRoomCode();
		if (string.IsNullOrEmpty(roomCode))
		{
			return;
		}
		try
		{
			DisplayServer.ClipboardSet(roomCode);
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
	}

	private static bool IsRespawnButtonDisabled()
	{
		if (WorldEntity.Instance.IsValid() && !WorldEntity.Instance.IsHub && Player.LocalPlayer.IsValid())
		{
			return Player.LocalPlayer.DeathComponent.IsDead();
		}
		return true;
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
