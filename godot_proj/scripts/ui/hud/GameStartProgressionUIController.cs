using Godot;

[GlobalClass]
public partial class GameStartProgressionUIController : UIViewControllerBase
{
	public static GameStartProgressionUIController Instance;

	[Export(PropertyHint.None, "")]
	public Button[] StartGameButtons;

	[Export(PropertyHint.None, "")]
	public Control ConsecutiveLabel;

	[Export(PropertyHint.None, "")]
	public Label NameLabel;

	[Export(PropertyHint.None, "")]
	public RichTextLabel DescriptionLabel;

	[Export(PropertyHint.None, "")]
	public Texture2D AvailableIcon;

	[Export(PropertyHint.None, "")]
	public Texture2D LockedIcon;

	[Export(PropertyHint.None, "")]
	public Texture2D UnlockedIcon;

	[Export(PropertyHint.None, "")]
	public Texture2D DoneIcon;

	[Export(PropertyHint.None, "")]
	public TextureRect[] RewardIcons;

	[Export(PropertyHint.None, "")]
	public TextureRect Icon;

	[Export(PropertyHint.None, "")]
	public Container RewardsContainer;

	[Export(PropertyHint.None, "")]
	public string RescueDescriptionDotText = "";

	[Export(PropertyHint.None, "")]
	public Button StartButton;

