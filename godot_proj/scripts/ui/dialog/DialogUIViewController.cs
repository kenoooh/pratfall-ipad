using System;
using Godot;

[GlobalClass]
public partial class DialogUIViewController : UIViewControllerBase
{
	public static DialogUIViewController Instance;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public Label TitleLabel;

	[Export(PropertyHint.None, "")]
	public Label MessageLabel;

	[Export(PropertyHint.None, "")]
	public Button OkButton;

	[Export(PropertyHint.None, "")]
	public Button CancelButton;

	[Export(PropertyHint.None, "")]
	public TextureRect Texture;

	[Export(PropertyHint.None, "")]
	public Control TextureContainer;

	private DialogUIShowOptions _options;

	private Action<bool> _onComplete;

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
		return _options.ShowAsOverlay;
	}

	public void Show(DialogUIShowOptions options, Action<bool> onComplete)
	{
		_options = options;
		base.Show();
		TitleLabel.Text = options.Title;
		MessageLabel.Text = options.Message;
		MessageLabel.Visible = !string.IsNullOrEmpty(options.Message);
		if (options.ShowTexture)
		{
			TextureContainer.Visible = true;
			Texture.Texture = options.Texture;
		}
		else
		{
			TextureContainer.Visible = false;
		}
		if (options.OkButtonText != null)
		{
			OkButton.Text = options.OkButtonText;
		}
		else
		{
			OkButton.Text = Localization.DialogOkText;
		}
		if (options.CancelButtonText != null)
		{
			CancelButton.Text = options.CancelButtonText;
		}
		else
		{
			CancelButton.Text = Localization.DialogCancelText;
		}
		CancelButton.Visible = !options.HideCancelButton;
		if (CancelButton.IsVisible())
		{
			CancelButton.GrabFocus();
		}
		else
		{
			OkButton.GrabFocus();
		}
		_onComplete = onComplete;
	}

	public void OnOkButtonClicked()
	{
		if (!_options.StayOpenOnOk)
		{
			Hide();
		}
		Action<bool> onComplete = _onComplete;
		_onComplete = null;
		onComplete?.Invoke(obj: true);
	}

	public void OnCancelButtonClicked()
	{
		Hide();
		Action<bool> onComplete = _onComplete;
		_onComplete = null;
		onComplete?.Invoke(obj: false);
	}
}
