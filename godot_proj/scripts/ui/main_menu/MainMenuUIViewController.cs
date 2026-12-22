#define QH_CRASH_REPORTER_ENABLED
using System;
using Godot;
using Godot.Collections;

[GlobalClass]
public partial class MainMenuUIViewController : UIViewControllerBase
{
	public static MainMenuUIViewController Instance;

	private static int _showCount;

	private static bool _autoStartCave;

	private static bool _hasShownAnalyticsPopup;

	private static bool _hasRandomizedPlayerColors;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public PackedScene OptionsUiPrefab;

	[Export(PropertyHint.None, "")]
	public PackedScene CreditsUiPrefab;

	[Export(PropertyHint.None, "")]
	public PackedScene ModUiPrefab;

	[Export(PropertyHint.None, "")]
	public PackedScene HostUiPrefab;

	[Export(PropertyHint.None, "")]
	public PackedScene JoinUiPrefab;

	[Export(PropertyHint.None, "")]
	public Button HostButton;

	[Export(PropertyHint.None, "")]
	public Button JoinButton;

	[Export(PropertyHint.None, "")]
	public Button ModButton;

	[Export(PropertyHint.None, "")]
	public Button DiscordButton;

	[Export(PropertyHint.None, "")]
	public Button QuitButton;

	[Export(PropertyHint.None, "")]
	public Label VersionLabel;

	[Export(PropertyHint.None, "")]
	public Label NatLabel;

	[Export(PropertyHint.None, "")]
	public Control CopyAnalyticsIdButton;

	[Export(PropertyHint.None, "")]
	public Control DemoInfoBox;

	[Export(PropertyHint.None, "")]
	public Control HalloweenInfoBox;

	[Export(PropertyHint.None, "")]
	public TextureRect HalloweenInfoTextureRect;

	[Export(PropertyHint.File, "*.png")]
	public string HalloweenInfoTexturePath;

	[Export(PropertyHint.None, "")]
	public Control PetButtonPromptRoot;

	[Export(PropertyHint.None, "")]
	public TextureRect LogoTexture;

	[Export(PropertyHint.None, "")]
	public Dictionary<string, Texture2D> LogoTextures;

	[Export(PropertyHint.None, "")]
	public Control HostButtonInfoBoxRoot;

	[Export(PropertyHint.None, "")]
	public bool EnableNetworkBackendSelection = true;

	private OptionsUIViewController _optionsViewController;

	private CreditsUIViewController _creditsViewController;

	private ModUIViewController _modViewController;

	private NetworkSelectUIViewController _hostViewController;

	private JoinUIViewController _joinViewController;

	private readonly TaskQueue _tasks = new TaskQueue();

	private bool _isInputEnabled;

	private bool _hasNatType;

	private bool _isCheckingNatType;

