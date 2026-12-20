using System.Runtime.CompilerServices;
using Godot;
#if !IOS && !DISABLE_STEAMWORKS
using Steamworks;
#endif

[GlobalClass]
public partial class JoinUIViewController : UIViewControllerBase, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public LineEdit RoomNameLineEdit;

	[Export(PropertyHint.None, "")]
	public Control[] FriendsListControls;

	[Export(PropertyHint.None, "")]
	public Button JoinButton;

	[Export(PropertyHint.None, "")]
	public Control BackButtonPanelRoot;

	private bool _isOverlayOpen;

	public override void _EnterTree()
	{
		base._EnterTree();
#if !IOS && !DISABLE_STEAMWORKS
		SteamFriends.OnGameOverlayActivated += SteamFriendsOnOnGameOverlayActivated;
#endif
	}

	public override void _Ready()
	{
		base._Ready();
		if (RoomNameLineEdit.IsValid())
		{
			RoomNameLineEdit.TextSubmitted += OnRoomNameSubmitted;
		}
		if (RoomNameLineEdit.IsValid())
		{
			RoomNameLineEdit.TextChanged += OnRoomNameTextChanged;
		}
		if (!Game.Platform.IsSupportingFriendsList())
		{
			Control[] friendsListControls = FriendsListControls;
			for (int i = 0; i < friendsListControls.Length; i++)
			{
				friendsListControls[i].Visible = false;
			}
			DefaultFocusControl = JoinButton;
		}
	}

	public override void _ExitTree()
	{
		base._ExitTree();
#if !IOS && !DISABLE_STEAMWORKS
		SteamFriends.OnGameOverlayActivated -= SteamFriendsOnOnGameOverlayActivated;
#endif
	}

	private void SteamFriendsOnOnGameOverlayActivated(bool open)
	{
		_isOverlayOpen = open;
	}

	public override void OnUIUpdate(double delta)
	{
		base.OnUIUpdate(delta);
		if (!InputManager.IsCursorVisible || !this.IsValid())
		{
			return;
		}
		if (Input.IsActionJustPressed(InputActions.UiCancel) && !_isOverlayOpen)
		{
			WaitFrameJob.Create(delegate
			{
				if (this.IsValid())
				{
					GetViewport().SetInputAsHandled();
					Hide();
				}
			}, 1uL);
		}
		if (!Game.Platform.IsSupportingVirtualKeyboard() || !RoomNameLineEdit.HasFocus() || !Input.IsActionJustPressed(InputActions.UiAccept))
		{
			return;
		}
		Game.Platform.ShowVirtualKeyboard(Localization.JoinUITextFieldText, RoomNameLineEdit.Text, 125, delegate(string text)
		{
			if (text != null && this.IsValid())
			{
				RoomNameLineEdit.SetText(text.ToUpperInvariant());
				FocusJoinButtonIfCodeEntered();
			}
		});
	}

	private void FocusJoinButtonIfCodeEntered()
	{
		if (JoinButton.IsValid() && !string.IsNullOrWhiteSpace(RoomNameLineEdit.Text))
		{
			JoinButton.GrabFocus();
		}
	}

	private void OnRoomNameTextChanged(string text)
	{
		string upper = text.ToUpperInvariant();
		if (!(upper == text))
		{
			int caret = RoomNameLineEdit.CaretColumn;
			RoomNameLineEdit.Text = upper;
			RoomNameLineEdit.CaretColumn = caret;
		}
	}

	private void OnRoomNameSubmitted(string text)
	{
		FocusJoinButtonIfCodeEntered();
	}

	private void OnOpenFriendsListButtonClicked()
	{
		Steam.OpenSteamFriendsListOverlay();
	}

	private void OnJoinButtonClicked()
	{
		if (MainMenuUIViewController.Instance.IsValid() && RoomNameLineEdit.IsValid())
		{
			string roomCode = RoomNameLineEdit.Text;
			if (!string.IsNullOrEmpty(roomCode))
			{
				string sanitizedRoomCode = NetworkHelper.SanitizeRoomCode(roomCode);
				MainMenuUIViewController.Instance.JoinSession(sanitizedRoomCode);
			}
		}
	}

	private void OnBackButtonClicked()
	{
		if (!_isOverlayOpen)
		{
			Hide();
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