	private DifficultyLevel _selectedDifficulty = DifficultyLevel.Normal;

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
	}

	public override void _Ready()
	{
		base._Ready();
		Button[] startButtons = StartGameButtons ?? System.Array.Empty<Button>();
		for (int i = 0; i < 9; i++)
		{
			if (IsDifficultyUnlocked((DifficultyLevel)i))
			{
				_selectedDifficulty = (DifficultyLevel)i;
			}
		}
		for (int j = 0; j < startButtons.Length; j++)
		{
			int index = j;
			if (startButtons[j].IsValid())
			{
				startButtons[j].Pressed += delegate
				{
					OnSelectDifficultyClicked(index);
				};
			}
		}
	}

	private bool IsDifficultyUnlocked(DifficultyLevel level, bool onlyLocalPlayer = false)
	{
		if (onlyLocalPlayer)
		{
			if (Player.LocalPlayer.IsValid())
			{
				return Player.LocalPlayer.PlayerProgressionComponent.IsDifficultyUnlocked(level);
			}
			return false;
		}
		if (!PlayerManager.Instance.IsValid())
		{
			return false;
		}
		foreach (Player player in PlayerManager.Instance.GetAllPlayer())
		{
			if (player.IsValid() && player.PlayerProgressionComponent.IsValid() && player.PlayerProgressionComponent.IsDifficultyUnlocked(level))
			{
				return true;
			}
		}
		return false;
	}

	public override void _Input(InputEvent inputEvent)
	{
		base._Input(inputEvent);
		if (!IsVisible() || !InputManager.IsCursorVisible || !inputEvent.IsActionReleased(InputActions.UiCancel))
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

	private void UpdateUI()
	{
		if (!CustomGameManager.Instance.IsValid() || !NameLabel.IsValid() || !DescriptionLabel.IsValid() || !ConsecutiveLabel.IsValid() || !RewardsContainer.IsValid() || !Icon.IsValid())
		{
			return;
		}
		DifficultyMode difficulty = CustomGameManager.Instance.DifficultyModes[(int)_selectedDifficulty];
		if (!difficulty.IsValid())
		{
			return;
		}
		NameLabel.Text = difficulty.Name.GetLocalizedValue();
		DescriptionLabel.Text = difficulty.Description.GetLocalizedValue().ToString().Replace("{dot} ", "");
		DescriptionLabel.Text = DescriptionLabel.Text.Replace("{dot}", "");
		ConsecutiveLabel.Visible = difficulty.IsConsecutive;
		Button[] startButtons = StartGameButtons ?? System.Array.Empty<Button>();
		for (int i = 0; i < startButtons.Length; i++)
		{
			if (startButtons[i].IsValid())
			{
				SetButtonSelected(startButtons[i], i == (int)_selectedDifficulty);
			}
		}
		RewardsContainer.Visible = difficulty.Rewards.IsNotNullAndEmpty();
		TextureRect[] rewardIcons = RewardIcons ?? System.Array.Empty<TextureRect>();
		for (int j = 0; j < rewardIcons.Length; j++)
		{
			if (!rewardIcons[j].IsValid())
			{
				continue;
			}
			if (difficulty.Rewards.IsNotNullAndEmpty() && difficulty.Rewards.Length > j)
			{
				rewardIcons[j].SelfModulate = (IsDifficultyUnlocked(_selectedDifficulty + 1, onlyLocalPlayer: true) ? Colors.White : Colors.Black);
				rewardIcons[j].Texture = difficulty.Rewards[j].Icon;
			}
			else
			{
				rewardIcons[j].Texture = null;
			}
		}
		Icon.Texture = difficulty.Icon;
	}

	private void SetButtonSelected(Button button, bool selected)
	{
		button.ToggleMode = selected;
		button.ButtonPressed = selected;
	}

	private void SetButtonState(Button button, DifficultyButtonState state, bool setIcon)
	{
		switch (state)
		{
		case DifficultyButtonState.Available:
			button.Disabled = false;
			button.FocusMode = Control.FocusModeEnum.All;
			if (setIcon)
			{
				button.Icon = AvailableIcon;
			}
			break;
		case DifficultyButtonState.Locked:
			button.Disabled = true;
			button.FocusMode = Control.FocusModeEnum.None;
			if (setIcon)
			{
				button.Icon = LockedIcon;
			}
			break;
		case DifficultyButtonState.Unlocked:
			button.Disabled = false;
			button.FocusMode = Control.FocusModeEnum.All;
			if (setIcon)
			{
				button.Icon = UnlockedIcon;
			}
			break;
		case DifficultyButtonState.Done:
			button.Disabled = false;
			button.FocusMode = Control.FocusModeEnum.All;
			if (setIcon)
			{
				button.Icon = DoneIcon;
			}
			break;
		}
	}

	public override void Show()
	{
		if (!IsVisible())
		{
			LevelManager levelManager = LevelManager.Instance;
			bool canStartGame = !levelManager.IsValid() || !levelManager.NetworkComponent.IsValid() || levelManager.NetworkComponent.HasAuthority();
			if (StartButton.IsValid())
			{
				StartButton.Disabled = !canStartGame;
			}
			if (InputManager.Instance.IsValid())
			{
				InputManager.Instance.RequestShowCursor(this);
			}
			if (PlayerHudController.Instance.IsValid())
			{
				PlayerHudController.Instance.SetVisible(isVisible: false);
			}
			for (int i = 0; i < 9; i++)
			{
				if (IsDifficultyUnlocked((DifficultyLevel)i))
				{
				}
			}
			Button[] startButtons = StartGameButtons ?? System.Array.Empty<Button>();
			for (int j = 0; j < startButtons.Length; j++)
			{
				if (!startButtons[j].IsValid())
				{
					continue;
				}
				DifficultyLevel difficulty = (DifficultyLevel)j;
				Button button = startButtons[j];
				bool isUnlocked = IsDifficultyUnlocked(difficulty);
				if (difficulty == DifficultyLevel.Easy || difficulty == DifficultyLevel.Peaceful)
				{
					SetButtonState(button, DifficultyButtonState.Available, setIcon: false);
				}
				else if (!isUnlocked)
				{
					SetButtonState(button, DifficultyButtonState.Locked, setIcon: true);
				}
				else if (!IsDifficultyUnlocked(difficulty + 1, onlyLocalPlayer: true))
				{
					SetButtonState(button, DifficultyButtonState.Unlocked, setIcon: true);
				}
				else
				{
					SetButtonState(button, DifficultyButtonState.Done, setIcon: true);
				}
			}
			UpdateUI();
		}
		base.Show();
	}

	public override void Hide()
	{
		if (IsVisible())
		{
			if (InputManager.Instance.IsValid())
			{
				InputManager.Instance.ReleaseShowCursor(this);
			}
			if (PlayerHudController.Instance.IsValid())
			{
				PlayerHudController.Instance.SetVisible(isVisible: true);
			}
		}
		base.Hide();
	}

	private void OnSelectDifficultyClicked(int index)
	{
		_selectedDifficulty = (DifficultyLevel)index;
		UpdateUI();
	}

	private void OnStartGameClicked()
	{
		GameModeManager.Instance.SetMode(3);
		CustomGameManager.Instance.ApplyDifficulty(_selectedDifficulty);
		Hide();
		GameController.Instance.LoadGameplayLevelInNetwork();
	}

	private void OnCloseButtonClicked()
	{
		Hide();
	}
}
