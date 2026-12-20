using System;
using Godot;

[GlobalClass]
public partial class ListenInputUIViewController : UIViewControllerBase
{
	public static ListenInputUIViewController Instance;

	[Export(PropertyHint.None, "")]
	public Label TitleLabel;

	[Export(PropertyHint.None, "")]
	public Label MessageLabel;

	[Export(PropertyHint.None, "")]
	public Button CancelButton;

	[Export(PropertyHint.None, "")]
	public Control DummyFocusControl;

	private InputType _inputType;

	private Action<bool, InputEvent> _onComplete;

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
		if (_onComplete != null && !inputEvent.IsAction(InputActions.UiListenCancel))
		{
			if (_inputType == InputType.KeyboardAndMouse && inputEvent.IsKeyboardEvent())
			{
				Hide();
				_onComplete(arg1: true, inputEvent);
				_onComplete = null;
				GetViewport().SetInputAsHandled();
			}
			if (_inputType == InputType.Gamepad && inputEvent.IsGamepadEvent() && (!(inputEvent is InputEventJoypadMotion motion) || !(Mathf.Abs(motion.AxisValue) < 0.8f)))
			{
				Hide();
				_onComplete?.Invoke(arg1: true, inputEvent);
				_onComplete = null;
				GetViewport().SetInputAsHandled();
			}
		}
	}

	public override void OnUIUpdate(double delta)
	{
		base.OnUIUpdate(delta);
		if (InputManager.IsCursorVisible && Input.IsActionJustReleased(InputActions.UiListenCancel))
		{
			OnCancelButtonClicked();
		}
	}

	public void Show(InputType inputType, string title, string description, string cancelText, Action<bool, InputEvent> onComplete)
	{
		base.Show();
		_inputType = inputType;
		TitleLabel.Text = title;
		MessageLabel.Text = description;
		CancelButton.Text = cancelText;
		DummyFocusControl.GrabFocus();
		_onComplete = onComplete;
	}

	public void OnCancelButtonClicked()
	{
		Hide();
		_onComplete?.Invoke(arg1: false, null);
		_onComplete = null;
	}
}
