using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
public partial class ReportPlayerUIViewController : UIViewControllerBase, ILifecycleHandler
{
	public static ReportPlayerUIViewController Instance;

	[Export(PropertyHint.None, "")]
	public TextEdit Text;

	[Export(PropertyHint.None, "")]
	public Button SendButton;

	private NetworkLobbyMember _member;

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
	}

	public override void OnUIUpdate(double delta)
	{
		base.OnUIUpdate(delta);
		if (!InputManager.IsCursorVisible || !this.IsValid())
		{
			return;
		}
		SendButton.Disabled = Text.Text.Trim().Length == 0;
		if (Input.IsActionJustPressed(InputActions.UiCancel))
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
		if (!Game.Platform.IsSupportingVirtualKeyboard() || !Text.HasFocus() || !Input.IsActionJustPressed(InputActions.UiAccept))
		{
			return;
		}
		Game.Platform.ShowVirtualKeyboard(Localization.JoinUITextFieldText, Text.Text, 512, delegate(string text)
		{
			if (text != null && this.IsValid())
			{
				Text.SetText(text);
			}
		});
	}

	public void Show(NetworkLobbyMember member)
	{
		_member = member;
		SendButton.Disabled = true;
		Text.Text = "";
		if (!IsVisible())
		{
			if (Player.LocalPlayer.IsValid())
			{
				Player.LocalPlayer.SetPauseMode(isPaused: true);
			}
			InputManager.Instance.RequestShowCursor(this);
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

	private void OnCancelButtonClicked()
	{
		Hide();
	}

	private void OnSendButtonClicked()
	{
		Network.LobbyManager.ReportPlayer(_member, Text.Text.Trim());
		Hide();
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