	public override void _EnterTree()
	{
		base._EnterTree();
		HostButton.FocusEntered += HostButtonOnFocusEntered;
		HostButton.FocusExited += HostButtonOnFocusExited;
		InputManager.Instance.RequestShowCursor(this);
		if (MainMenuAmbienceAudio.Instance.IsValid())
		{
			MainMenuAmbienceAudio.Instance.SetPlaying(isPlaying: true);
		}
		if (ModManager.ShouldHideModLoaderUi && ModButton.IsValid())
		{
			ModButton.Visible = false;
		}
		if (Game.IsRunningOnConsole && DiscordButton.IsValid())
		{
			DiscordButton.Visible = false;
		}
		if ((Game.IsRunningOnConsole || Game.IsRunningOnMobile) && QuitButton.IsValid())
		{
			QuitButton.Visible = false;
		}
		if (!EnableNetworkBackendSelection && JoinButton.IsValid())
		{
			JoinButton.Visible = false;
		}
		if (!HalloweenManager.IsHalloweenEvent())
		{
			return;
		}
		Texture2D texture = SeasonalEvents.LoadContent<Texture2D>(HalloweenInfoTexturePath);
		if (texture.IsValid() && HalloweenInfoTextureRect.IsValid())
		{
			HalloweenInfoTextureRect.Texture = texture;
			HalloweenInfoBox.Visible = true;
			if (DemoInfoBox.IsValid())
			{
				DemoInfoBox.Visible = false;
			}
		}
	}

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
		MusicManager.Instance.FadeToMusic(MusicType.Menu);
		if (GameEntry.IsFirstLaunch)
		{
			if (!_hasShownAnalyticsPopup)
			{
				_hasShownAnalyticsPopup = true;
				GameController.Instance.ShowAnalyticsDialog(delegate(bool response)
				{
					SettingsManager.Current.General.IsAnalyticsEnabled = response;
					SettingsManager.Current.General.Apply();
					SettingsManager.SaveSettings();
					if (response)
					{
						Analytics.Track("Login");
					}
				});
			}
			if (!_hasRandomizedPlayerColors)
			{
				_hasRandomizedPlayerColors = true;
				SavegameManager.CurrentSavegame.PlayerColorIndex = GD.RandRange(0, GameController.Instance.PlayerColorsConfig.Colors.Length - 1);
				SavegameManager.CurrentSavegame.NoseColorIndex = GD.RandRange(0, GameController.Instance.NoseColorsConfig.Colors.Length - 1);
				SavegameManager.Save();
			}
		}
		else if (_showCount == 0)
		{
			Analytics.Track("Login");
		}
		_ = _showCount;
		_ = 0;
		Game.Platform.SetRichPresence("steam_display", "#Menu");
		if (HostButtonInfoBoxRoot.IsValid())
		{
			HostButtonInfoBoxRoot.Modulate = Colors.Transparent;
		}
		if (Game.IsRunningOnConsole || Game.IsRunningOnMobile)
		{
			DemoInfoBox.Visible = false;
		}
		WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				UISoundManager.Instance.IsEnabled = true;
			}
		}, 0.20000000298023224);
		_showCount++;
		if (_showCount == 1)
		{
			QualityPresets.MeasureMobileHardware(GetViewport());
		}
		GameController.Instance.CanAcceptNetworkInvites = true;
		if (BenchmarkMode.IsRequested() && _showCount == 1)
		{
			float menuSeconds = BenchmarkMode.GetFloatArg("--qh-benchmark-menu-seconds", 0f);
			if (menuSeconds > 0f)
			{
				WaitJob.Create(delegate
				{
					OnLocalModeButtonClicked();
				}, menuSeconds);
			}
			else
			{
				OnLocalModeButtonClicked();
			}
		}
		else if (!SmokeTest.OnMainMenuShown())
		{
			_autoStartCave = OS.IsDebugBuild() && _showCount == 1 && SystemArguments.HasFlag("--qh-auto-start-cave");
			if (OS.IsDebugBuild() && _showCount == 1 && (_autoStartCave || SystemArguments.HasFlag("--qh-auto-start")))
			{
				OnLocalModeButtonClicked();
			}
		}
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		HostButton.FocusEntered -= HostButtonOnFocusEntered;
		HostButton.FocusExited -= HostButtonOnFocusExited;
		InputManager.Instance.ReleaseShowCursor(this);
		UIViewControllerManager.Instance.ClearStack();
		if (MainMenuAmbienceAudio.Instance.IsValid())
		{
			MainMenuAmbienceAudio.Instance.SetPlaying(isPlaying: false);
		}
	}

	public override void ViewDidAppear()
	{
		base.ViewDidAppear();
		_isInputEnabled = true;
		Texture2D texture = LogoTextures["en"];
		if (LogoTextures.TryGetValue(SettingsManager.Current.General.Locale, out var logoTexture))
		{
			texture = logoTexture;
		}
		LogoTexture.Texture = texture;
		CopyAnalyticsIdButton.Visible = Analytics.IsEnabled;
		if (Analytics.IsEnabled)
		{
			VersionLabel.Text = $"{RenderingServer.GetCurrentRenderingDriverName()} | {Game.Version.GetVersion()} | {Analytics.UserId}";
		}
		else
		{
			VersionLabel.Text = RenderingServer.GetCurrentRenderingDriverName() + " | " + Game.Version.GetVersion();
		}
	}

	private void HostButtonOnFocusEntered()
	{
		if (!Game.IsRunningOnConsole && !Game.IsRunningOnMobile && HostButtonInfoBoxRoot.IsValid())
		{
			_tasks.Add(CommonTasks.FadeIn(HostButtonInfoBoxRoot, 0.1));
		}
	}

	private void HostButtonOnFocusExited()
	{
		if (!Game.IsRunningOnConsole && !Game.IsRunningOnMobile && HostButtonInfoBoxRoot.IsValid())
		{
			_tasks.Add(CommonTasks.FadeOut(HostButtonInfoBoxRoot, 0.1));
		}
	}

	public override void _Input(InputEvent inputEvent)
	{
		base._Input(inputEvent);
		if (IsVisible() && InputManager.IsCursorVisible && _isInputEnabled && !Game.IsRunningOnConsole && !Game.IsRunningOnMobile && inputEvent.IsActionPressed(InputActions.UiCancel))
		{
			GetViewport().SetInputAsHandled();
			OnQuitButtonClicked();
		}
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		UpdateNatLabel();
	}

	private void OnLocalModeButtonClicked()
	{
		if (!_isInputEnabled)
		{
			return;
		}
		_isInputEnabled = true;
		Network.EnableOfflineMode(isOffline: true);
		SceneLoadSettings settings = new SceneLoadSettings
		{
			ShowLoadingScreen = true,
			AutoHideLoadingScreen = false
		};
		SceneManager.Instance.LoadScene("res://scenes/game.tscn", settings, delegate(Action callback)
		{
			callback?.Invoke();
			if (_autoStartCave)
			{
				_autoStartCave = false;
				WaitJob.Create(delegate
				{
					if (GameController.Instance.IsValid())
					{
						GameController.Instance.LoadGameplayLevel();
					}
				}, 5.0);
			}
		});
	}

	private void OnHostButtonClicked()
	{
		if (!_isInputEnabled)
		{
			return;
		}
		_isInputEnabled = true;
		if (Game.IsRunningOnConsole || Game.IsRunningOnMobile)
		{
			HostSession(NetworkBackendType.Eos);
		}
		else if (EnableNetworkBackendSelection)
		{
			if (HostUiPrefab.IsValid() && !_hostViewController.IsValid())
			{
				_hostViewController = HostUiPrefab.Instantiate<NetworkSelectUIViewController>(PackedScene.GenEditState.Disabled);
				RootLayer.AddChild(_hostViewController, forceReadableName: false, InternalMode.Disabled);
			}
			_hostViewController.Show();
		}
		else
		{
			HostSession(NetworkBackendType.Native);
		}
	}

	private void OnJoinButtonClicked()
	{
		if (!_isInputEnabled)
		{
			return;
		}
		_isInputEnabled = true;
		if (EnableNetworkBackendSelection)
		{
			if (JoinUiPrefab.IsValid() || !_joinViewController.IsValid())
			{
				_joinViewController = JoinUiPrefab.Instantiate<JoinUIViewController>(PackedScene.GenEditState.Disabled);
				RootLayer.AddChild(_joinViewController, forceReadableName: false, InternalMode.Disabled);
			}
			_joinViewController.Show();
		}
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

	private void OnModButtonClicked()
	{
		if (_isInputEnabled)
		{
			_isInputEnabled = true;
			if (ModUiPrefab.IsValid() || !_modViewController.IsValid())
			{
				_modViewController = ModUiPrefab.Instantiate<ModUIViewController>(PackedScene.GenEditState.Disabled);
				RootLayer.AddChild(_modViewController, forceReadableName: false, InternalMode.Disabled);
			}
			_modViewController.Show();
		}
	}

	private void OnCreditsButtonClicked()
	{
		if (_isInputEnabled)
		{
			_isInputEnabled = true;
			if (CreditsUiPrefab.IsValid() && !_creditsViewController.IsValid())
			{
				_creditsViewController = CreditsUiPrefab.Instantiate<CreditsUIViewController>(PackedScene.GenEditState.Disabled);
				RootLayer.AddChild(_creditsViewController, forceReadableName: false, InternalMode.Disabled);
			}
			_creditsViewController.Show();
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

	private void OnWishlistButtonClicked()
	{
		if (Steam.OpenSteamWishlistOverlay(4244510u))
		{
			Analytics.Track("OpenSteamWishlistOverlay");
		}
	}

	private void OnFeedbackButtonClicked()
	{
		OS.ShellOpen("https://forms.gle/KjqDJ7zGeMVt1BYM7");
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

	private void OnCopyAnalyticsIdButtonClicked()
	{
		string id = Analytics.UserId;
		if (id.IsNullOrEmpty())
		{
			return;
		}
		try
		{
			DisplayServer.ClipboardSet(id);
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
	}

	public void HostSession(NetworkBackendType backendType)
	{
		string roomCode = NetworkHelper.GetRoomCode();
		HostSession(backendType, roomCode, GeneralSettings.GetLobbyVisibility());
	}

	public void HostSession(NetworkBackendType backendType, string roomCode, NetworkLobbyVisibility visibility)
	{
		Network.EnableOfflineMode(isOffline: false);
		Network.EnableNetworkBackend(backendType);
		SceneLoadSettings sceneSettings = new SceneLoadSettings
		{
			ShowLoadingScreen = true,
			AutoHideLoadingScreen = false
		};
		SceneManager.Instance.LoadScene("res://scenes/game.tscn", sceneSettings, delegate
		{
			LoadingScreenManager.Instance.SetLoadingScreenText(Localization.HostGameText, animated: true);
			NetworkLobbyCreateParams createParams = new NetworkLobbyCreateParams
			{
				RoomCode = roomCode,
				Visibility = visibility,
				CrossplayPlatform = Network.GetCrossplayPlatform()
			};
			Analytics.Track("LobbyCreated", new AnalyticsLobbyCreated((int)backendType));
			Log.Always($"Creating lobby with backend: {backendType}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\ui\\main_menu\\MainMenuUIViewController.cs", 567);
			SettingsManager.Current.General.ApplyEosForceRelay();
			Network.LobbyManager.CreateLobby(createParams);
		});
	}

	public void JoinSession(string roomCode)
	{
		Network.EnableOfflineMode(isOffline: false);
		SceneLoadSettings sceneSettings = new SceneLoadSettings
		{
			ShowLoadingScreen = true,
			AutoHideLoadingScreen = false
		};
		SceneManager.Instance.LoadScene("res://scenes/game.tscn", sceneSettings, delegate
		{
			LoadingScreenManager.Instance.SetLoadingScreenText(Localization.JoinGameText, animated: true);
			SettingsManager.Current.General.ApplyEosForceRelay();
#if !IOS && !DISABLE_STEAMWORKS
			SteamNetworkLobbyInterface.SearchLobby(roomCode, 1, delegate(bool success, SteamNetworkLobby steamLobby)
			{
				if (success && steamLobby != null && string.IsNullOrEmpty(steamLobby.EosLobbyId))
				{
					JoinSteamLobby(steamLobby);
				}
				else
				{
					JoinEosLobbyViaRoomCode(roomCode);
				}
			});
#else
			JoinEosLobbyViaRoomCode(roomCode);
#endif
		});
	}

#if !IOS && !DISABLE_STEAMWORKS
	private static void JoinSteamLobby(SteamNetworkLobby steamLobby)
	{
		Network.EnableNetworkBackend(NetworkBackendType.Native);
		Network.LobbyManager.JoinLobby(steamLobby);
	}
#endif

	private static void JoinEosLobbyViaRoomCode(string roomCode)
	{
		Network.EnableNetworkBackend(NetworkBackendType.Eos);
		Network.LobbyManager.JoinLobby(roomCode);
	}

	private void UpdateNatLabel()
	{
		if (_hasNatType || _isCheckingNatType || !EosManager.IsInitialized)
		{
			return;
		}
		_isCheckingNatType = true;
		Network.ConnectionManager?.UpdateNatType(delegate(NetworkNatType natType)
		{
			_isCheckingNatType = false;
			if (natType != NetworkNatType.Unknown)
			{
				_hasNatType = true;
				if (natType != NetworkNatType.NotSupported && NatLabel.IsValid())
				{
					NatLabelHelper.Show(NatLabel, natType);
				}
			}
		});
	}
}
