#define INCLUDE_LOGGING
using System;
using System.Collections.Generic;
using Godot;

public partial class GameController : Node
{
	public static GameController Instance;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public PlayerColorsConfig PlayerColorsConfig;

	[Export(PropertyHint.None, "")]
	public PlayerColorsConfig NoseColorsConfig;

	[Export(PropertyHint.None, "")]
	public PlayerColorsConfig ShirtColorsConfig;

	[Export(PropertyHint.None, "")]
	public PlayerColorsConfig PantsColorsConfig;

	[Export(PropertyHint.None, "")]
	public PlayerColorsConfig ShoeColorsConfig;

	[Export(PropertyHint.None, "")]
	public StandardMaterial3D[] CompatibilityMaterialsWithAlphaHash;

	[Export(PropertyHint.FilePath, "")]
	public string DemoUIControllerPath;

	private JobHandle _joinLobbyJob;

	private bool _isJoiningLobbyInvite;

	private const bool ShowSessionEndedDialogs = true;

	public bool CanAcceptNetworkInvites { get; set; }

	public Guid SessionId_Game { get; private set; }

	public Guid SessionId_Gameplay { get; private set; }

	public Guid SessionId_Run { get; private set; }

	public override void _EnterTree()
	{
		base._EnterTree();
		FixMaterialsForCompatibility();
		SetGameSessionId(Guid.NewGuid());
	}

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
		Log.Always($"Loading game controller: {BuildHelper.IsValid()}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\game\\GameController.cs", 46);
		bool isBenchmark = (ProcgenProfiler.Enabled = BenchmarkMode.IsRequested());
		if (FrameHitchLogger.IsEnabled() | isBenchmark)
		{
			FrameHitchLogger hitchLogger = new FrameHitchLogger();
			hitchLogger.Name = new StringName("FrameHitchLogger");
			AddChild(hitchLogger, forceReadableName: false, InternalMode.Disabled);
		}
		SetupNetworkBackend();
		UnlockAchievementsFromSavegame();
		UnlockSavegameFromAchievements();
		try
		{
			Analytics.Track("HardwareSpecs", new AnalyticsHardwareSpecs(OS.GetProcessorName(), RenderingServer.GetVideoAdapterName(), RenderingServer.GetVideoAdapterType().ToString(), RenderingServer.GetCurrentRenderingMethod(), RenderingServer.GetCurrentRenderingDriverName()));
		}
		catch
		{
		}
		Network.SignalBus.Subscribe<NetworkSignal>(HandleNetworkSignal);
		Network.EventManager.OnNetworkEventReceived += OnNetworkEventReceived;
		if (!isBenchmark && TestRunner.Instance.IsValid() && TestRunner.Instance.HasTest())
		{
			TestRunner.Instance.StartTest();
		}
		else if ((Game.IsRunningInEditor | isBenchmark) || SystemArguments.HasFlag("--skip-intro"))
		{
			Job.Create(delegate(JobHandle job, double _)
			{
				Job.Complete(ref job);
				SceneManager.Instance.LoadScene("res://scenes/main_menu.tscn", SceneLoadSettings.Instant);
			});
		}
		else
		{
			SceneManager.Instance.LoadScene("res://scenes/intro.tscn", SceneLoadSettings.Instant);
		}
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 147)
		{
			GameModeManager.Instance.OnGameModeEnd(success: false);
			LoadGameplayLevel(clearInventory: true);
		}
		if (eventId == 157)
		{
			LoadGameplayLevel(eventData.GetEvent<NetworkEventBool>().Value);
		}
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		Job.Cancel(ref _joinLobbyJob);
	}

	private static void SetupNetworkBackend()
	{
#if !IOS && !DISABLE_STEAMWORKS
		Network.SetupNativePlatform(new SteamNetworkConnectionManager(), new SteamNetworkLobbyManager());
#else
		Network.SetupEosAsNativePlatform();
#endif
	}

	private void HandleNetworkSignal(NetworkSignal signal)
	{
		Log.Always($"Received network signal: {signal.Type}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\game\\GameController.cs", 183);
		switch (signal.Type)
		{
		case NetworkSignalType.Ready:
			SceneManager.Instance.ActivateLoadedScene();
			CrashReporter.UpdateContext();
			break;
		case NetworkSignalType.ShutdownComplete:
		{
			NetworkShutdownReason reason = (NetworkShutdownReason)signal.Payload;
			Log.Always($"Network shutdown complete: {reason}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\game\\GameController.cs", 194);
			if (reason == NetworkShutdownReason.JoiningOtherLobby)
			{
				LoadEmptyScene();
			}
			else if (reason == NetworkShutdownReason.LocalUserLeftLobby)
			{
				LoadMainMenuScene(delegate
				{
					ShowNetworkErrorDialog(Localization.LocalUserLeftLobbyErrorMessageText);
				});
			}
			else if (GetSessionEndedMessage(reason) != null && SceneManager.Instance.IsSceneLoaded("res://scenes/game.tscn"))
			{
				string sessionEndedMessage = GetSessionEndedMessage(reason);
				LoadMainMenuScene(delegate
				{
					Log.Always($"Session ended dialog: {reason}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\game\\GameController.cs", 215);
					ShowNetworkErrorDialog(sessionEndedMessage);
				});
			}
			else if (reason == NetworkShutdownReason.MultiplayerNotAllowed)
			{
				LoadMainMenuScene(delegate
				{
					ShowMultiplayerNotAllowedDialog();
				});
			}
			else if (reason == NetworkShutdownReason.CrossplayNotAllowed)
			{
				LoadMainMenuScene(delegate
				{
					ShowCrossplayNotAllowedDialog();
				});
			}
			else
			{
				LoadMainMenuScene();
			}
			break;
		}
		case NetworkSignalType.LobbyJoinRequested:
			if (CanAcceptNetworkInvites && Network.Invites.Count > 0)
			{
				JoinLobby(Network.Invites.Dequeue());
			}
			break;
		case NetworkSignalType.LobbyCreateFailed:
			ShowNetworkErrorDialog(Localization.NetworkLobbyCreateFailedText);
			LoadMainMenuScene();
			break;
		case NetworkSignalType.ConnectionFailed:
			ShowNetworkErrorDialog(Localization.NetworkConnectionFailed);
			LoadMainMenuScene();
			break;
		case NetworkSignalType.ConnectionRejectedInvalidVersion:
			ShowNetworkErrorDialog(Localization.NetworkConnectionFailedInvalidVersionSteam);
			LoadMainMenuScene();
			break;
		case NetworkSignalType.ConnectionRejectedJoinNotAllowed:
			ShowNetworkErrorDialog(Localization.NetworkConnectionFailedJoinNotAllowed);
			LoadMainMenuScene();
			break;
		case NetworkSignalType.LobbyNotFound:
			ShowNetworkErrorDialog(Localization.NetworkLobbyNotFound);
			LoadMainMenuScene();
			break;
		case NetworkSignalType.LobbyJoinFailed:
			ShowNetworkErrorDialog(Localization.NetworkLobbyJoinFailedText);
			LoadMainMenuScene();
			break;
		case NetworkSignalType.ConnectionIssueDetected:
			if (PlayerHudController.Instance.IsValid())
			{
				PlayerHudController.Instance.SetNetworkConnectionProblemIndicatorVisible(visible: true);
			}
			break;
		case NetworkSignalType.ConnectionIssueResolved:
			if (PlayerHudController.Instance.IsValid())
			{
				PlayerHudController.Instance.SetNetworkConnectionProblemIndicatorVisible(visible: false);
			}
			break;
		case NetworkSignalType.CommunicationBlocked:
			ShowNetworkErrorDialog(Localization.NetworkCommunicationBlocked);
			break;
		case NetworkSignalType.Connected:
		case NetworkSignalType.Disconnected:
		case NetworkSignalType.HostLeft:
		case NetworkSignalType.LobbyCreated:
		case NetworkSignalType.LobbyJoined:
		case NetworkSignalType.LobbyLeft:
			break;
		}
	}

	public void CheckInvites()
	{
		if (Network.Invites.Count != 0)
		{
			INetworkLobby invite = Network.Invites.Dequeue();
			JoinLobby(invite);
		}
	}

	private void JoinLobby(INetworkLobby lobby)
	{
		if (_isJoiningLobbyInvite || !Network.LobbyManager.CanCreateOrJoinLobby())
		{
			return;
		}
		_isJoiningLobbyInvite = true;
		Network.Instance.Shutdown(NetworkShutdownReason.JoiningOtherLobby);
		_joinLobbyJob = WaitJob.Create(delegate
		{
			SceneLoadSettings settings = new SceneLoadSettings
			{
				ShowLoadingScreen = true,
				AutoHideLoadingScreen = false
			};
			SceneManager.Instance.LoadScene("res://scenes/game.tscn", settings, delegate
			{
				_isJoiningLobbyInvite = false;
				LoadingScreenManager.Instance.SetLoadingScreenText(Localization.JoinGameText, animated: true);
				SettingsManager.Current.General.ApplyEosForceRelay();
				Network.EnableNetworkBackend(lobby.BackendType);
				Network.LobbyManager.JoinLobby(lobby);
			});
		}, 1.0);
	}

	private void LoadMainMenuScene(Action onComplete = null)
	{
		SceneManager.Instance.CancelSceneLoad();
		if (SceneManager.Instance.IsSceneLoaded("res://scenes/main_menu.tscn"))
		{
			LoadingScreenManager.Instance.HideLoadingScreen(animated: true);
			onComplete?.Invoke();
			return;
		}
		SceneManager.Instance.LoadScene("res://scenes/main_menu.tscn", SceneLoadSettings.Default, null, delegate
		{
			onComplete?.Invoke();
		});
		LoadingScreenManager.Instance.SetLoadingScreenText(Localization.LoadMainMenuText);
	}

	private void LoadEmptyScene()
	{
		SceneManager.Instance.CancelSceneLoad();
		SceneManager.Instance.LoadScene("res://scenes/empty.tscn", SceneLoadSettings.Instant);
	}

	public void ShowAnalyticsDialog(Action<bool> onComplete = null)
	{
		DialogUIShowOptions options = new DialogUIShowOptions
		{
			Title = Localization.AnalyticsTitleText,
			Message = Localization.AnalyticsDialogText,
			OkButtonText = Localization.DialogAcceptText,
			CancelButtonText = Localization.DialogDeclineText
		};
		DialogUIViewController.Instance.Show(options, onComplete);
	}

	private static string GetSessionEndedMessage(NetworkShutdownReason reason)
	{
		return reason switch
		{
			NetworkShutdownReason.ServerLeft => Localization.SessionEndedHostLeftText, 
			NetworkShutdownReason.Kicked => Localization.SessionEndedKickedText, 
			NetworkShutdownReason.Error => Localization.LocalUserLeftLobbyErrorMessageText, 
			_ => null, 
		};
	}

	private void ShowNetworkErrorDialog(string message, Action<bool> onComplete = null)
	{
		DialogUIShowOptions options = new DialogUIShowOptions
		{
			Title = Localization.NetworkErrorTitleText,
			Message = message,
			OkButtonText = Localization.DialogOkText,
			HideCancelButton = true
		};
		DialogUIViewController.Instance.Show(options, onComplete);
	}

	private void ShowMultiplayerNotAllowedDialog(Action<bool> onComplete = null)
	{
		DialogUIShowOptions options = new DialogUIShowOptions
		{
			Title = "Multiplayer Not Allowed",
			Message = string.Empty,
			OkButtonText = Localization.DialogAcceptText,
			HideCancelButton = true
		};
		DialogUIViewController.Instance.Show(options, onComplete);
	}

	private void ShowCrossplayNotAllowedDialog(Action<bool> onComplete = null)
	{
		DialogUIShowOptions options = new DialogUIShowOptions
		{
			Title = "Crossplay Not Allowed",
			Message = string.Empty,
			OkButtonText = Localization.DialogAcceptText,
			HideCancelButton = true
		};
		DialogUIViewController.Instance.Show(options, onComplete);
	}

	private void SetGameSessionId(Guid id)
	{
		SessionId_Game = id;
		Analytics.SetSessionId(id);
	}

	public void SetGameplaySessionId(Guid id)
	{
		SessionId_Gameplay = id;
		if (id != Guid.Empty)
		{
			Game.Platform.SetRichPresence("steam_player_group", id.ToString());
		}
		else
		{
			Game.Platform.SetRichPresence("steam_player_group", null);
		}
	}

	public void SetRunSessionId(Guid id)
	{
		SessionId_Run = id;
	}

	public void LoadGameplayLevelInNetwork(bool clearInventory = false)
	{
		LoadGameplayLevel(clearInventory);
		Network.EventManager.SendEvent(157, new NetworkEventBool(clearInventory), NetworkMessageSendOption.Reliable, "Constants.EventIdLoadGameplayLevel");
	}

	public void LoadGameplayLevel(bool clearInventory = false)
	{
		if (Network.LobbyManager.LobbyMembers.Count != PlayerManager.Instance.GetAllPlayer().Count)
		{
			Log.Error("Cannot load gameplay level, waiting for a player to join", null, "C:\\Dev\\pratfall\\Project\\scripts\\game\\GameController.cs", 498);
			return;
		}
		LoadingScreenManager.Instance.ShowLoadingScreen(animated: true, delegate
		{
			if (LevelManager.Instance.IsValid() && LevelManager.Instance.NetworkComponent.IsValid() && LevelManager.Instance.NetworkComponent.HasAuthority())
			{
				LevelManager.Instance.RequestLevelLoad(1);
			}
		});
		GameModeBaseConfig gamemode = GameModeManager.Instance.GetCurrentMode();
		if (gamemode != null && gamemode.ModeType == GameModeType.Speedrun)
		{
			LoadingScreenManager.Instance.SetLoadingScreenText(Localization.LevelLoadingSpeedrunText);
		}
		else
		{
			LoadingScreenManager.Instance.SetLoadingScreenText(Localization.LevelLoadingText);
		}
		if (StoryPanelUIController.Instance.IsValid())
		{
			StoryPanelUIController.Instance.Hide();
		}
		if (CharacterEditorUIController.Instance.IsValid())
		{
			CharacterEditorUIController.Instance.Hide();
		}
		if (GameStartChallengeUIController.Instance.IsValid())
		{
			GameStartChallengeUIController.Instance.Hide();
		}
		if (GameStartProgressionUIController.Instance.IsValid())
		{
			GameStartProgressionUIController.Instance.Hide();
		}
		if (CustomGameModeUIController.Instance.IsValid())
		{
			CustomGameModeUIController.Instance.Hide();
		}
		if (RescueVictoryUIViewController.Instance.IsValid())
		{
			RescueVictoryUIViewController.Instance.Hide();
		}
		GameEventBus.Instance.SendEvent(GameplayTags.Game_Restart, new GameEvent<bool>(!clearInventory));
	}

	public void QuickRestart()
	{
		GameEventBus.Instance.SendEvent(GameplayTags.Game_Restart, new GameEvent<bool>(value: true));
		GameModeManager.Instance.OnGameModeEnd(success: false);
		Network.EventManager.SendEvent(147, default(NetworkEvent), NetworkMessageSendOption.Reliable, "Constants.EventIdQuickRestart");
		LoadGameplayLevel(clearInventory: true);
	}

	private void FixMaterialsForCompatibility()
	{
		if (GodotHelper.GetRenderer() != GodotRenderer.Compatibility)
		{
			return;
		}
		StandardMaterial3D[] compatibilityMaterialsWithAlphaHash = CompatibilityMaterialsWithAlphaHash;
		foreach (StandardMaterial3D material in compatibilityMaterialsWithAlphaHash)
		{
			if (material.IsValid())
			{
				material.Transparency = BaseMaterial3D.TransparencyEnum.AlphaScissor;
			}
		}
	}

	private void UnlockAchievementsFromSavegame()
	{
		if (SavegameManager.CurrentSavegame == null || BenchmarkMode.IsRequested())
		{
			return;
		}
		List<string> unlocks = SavegameManager.CurrentSavegame.UnlockedStatConfigs;
		if (unlocks.IsNullOrEmpty())
		{
			return;
		}
		foreach (string item in unlocks)
		{
			StatsConfig statsConfig = PersistentIds.GetPersistentId<StatsConfig>(item);
			if (statsConfig.IsValid() && statsConfig.Achievement.IsValid())
			{
				Game.Platform.UnlockAchievement(statsConfig.Achievement);
			}
		}
	}

	private void UnlockSavegameFromAchievements()
	{
		if (SavegameManager.CurrentSavegame == null || BenchmarkMode.IsRequested())
		{
			return;
		}
		Game.Platform.GetAchievements(delegate(IReadOnlyList<AchievementStatus> list)
		{
			if (list != null && list.Count != 0)
			{
				bool flag = false;
				foreach (AchievementStatus current in list)
				{
					if (current.IsUnlocked && current.Achievement.IsValid())
					{
						StatsConfig statsConfigForAchievementId = GetStatsConfigForAchievementId(current.Achievement.GetId());
						if (statsConfigForAchievementId.IsValid() && !SavegameManager.CurrentSavegame.UnlockedStatConfigs.Contains(statsConfigForAchievementId.PersistentId))
						{
							SavegameManager.CurrentSavegame.UnlockedStatConfigs.Add(statsConfigForAchievementId.PersistentId);
							flag = true;
						}
					}
				}
				if (flag)
				{
					SavegameManager.Save();
				}
			}
		});
	}

	private StatsConfig GetStatsConfigForAchievementId(string id)
	{
		IPersistentId[] allPersistendIds = PersistentIds.GetAllPersistendIds();
		for (int i = 0; i < allPersistendIds.Length; i++)
		{
			if (allPersistendIds[i] is StatsConfig cosmeticConfig && cosmeticConfig.IsValid() && cosmeticConfig.Achievement.IsValid() && cosmeticConfig.Achievement.GetId() == id)
			{
				return cosmeticConfig;
			}
		}
		return null;
	}
}
