using Godot;

[GlobalClass]
public partial class ManagePlayerUIViewController : UIViewControllerBase
{
	public static ManagePlayerUIViewController Instance;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public Label PlayerNameLabel;

	[Export(PropertyHint.None, "")]
	public Button OpenProfileButton;

	[Export(PropertyHint.None, "")]
	public Button BlockButton;

	[Export(PropertyHint.None, "")]
	public Button UnblockButton;

	[Export(PropertyHint.None, "")]
	public Button ReportButton;

	[Export(PropertyHint.None, "")]
	public Button CancelButton;

	private NetworkLobbyMember _lobbyMember;

	private Player _player;

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
	}

	public override void ViewDidAppear()
	{
		base.ViewDidAppear();
		InputManager.Instance.RequestShowCursor(this);
	}

	public override void ViewDidDisappear()
	{
		base.ViewDidDisappear();
		InputManager.Instance.ReleaseShowCursor(this);
	}

	public override void _Input(InputEvent inputEvent)
	{
		base._Input(inputEvent);
		if (!IsVisible() || !inputEvent.IsActionPressed(InputActions.UiCancel))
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

	public override bool ShowAsOverlay()
	{
		return false;
	}

	public void Show(NetworkLobbyMember lobbyMember, Player player)
	{
		_lobbyMember = lobbyMember;
		_player = player;
		base.Show();
		PlayerNameLabel.Text = _player.GetPlayerName();
		if (CancelButton.IsVisible())
		{
			CancelButton.GrabFocus();
		}
		UpdateButtons();
	}

	private void UpdateButtons()
	{
		if (_player.IsValid())
		{
			OpenProfileButton.Visible = Game.Platform.IsSupportingUserOverlay() && _lobbyMember.User.IsValid() && _lobbyMember.User.IsSamePlatform();
		}
		else
		{
			OpenProfileButton.Visible = false;
		}
		if (LocalBlockListManager.IsPlayerBlocked(_lobbyMember.GetLobbyMemberId()))
		{
			BlockButton.Visible = false;
			UnblockButton.Visible = true;
		}
		else
		{
			BlockButton.Visible = true;
			UnblockButton.Visible = false;
		}
		ReportButton.Visible = Network.LobbyManager.IsSupportingPlayerReporting();
		if (!Game.IsRunningOnConsole)
		{
			BlockButton.Visible = false;
			UnblockButton.Visible = false;
			ReportButton.Visible = false;
		}
	}

	private void OnBlockButtonClicked()
	{
		DialogUIShowOptions options = new DialogUIShowOptions
		{
			Title = Localization.BlockTitleText,
			Message = Localization.BlockPlayerText,
			OkButtonText = Localization.DialogYesText,
			CancelButtonText = Localization.DialogCancelText
		};
		DialogUIViewController.Instance.Show(options, delegate(bool response)
		{
			if (response && _player.IsValid())
			{
				LocalBlockListManager.BlockPlayer(_player.GetGamePlatformType(), _player.LobbyMember, _player.GetPlayerName());
				UpdateButtons();
			}
		});
	}

	private void OnUnblockButtonClicked()
	{
		DialogUIShowOptions options = new DialogUIShowOptions
		{
			Title = Localization.UnblockTitleText,
			Message = Localization.UnblockPlayerText,
			OkButtonText = Localization.DialogYesText,
			CancelButtonText = Localization.DialogCancelText
		};
		DialogUIViewController.Instance.Show(options, delegate(bool response)
		{
			if (response && _player.IsValid() && _lobbyMember != null)
			{
				LocalBlockListManager.UnblockPlayer(_lobbyMember.GetLobbyMemberId());
				UpdateButtons();
			}
		});
	}

	private void OnReportButtonPressed()
	{
		ReportPlayerUIViewController.Instance.Show(_lobbyMember);
	}

	private void OnCancelButtonClicked()
	{
		Hide();
	}

	private void OnOpenProfileButtonPressed()
	{
		Game.Platform.ShowUserOverlay(_lobbyMember.User);
	}
}
