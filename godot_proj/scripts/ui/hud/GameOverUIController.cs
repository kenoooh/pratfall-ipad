#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
public partial class GameOverUIController : UIViewControllerBase, ILifecycleHandler
{
	public static GameOverUIController Instance;

	public static string GifExportPath;

	[Export(PropertyHint.None, "")]
	public Button RestartButton;

	[Export(PropertyHint.None, "")]
	public Button QuickRestartButton;

	[Export(PropertyHint.None, "")]
	public Button GifExportButton;

	[Export(PropertyHint.None, "")]
	public Button ReviveAndContinueButton;

	[Export(PropertyHint.None, "")]
	public PlayerJourneyGraph JourneyGraph;

	[Export(PropertyHint.None, "")]
	public AchievementSummaryUIController AchievementSummaryUIController;

	[Export(PropertyHint.None, "")]
	public Control HeadlineLost;

	[Export(PropertyHint.None, "")]
	public Control HeadlineWon;

	[Export(PropertyHint.None, "")]
	public TextureRect CoinTexture;

	[Export(PropertyHint.None, "")]
	public Texture2D CoinTextureLost;

	[Export(PropertyHint.None, "")]
	public Texture2D CoinTextureWon;

	[Export(PropertyHint.None, "")]
	public Label DepthLabelBig;

	[Export(PropertyHint.None, "")]
	public Label DepthLabelSmall;

	[Export(PropertyHint.None, "")]
	public Color ColorLost;

	[Export(PropertyHint.None, "")]
	public Color ColorWon;

	[Export(PropertyHint.None, "")]
	public Color ColorNormal;

	[Export(PropertyHint.None, "")]
	public Control ConfettiOverlay;

	[Export(PropertyHint.None, "")]
	public Control[] ChallengeModeControls;

	[Export(PropertyHint.None, "")]
	public Label WeeklyRankLabel;

	[Export(PropertyHint.None, "")]
	public Label WeeklyBestTimeLabel;

	[Export(PropertyHint.None, "")]
	public Label ModeLabel;

	[Export(PropertyHint.None, "")]
	public Label AchievementsTextLabel;

	[ExportGroup("Stats", "")]
	[Export(PropertyHint.None, "")]
	public Label StatsLabelTime;

	[Export(PropertyHint.None, "")]
	public StatsConfig StatsTime;

	[Export(PropertyHint.None, "")]
	public Label StatsLabelDeaths;

	[Export(PropertyHint.None, "")]
	public StatsConfig StatsDeaths;

	[Export(PropertyHint.None, "")]
	public Label StatsLabelPlayersCaught;

	[Export(PropertyHint.None, "")]
	public StatsConfig StatsPlayersCaught;

	[Export(PropertyHint.None, "")]
	public Label StatsLabelPlayersDirectlyRevived;

	[Export(PropertyHint.None, "")]
	public StatsConfig StatsPlayersDirectlyRevived;

	[Export(PropertyHint.None, "")]
	public Label StatsLabelTotalDamage;

	[Export(PropertyHint.None, "")]
	public StatsConfig StatsTotalDamage;

	[Export(PropertyHint.None, "")]
	public Label StatsLabelHealed;

	[Export(PropertyHint.None, "")]
	public StatsConfig StatsHealed;

	[Export(PropertyHint.None, "")]
	public Label StatsLabelPackagesOpened;

	[Export(PropertyHint.None, "")]
	public StatsConfig StatsPackagesOpened;

	[ExportGroup("Gold", "")]
	[Export(PropertyHint.None, "")]
	public Label GoldCollectedLabel;

	[Export(PropertyHint.None, "")]
	public Label GoldBonusLabel;

	[Export(PropertyHint.None, "")]
	public Label GoldTreasureLabel;

	[Export(PropertyHint.None, "")]
	public Label GoldPercentageLabel;

	[Export(PropertyHint.None, "")]
	public Label GoldPercentageDescriptionLabel;

	[Export(PropertyHint.None, "")]
	public Control GoldPercentageControl;

	[Export(PropertyHint.None, "")]
	public Label TotalGoldLabel;

	[Export(PropertyHint.None, "")]
	public Texture2D PuppyModeIcon;

