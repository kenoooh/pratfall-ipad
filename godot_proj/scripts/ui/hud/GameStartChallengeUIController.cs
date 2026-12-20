#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Collections.Generic;
using Godot;

[GlobalClass]
public partial class GameStartChallengeUIController : UIViewControllerBase
{
	public static GameStartChallengeUIController Instance;

	[ExportGroup("Mode", "")]
	[Export(PropertyHint.None, "")]
	public Label SeedCountdownLabel;

	[ExportGroup("Leaderboard", "")]
	[Export(PropertyHint.None, "")]
	public PackedScene LeaderboardEntryPrefab;

	[Export(PropertyHint.None, "")]
	public ScrollContainer LeaderboardScrollContainer;

	[Export(PropertyHint.None, "")]
	public Control LeaderboardControl;

	[Export(PropertyHint.None, "")]
	public Control LeaderboardLoading;

	[Export(PropertyHint.None, "")]
	public Control LeaderboardEntriesRoot;

	[Export(PropertyHint.None, "")]
	public TabBar LeaderboardTabBar;

	[Export(PropertyHint.None, "")]
	public Button StartButton;

	[Export(PropertyHint.None, "")]
	public int LeaderboardCount = 20;

	[Export(PropertyHint.None, "")]
	public float ManualScrollSpeed = 700f;

	[Export(PropertyHint.None, "")]
	public bool ShowDummyLeaderboardData;

	private LeaderboardMode _leaderboardMode;

	private readonly List<LeaderboardEntryUIController> _leaderboardEntries = new List<LeaderboardEntryUIController>(32);

	private int _currentTabIndex;

	private double _updateSeedCountdownTime;

	private int _lastSecondsUntilReset;

