using System;
using System.Runtime.CompilerServices;
using Godot;
#if !IOS && !DISABLE_STEAMWORKS
using Steamworks;
#endif

[GlobalClass]
public partial class DemoEndScreenUIController : UIViewControllerBase, ILifecycleHandler
{
	public static DemoEndScreenUIController Instance;

	[Export(PropertyHint.None, "")]
	public VideoStreamPlayer VideoPlayer;

	[Export(PropertyHint.None, "")]
	public string FullVideoPath;

	[Export(PropertyHint.None, "")]
	public string SmallVideoPath;

	[Export(PropertyHint.None, "")]
	public Button ContinueButton;

	private Action _onComplete;

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
		var path = Game.Platform.IsHandheld() ? SmallVideoPath : FullVideoPath;
		if (VideoPlayer.Stream == null && !string.IsNullOrEmpty(path) && Godot.FileAccess.FileExists(path))
		{
			VideoStreamTheora stream = new VideoStreamTheora();
			stream.File = path;
			VideoPlayer.Stream = stream;
		}
	}

	public override void OnUIUpdate(double delta)
	{
		base.OnUIUpdate(delta);
		if (!Input.IsActionJustPressed(InputActions.UiCancel))
		{
			return;
		}
		WaitFrameJob.Create(delegate
		{
			if (this.IsValid())
			{
				GetViewport().SetInputAsHandled();
				OnContinueButtonClicked();
			}
		}, 1uL);
	}

	public void ShowWithCompletion(Action onComplete)
	{
		_onComplete = onComplete;
		Show();
		ContinueButton.Disabled = true;
		WaitJob.Create(delegate
		{
			if (ContinueButton.IsValid())
			{
				ContinueButton.Disabled = false;
			}
		}, 1.0);
	}

	public override void Show()
	{
		if (!IsVisible())
		{
			WaitFrameJob.Create(delegate
			{
				if (this.IsValid())
				{
					VideoPlayer.CustomMinimumSize = new Vector2(0f, VideoPlayer.Size.X * 0.5625f);
				}
			}, 1uL);
			if (LevelManager.Instance.IsValid())
			{
				LevelManager instance = LevelManager.Instance;
				instance.OnPostLevelLoad = (Action)Delegate.Combine(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
			}
			VideoPlayer.Visible = VideoPlayer.Stream != null;
			if (VideoPlayer.Visible) VideoPlayer.Play();
			int modeIndex = -1;
			if (GameModeManager.Instance.IsValid())
			{
				modeIndex = GameModeManager.Instance.GetCurrentModeIndex();
			}
			Analytics.Track("DemoOver", new AnalyticsGenericGameplay(GameController.Instance.SessionId_Gameplay, GameController.Instance.SessionId_Run, modeIndex));
			InputManager.Instance.RequestShowCursor(this);
			if (PlayerManager.Instance.IsValid())
			{
				foreach (Player item in PlayerManager.Instance.GetAllPlayer())
				{
					item.NetworkVoicePlayerComponent.Spatial3DEnabled = false;
				}
			}
		}
		base.Show();
	}

	private void OnPostLevelLoad()
	{
		Hide();
	}

	public override void Hide()
	{
		if (IsVisible())
		{
			if (LevelManager.Instance.IsValid())
			{
				LevelManager instance = LevelManager.Instance;
				instance.OnPostLevelLoad = (Action)Delegate.Remove(instance.OnPostLevelLoad, new Action(OnPostLevelLoad));
			}
			_onComplete = null;
			VideoPlayer.Stop();
			InputManager.Instance.ReleaseShowCursor(this);
			if (PlayerManager.Instance.IsValid())
			{
				foreach (Player item in PlayerManager.Instance.GetAllPlayer())
				{
					item.NetworkVoicePlayerComponent.Spatial3DEnabled = true;
					item.NetworkVoicePlayerComponent.SetAudioPosition(Vector3.Zero, local: true, Basis.Identity);
				}
			}
		}
		base.Hide();
	}

	[DebugAction("Demo")]
	public void ShowDemoEndScreen()
	{
		if (Instance.IsValid())
		{
			Instance.Show();
		}
	}

	private void OnContinueButtonClicked()
	{
		Action onComplete = _onComplete;
		Hide();
		onComplete?.Invoke();
	}

	private void OnWishlistButtonClicked()
	{
#if !IOS && !DISABLE_STEAMWORKS
		if (SteamClient.IsValid)
		{
			SteamFriends.OpenStoreOverlay(new AppId
			{
				Value = Game.Config.Steam.AppId
			});
		}
#endif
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