	[Export(PropertyHint.None, "")]
	public Texture2D PeacefulModeIcon;

	[Export(PropertyHint.None, "")]
	public TextureRect PenaltyModeIcon;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer GoldCountAudioPlayer;

	private static readonly StringName FontColorStringName = new StringName("font_color");

	public void OnStart()
	{
		SpeedrunManager instance = SpeedrunManager.Instance;
		instance.OnBeforeSubmitScore = (Action)Delegate.Combine(instance.OnBeforeSubmitScore, new Action(OnBeforeSubmitScore));
		SpeedrunManager instance2 = SpeedrunManager.Instance;
		instance2.OnSubmittedScore = (Action<bool, SpeedrunLeaderboardUpdate>)Delegate.Combine(instance2.OnSubmittedScore, new Action<bool, SpeedrunLeaderboardUpdate>(OnSubmittedScore));
	}

	public void OnDestroy()
	{
		SpeedrunManager instance = SpeedrunManager.Instance;
		instance.OnBeforeSubmitScore = (Action)Delegate.Remove(instance.OnBeforeSubmitScore, new Action(OnBeforeSubmitScore));
		SpeedrunManager instance2 = SpeedrunManager.Instance;
		instance2.OnSubmittedScore = (Action<bool, SpeedrunLeaderboardUpdate>)Delegate.Remove(instance2.OnSubmittedScore, new Action<bool, SpeedrunLeaderboardUpdate>(OnSubmittedScore));
	}