	private float _scrollPos;

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
		ShowDummyLeaderboardData = false;
	}

	public override void _Ready()
	{
		base._Ready();
		ResetScrolling();
		LeaderboardLoading.Visible = false;
		EnsureLeaderboardEntries(20);
	}

	public override void ViewDidAppear()
	{
		base.ViewDidAppear();
		_lastSecondsUntilReset = -1;
		ResetScrolling();
	}

	public override void ViewDidDisappear()
	{
		base.ViewDidDisappear();
		ResetScrolling();
	}

	public override void OnUIUpdate(double delta)
	{
		base.OnUIUpdate(delta);
		HandleManualScroll(delta);
		_updateSeedCountdownTime += delta;
		if (_updateSeedCountdownTime >= 1.0)
		{
			_updateSeedCountdownTime--;
			UpdateSeedCountdownLabel();
		}
	}

	public override void _Input(InputEvent inputEvent)
	{
		base._Input(inputEvent);
		if (!IsVisible() || !InputManager.IsCursorVisible)
		{
			return;
		}
		HandleTabBar(LeaderboardTabBar);
		if (!inputEvent.IsActionReleased(InputActions.UiCancel))
		{
			return;
		}
		WaitFrameJob.Create(delegate
		{
			if (this.IsValid())
			{
				GetViewport().SetInputAsHandled();
				OnCloseButtonClicked();
			}
		}, 1uL);
	}

	private void HandleTabBar(TabBar tabBar)
	{
		if (Input.IsActionJustPressed(InputActions.UiTabNext))
		{
			int currentTabIndex = tabBar.CurrentTab;
			currentTabIndex = (currentTabIndex + 1) % tabBar.TabCount;
			tabBar.SetCurrentTab(currentTabIndex);
			SetTabActive(currentTabIndex);
		}
		if (Input.IsActionJustPressed(InputActions.UiTabPrev))
		{
			int currentTabIndex2 = tabBar.CurrentTab;
			currentTabIndex2 = (currentTabIndex2 - 1 + tabBar.TabCount) % tabBar.TabCount;
			tabBar.SetCurrentTab(currentTabIndex2);
			SetTabActive(currentTabIndex2);
		}
	}

	private void SetTabActive(int index)
	{
		if (index != _currentTabIndex)
		{
			UpdateLeaderboard((LeaderboardMode)index);
			_currentTabIndex = index;
			StartButton.GrabFocus();
		}
	}

	public override void Show()
	{
		bool num = IsVisible();
		if (!num)
		{
			StartButton.Disabled = !LevelManager.Instance.IsValid() || !LevelManager.Instance.NetworkComponent.HasAuthority();
			InputManager.Instance.RequestShowCursor(this);
			PlayerHudController.Instance.SetVisible(isVisible: false);
			UpdateSeedCountdownLabel();
		}
		base.Show();
		if (!num)
		{
			UpdateUI();
		}
	}

	public override void Hide()
	{
		if (IsVisible())
		{
			InputManager.Instance.ReleaseShowCursor(this);
			PlayerHudController.Instance.SetVisible(isVisible: true);
		}
		base.Hide();
	}

	private void EnsureLeaderboardEntries(int count)
	{
		int delta = count - _leaderboardEntries.Count;
		if (delta > 0)
		{
			for (int i = 0; i < delta; i++)
			{
				LeaderboardEntryUIController entry = LeaderboardEntryPrefab.Instantiate<LeaderboardEntryUIController>(PackedScene.GenEditState.Disabled);
				entry.SetVisible(visible: false);
				LeaderboardEntriesRoot.AddChild(entry, forceReadableName: false, InternalMode.Disabled);
				_leaderboardEntries.Add(entry);
			}
		}
	}

	private void HideAllLeaderboardEntries()
	{
		LeaderboardLoading.Visible = true;
		foreach (LeaderboardEntryUIController leaderboardEntry in _leaderboardEntries)
		{
			leaderboardEntry.SetVisible(visible: false);
		}
	}

	private void UpdateUI()
	{
		if (!LeaderboardControl.IsValid() || !SpeedrunManager.Instance.IsValid())
		{
			return;
		}
		if (!SpeedrunManager.Instance.HasLeaderboard())
		{
			HideAllLeaderboardEntries();
		}
		SpeedrunManager.Instance.EnsureLeaderboards(delegate(bool available)
		{
			if (this.IsValid() && LeaderboardControl.IsValid())
			{
				LeaderboardLoading.Visible = false;
				if (available)
				{
					LeaderboardControl.Visible = true;
					UpdateLeaderboard(_leaderboardMode);
				}
			}
		});
	}

	private void UpdateLeaderboard(LeaderboardMode mode)
	{
		try
		{
			_leaderboardMode = mode;
			if (!SpeedrunManager.Instance.HasLeaderboard())
			{
				return;
			}
			HideAllLeaderboardEntries();
			if (ShowDummyLeaderboardData)
			{
				CreateDummyLeaderboardEntries(100);
				LeaderboardLoading.Visible = false;
				return;
			}
			SpeedrunManager.Instance.GetLeaderboardEntries(mode, LeaderboardCount, delegate(bool success, ILeaderboardEntry[] entries)
			{
				LeaderboardLoading.Visible = false;
				if (success && entries != null && entries.Length != 0)
				{
					int num = entries.Length;
					EnsureLeaderboardEntries(num);
					for (int i = 0; i < num; i++)
					{
						ILeaderboardEntry leaderboardEntry = entries[i];
						int groupSize = 1;
#if !IOS && !DISABLE_STEAMWORKS
						if (leaderboardEntry is SteamLeaderboardEntry steamLeaderboardEntry && steamLeaderboardEntry.Entry.Details != null && steamLeaderboardEntry.Entry.Details.Length != 0)
						{
							int num2 = steamLeaderboardEntry.Entry.Details[0];
							if (num2 != 1)
							{
								groupSize = num2;
							}
						}
#endif
						_leaderboardEntries[i].SetVisible(visible: true);
						_leaderboardEntries[i].SetData(leaderboardEntry.User, leaderboardEntry.IsLocalPlayer, leaderboardEntry.GlobalRank, groupSize, leaderboardEntry.Score);
					}
				}
			});
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
	}

	private void UpdateSeedCountdownLabel()
	{
		int secondsUntilReset = Helper.GetSecondsUntilNextWeek();
		if (secondsUntilReset != _lastSecondsUntilReset)
		{
			_lastSecondsUntilReset = secondsUntilReset;
			TimeSpan t = TimeSpan.FromSeconds(secondsUntilReset);
			string formatted = $"{(int)t.TotalDays:00}:{t.Hours:00}:{t.Minutes:00}:{t.Seconds:00}";
			SeedCountdownLabel.Text = formatted;
		}
	}

	private void OnStartGameClicked()
	{
		GameModeManager.Instance.SetMode(1);
		Hide();
		GameController.Instance.LoadGameplayLevelInNetwork();
	}

	private void OnCloseButtonClicked()
	{
		Hide();
	}

	private void HandleManualScroll(double delta)
	{
		float inputDir = Input.GetActionStrength(InputActions.UiScrollDown) - Input.GetActionStrength(InputActions.UiScrollUp);
		if (Mathf.Abs(inputDir) > 0.1f)
		{
			_scrollPos += inputDir * ManualScrollSpeed * (float)delta;
			int maxScroll = (int)(LeaderboardScrollContainer.GetVScrollBar().MaxValue - LeaderboardScrollContainer.GetVScrollBar().Page);
			_scrollPos = Mathf.Clamp(_scrollPos, 0f, maxScroll);
			LeaderboardScrollContainer.ScrollVertical = (int)_scrollPos;
		}
	}

	private void ResetScrolling()
	{
		LeaderboardScrollContainer.ScrollVertical = 0;
		_scrollPos = 0f;
	}

	private void CreateDummyLeaderboardEntries(int count)
	{
		EnsureLeaderboardEntries(count);
		GamePlatformUser dummyUser = new GamePlatformUser
		{
			Name = "Dummy User"
		};
		for (int i = 0; i < count; i++)
		{
			_leaderboardEntries[i].SetVisible(visible: true);
			_leaderboardEntries[i].SetData(dummyUser, isLocalPlayer: false, i, 1, 1);
		}
	}
}