	public void OnReady()
	{
		PlayerJourneyGraph journeyGraph = JourneyGraph;
		journeyGraph.OnDepthChanged = (Action<float>)Delegate.Combine(journeyGraph.OnDepthChanged, (Action<float>)delegate(float depth)
		{
			int value = Helper.ConvertMetersToFeet(depth);
			if (SettingsManager.Current.General.UseMetricUnits)
			{
				DepthLabelBig.Text = $"{(int)depth}m";
				DepthLabelSmall.Text = $"{value}ft";
			}
			else
			{
				DepthLabelBig.Text = $"{value}ft";
				DepthLabelSmall.Text = $"{(int)depth}m";
			}
		});
		if (!Game.Platform.IsSupportingDirectFileAccess())
		{
			GifExportButton.Visible = false;
		}
		ReviveAndContinueButton.Visible = false;
	}

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 116)
		{
			Hide();
		}
	}

	public void Show(bool success)
	{
		if (!IsVisible())
		{
			GameModeManager.Instance.OnGameModeEnd(success);
			SpeedrunManager instance = SpeedrunManager.Instance;
			instance.OnLastRunTimeChanged = (Action<ulong>)Delegate.Combine(instance.OnLastRunTimeChanged, new Action<ulong>(OnLastRunTimeChanged));
			MusicManager.Instance.FadeToMusic(MusicType.EndScreen);
			HeadlineLost.Visible = !success;
			HeadlineWon.Visible = success;
			ConfettiOverlay.Visible = success;
			CoinTexture.Texture = (success ? CoinTextureWon : CoinTextureLost);
			DepthLabelBig.AddThemeColorOverride(FontColorStringName, success ? ColorWon : ColorLost);
			if (PauseMenuUIViewController.Instance.IsValid() && PauseMenuUIViewController.Instance.IsVisible())
			{
				PauseMenuUIViewController.Instance.Hide();
			}
			if (Player.LocalPlayer.IsValid())
			{
				Analytics.Track("GameOver:Depth", new AnalyticsDepthData((int)Player.LocalPlayer.DepthScoreComponent.MaxDepth, PlayerManager.Instance.GetAllPlayer().Count, GameController.Instance.SessionId_Gameplay, GameController.Instance.SessionId_Run, GameModeManager.Instance.GetCurrentModeIndex()));
				if (PlayerManager.Instance.IsValid() && GameController.Instance.IsValid() && GameModeManager.Instance.IsValid())
				{
					Analytics.Track("RunFinish", new AnalyticsRunFinish(PlayerManager.Instance.GetAllPlayer().Count, GameController.Instance.SessionId_Gameplay, GameController.Instance.SessionId_Run, GameModeManager.Instance.GetCurrentModeIndex(), GetRunDuration()));
				}
			}
			int modCount = ModManager.EnabledModCount;
			Analytics.Track("GameOver:PlayerNum", new AnalyticsPlayerNumData(PlayerManager.Instance.GetAllPlayer().Count, GameController.Instance.SessionId_Gameplay, GameController.Instance.SessionId_Run, modCount));
			NetworkComponent networkComponent = LevelManager.Instance.NetworkComponent;
			networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
			InputManager.Instance.RequestShowCursor(this);
			RestartButton.Disabled = !LevelManager.Instance.NetworkComponent.HasAuthority();
			ReviveAndContinueButton.Disabled = !LevelManager.Instance.NetworkComponent.HasAuthority();
			DepthLabelBig.Text = "0";
			DepthLabelSmall.Text = "0";
			WaitFrameJob.Create(delegate
			{
				if (this.IsValid())
				{
					JourneyGraph.Load();
				}
			}, 1uL);
			AchievementSummaryUIController.UpdateUI();
			foreach (Player item in PlayerManager.Instance.GetAllPlayer())
			{
				item.NetworkVoicePlayerComponent.Spatial3DEnabled = false;
			}
			GameModeBaseConfig currentMode = GameModeManager.Instance.GetCurrentMode();
			bool isSpeedrun = currentMode.IsValid() && currentMode.ModeType == GameModeType.Speedrun;
			Control[] challengeModeControls = ChallengeModeControls;
			for (int num = 0; num < challengeModeControls.Length; num++)
			{
				challengeModeControls[num].Visible = isSpeedrun;
			}
			if (currentMode.IsValid())
			{
				if (currentMode.ModeType == GameModeType.Default)
				{
					ModeLabel.Text = Localization.ModeNameStandardText;
				}
				if (currentMode.ModeType == GameModeType.Speedrun)
				{
					ModeLabel.Text = Localization.ModeNameChallengeText;
				}
				if (currentMode.ModeType == GameModeType.Custom)
				{
					ModeLabel.Text = Localization.GameModeCustom;
				}
				if (currentMode.ModeType == GameModeType.Progression)
				{
					DifficultyMode difficulty = CustomGameManager.Instance.DifficultyModes[(int)CustomGameManager.GetGameSettings(CustomGameSettings.SelectedDifficulty, DifficultyLevel.Normal)];
					ModeLabel.Text = difficulty.Name.GetLocalizedValue();
				}
			}
			else
			{
				ModeLabel.Text = Localization.ModeNameStandardText;
			}
			LoadStats(success);
			if (!isSpeedrun)
			{
				WeeklyRankLabel.Text = "-";
				WeeklyBestTimeLabel.Text = "-";
			}
			GameModeBaseConfig gamemode = GameModeManager.Instance.GetCurrentMode();
			if (gamemode.IsValid())
			{
				QuickRestartButton.Visible = gamemode.ModeType == GameModeType.Speedrun;
				QuickRestartButton.Disabled = !LevelManager.Instance.NetworkComponent.HasAuthority();
				if (SystemArguments.HasFlag("--QuickRestart"))
				{
					QuickRestartButton.Visible = true;
				}
			}
			else
			{
				QuickRestartButton.Visible = false;
			}
			HandleGoldAnimation(success);
		}
		base.Show();
	}

	private void OnSubmittedScore(bool success, SpeedrunLeaderboardUpdate data)
	{
		if (success)
		{
			WeeklyRankLabel.Text = data.NewGlobalRank.ToString();
			WeeklyBestTimeLabel.Text = SpeedrunUIController.FormatHhMmSsFff((ulong)data.Score);
			WeeklyBestTimeLabel.AddThemeColorOverride(FontColorStringName, (StatsLabelTime.Text == WeeklyBestTimeLabel.Text) ? ColorWon : ColorNormal);
		}
	}

	private void OnBeforeSubmitScore()
	{
		WeeklyRankLabel.Text = "-";
		WeeklyBestTimeLabel.Text = "-";
	}

	private void OnLastRunTimeChanged(ulong obj)
	{
		if (this.IsValid())
		{
			UpdateStatsTime();
		}
	}

	public override void Hide()
	{
		if (PauseMenuUIViewController.Instance.IsValid() && PauseMenuUIViewController.Instance.IsVisible())
		{
			PauseMenuUIViewController.Instance.Hide();
		}
		if (DialogUIViewController.Instance.IsValid() && DialogUIViewController.Instance.IsVisible())
		{
			DialogUIViewController.Instance.Hide();
		}
		if (IsVisible())
		{
			SpeedrunManager instance = SpeedrunManager.Instance;
			instance.OnLastRunTimeChanged = (Action<ulong>)Delegate.Remove(instance.OnLastRunTimeChanged, new Action<ulong>(OnLastRunTimeChanged));
			NetworkComponent networkComponent = LevelManager.Instance.NetworkComponent;
			networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
			InputManager.Instance.ReleaseShowCursor(this);
			foreach (Player item in PlayerManager.Instance.GetAllPlayer())
			{
				item.NetworkVoicePlayerComponent.Spatial3DEnabled = true;
				item.NetworkVoicePlayerComponent.SetAudioPosition(Vector3.Zero, local: true, Basis.Identity);
			}
		}
		base.Hide();
	}

	private void OnRestartButtonClicked()
	{
		if (!LevelManager.Instance.IsValid() || !LevelManager.Instance.NetworkComponent.HasAuthority())
		{
			return;
		}
		Hide();
		CloseUIForOtherPlayers();
		GameEventBus.Instance.SendEvent(GameplayTags.Game_Restart, new GameEvent<bool>(value: false));
		Network.EventManager.SendEvent(117, new NetworkEventBool(value: false), NetworkMessageSendOption.Reliable, "Constants.EventIdGameRestart");
		LoadingScreenManager.Instance.ShowLoadingScreen(animated: true, delegate
		{
			if (LevelManager.Instance.IsValid())
			{
				LevelManager.Instance.RequestLevelLoad(0);
			}
		});
	}

	private void OnQuickRestartButtonClicked()
	{
		Hide();
		CloseUIForOtherPlayers();
		GameController.Instance.QuickRestart();
	}

	private void OnReviveAndContinueButtonClicked()
	{
		if (LevelManager.Instance.IsValid() && LevelManager.Instance.NetworkComponent.HasAuthority())
		{
			Hide();
			CloseUIForOtherPlayers();
			RevivePlayers();
			WorldEntity.Instance.GameOverOnAllPlayersDeadComponent.Reset();
		}
	}

	private void OnBackToMainMenuButtonClicked()
	{
		DialogHelper.ShowBackToMainMenuDialog();
	}

	private void RevivePlayers(bool atStart = false)
	{
		foreach (Player player in PlayerManager.Instance.GetAllPlayer())
		{
			int fullHealth = player.HitPointsComponent.MaxHitPoints;
			player.PlayerReviveComponent.RequestRevive(atStart ? Vector3.Zero : player.GlobalPosition, fullHealth, freeze: false);
		}
	}

	private void CloseUIForOtherPlayers()
	{
		LevelManager.Instance.NetworkComponent.SendEvent(116, default(NetworkEvent), NetworkMessageSendOption.Reliable, "Constants.EventIdCloseGameOverUI");
	}

	private void ShowJourneyAgain()
	{
		JourneyGraph.Load();
	}

	private void SaveGif()
	{
		if (!GameOverGifCaptureUIController.Instance.IsValid())
		{
			return;
		}
		GameOverGifCaptureUIController.Instance.Capture(delegate(string path)
		{
			if (!string.IsNullOrEmpty(path))
			{
				GifExportPath = path;
			}
		});
	}

	private float GetRunDuration()
	{
		if (!Player.LocalPlayer.IsValid() || !Player.LocalPlayer.StatsRuntimeComponent.IsValid() || !StatsTime.IsValid())
		{
			return -1f;
		}
		StatsRuntimeBehavior timeStatsBehavior = Player.LocalPlayer.StatsRuntimeComponent.GetStatsRuntimeBehavior(StatsTime);
		if (timeStatsBehavior != null)
		{
			timeStatsBehavior.GetProgress(out var progress, out var _);
			return progress;
		}
		return -1f;
	}

	private void UpdateStatsTime()
	{
		try
		{
			if (!Player.LocalPlayer.IsValid() || !Player.LocalPlayer.StatsRuntimeComponent.IsValid() || !StatsTime.IsValid() || !GameModeManager.Instance.IsValid() || !SpeedrunManager.Instance.IsValid())
			{
				return;
			}
			StatsRuntimeBehavior timeStatsBehavior = Player.LocalPlayer.StatsRuntimeComponent.GetStatsRuntimeBehavior(StatsTime);
			if (timeStatsBehavior.IsValid())
			{
				timeStatsBehavior.GetProgress(out var progress, out var _);
				ulong time = (ulong)(progress * 1000f);
				GameModeBaseConfig currentMode = GameModeManager.Instance.GetCurrentMode();
				if (currentMode.IsValid() && currentMode.ModeType == GameModeType.Speedrun)
				{
					time = SpeedrunManager.Instance.LastRunTime;
				}
				StatsLabelTime.Text = SpeedrunUIController.FormatHhMmSsFff(time);
			}
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
	}

	private void LoadStats(bool success)
	{
		if (Player.LocalPlayer.IsValid())
		{
			GameModeBaseConfig currentMode = GameModeManager.Instance.GetCurrentMode();
			if (currentMode.IsValid() && currentMode.ModeType == GameModeType.Speedrun)
			{
				StatsLabelTime.AddThemeColorOverride(FontColorStringName, success ? ColorNormal : ColorLost);
			}
			else
			{
				StatsLabelTime.AddThemeColorOverride(FontColorStringName, ColorNormal);
			}
			UpdateStatsTime();
			LoadStatsWithLabel(StatsLabelDeaths, StatsDeaths);
			LoadStatsWithLabel(StatsLabelPlayersCaught, StatsPlayersCaught);
			LoadStatsWithLabel(StatsLabelPlayersDirectlyRevived, StatsPlayersDirectlyRevived);
			LoadStatsWithLabel(StatsLabelTotalDamage, StatsTotalDamage);
			LoadStatsWithLabel(StatsLabelHealed, StatsHealed);
			LoadStatsWithLabel(StatsLabelPackagesOpened, StatsPackagesOpened);
		}
	}

	private void LoadStatsWithLabel(Label label, StatsConfig statsConfig)
	{
		StatsRuntimeBehavior val = Player.LocalPlayer.StatsRuntimeComponent.GetStatsRuntimeBehavior(statsConfig);
		if (val != null)
		{
			val.GetProgress(out var progress, out var _);
			label.Text = ((int)progress).ToString();
		}
	}

	private int GetTreasureInInventories()
	{
		if (!PlayerManager.Instance.IsValid())
		{
			return 0;
		}
		int total = 0;
		foreach (Player player in PlayerManager.Instance.GetAllPlayer())
		{
			if (player.IsValid() && player.InventoryComponent.IsValid())
			{
				InventoryComponent inventory = player.InventoryComponent;
				for (int i = 0; i < inventory.SlotCount; i++)
				{
					IEntity interactable = inventory.GetInteractable(i) as IEntity;
					if (interactable.IsEntityValid() && interactable.TreasureComponent.IsValid())
					{
						total += interactable.TreasureComponent.GoldValue;
					}
				}
			}
			if (player.IsValid() && player.PlayerCrownComponent.IsValid() && player.PlayerCrownComponent.HasCrown)
			{
				total += GoldManager.Instance.CrownBonusGold;
			}
		}
		return total;
	}

	private void HandleGoldAnimation(bool success)
	{
		int goldCollected = 0;
		int goldBonus = 0;
		int goldTreasure = 0;
		int goldPercentage = 100;
		LocalizedString goldPercentageString = null;
		if (GoldManager.Instance.IsValid())
		{
			goldCollected = GoldManager.Instance.CurrentGoldCoins;
			GameModeBaseConfig gamemode = GameModeManager.Instance.GetCurrentMode();
			if (gamemode.IsValid())
			{
				if ((gamemode.ModeType == GameModeType.Default) & success)
				{
					goldBonus += GoldManager.Instance.FinishRunBonusGold;
				}
				if (gamemode.ModeType == GameModeType.Progression)
				{
					DifficultyLevel difficultyLevel = CustomGameManager.GetGameSettings(CustomGameSettings.SelectedDifficulty, DifficultyLevel.Normal);
					DifficultyMode difficulty = CustomGameManager.Instance.DifficultyModes[(int)difficultyLevel];
					goldPercentage = difficulty.GoldPercentage;
					if (success)
					{
						goldBonus += difficulty.GoldBonus;
					}
					goldPercentageString = difficulty.GoldPercentageDescription;
					PenaltyModeIcon.Texture = ((difficultyLevel == DifficultyLevel.Easy) ? PuppyModeIcon : PeacefulModeIcon);
				}
			}
		}
		if (success)
		{
			goldTreasure = GetTreasureInInventories();
			if (goldTreasure > 0)
			{
				GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Win_Treasure, new GameEvent());
			}
		}
		int totalGold = goldCollected + goldBonus + goldTreasure;
		float percentage = (float)goldPercentage / 100f;
		totalGold = Mathf.RoundToInt(percentage * (float)totalGold);
		if (totalGold > 0 && LevelManager.Instance.IsValid() && LevelManager.Instance.NetworkComponent.HasAuthority())
		{
			GoldManager.Instance.SaveGoldValue(totalGold);
		}
		if (Player.LocalPlayer.IsValid() && PlayerManager.Instance.IsValid() && GameController.Instance.IsValid() && GameModeManager.Instance.IsValid())
		{
			Analytics.Track("GoldEarned", new AnalyticsGoldEarned
			{
				PlayerNum = PlayerManager.Instance.GetAllPlayer().Count,
				GameplayId = GameController.Instance.SessionId_Gameplay,
				RunId = GameController.Instance.SessionId_Run,
				GameMode = GameModeManager.Instance.GetCurrentModeIndex(),
				MaxDepth = (int)Player.LocalPlayer.DepthScoreComponent.MaxDepth,
				Duration = GetRunDuration(),
				Difficulty = CustomGameManager.GetGameSettings(CustomGameSettings.SelectedDifficulty, 2),
				GoldCollected = goldCollected,
				GoldTreasure = goldTreasure,
				TotalGold = totalGold
			});
		}
		GoldCollectedLabel.Text = "0";
		GoldBonusLabel.Text = "0";
		GoldTreasureLabel.Text = "0";
		TotalGoldLabel.Text = "0";
		if (goldPercentageString.IsValid())
		{
			GoldPercentageControl.Visible = true;
			GoldPercentageDescriptionLabel.Text = goldPercentageString.GetLocalizedValue();
			GoldPercentageLabel.Text = $"{goldPercentage}%";
		}
		else
		{
			GoldPercentageControl.Visible = false;
		}
		float duration = 3f;
		if (totalGold > 0 && GoldCountAudioPlayer.IsValid())
		{
			GoldCountAudioPlayer.Play();
		}
		AnimateGold(GoldCollectedLabel, 0, goldCollected, percentage, duration, delegate
		{
			AnimateGold(GoldTreasureLabel, goldCollected, goldTreasure, percentage, duration, delegate
			{
				AnimateGold(GoldBonusLabel, goldCollected + goldTreasure, goldBonus, percentage, duration, delegate
				{
					if (GoldCountAudioPlayer.IsValid())
					{
						GoldCountAudioPlayer.Stop();
					}
				});
			});
		});
	}

	private void AnimateGold(Label label, int fromGold, int gold, float percentage, float duration, Action onDone)
	{
		LerpJob.Create(delegate(LerpJob j, float d)
		{
			if (this.IsValid())
			{
				int num = (int)Mathf.Lerp(0f, gold, d);
				label.Text = $"{num}";
				TotalGoldLabel.Text = $"{Mathf.RoundToInt((float)(fromGold + num) * percentage)}";
			}
		}, delegate
		{
			if (this.IsValid())
			{
				label.Text = $"{Mathf.RoundToInt(gold)}";
				TotalGoldLabel.Text = $"{Mathf.RoundToInt((float)(fromGold + gold) * percentage)}";
				onDone?.Invoke();
			}
		}, (gold > 0) ? duration : 0.1f);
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
