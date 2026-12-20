using System;
using Godot;
using Godot.Collections;

[GlobalClass]
public partial class ToggleUIControl : UIControlBase
{
	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public Label Title;

	[Export(PropertyHint.None, "")]
	public Button ButtonToggle;

	[Export(PropertyHint.None, "")]
	public Control BackgroundRect;

	[Export(PropertyHint.None, "")]
	public Control ChangeControl;

	[Export(PropertyHint.None, "")]
	public Button ResetButton;

	[Export(PropertyHint.None, "")]
	public Control ShowGamepadControl;

	[Export(PropertyHint.None, "")]
	public Control ShowKeyboardControl;

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public Array<string> Values;

	[Export(PropertyHint.None, "")]
	public bool ShowChangedRect = true;

	public Action<int> OnValueChanged;

	private int _currentIndex;

	private int _defaultValue;

	private bool _hadFocusLastFrame;

	private FocusModeEnum _buttonToggleFocusMode;

	private InputSource _lastInputSource;

	public override void _Ready()
	{
		base._Ready();
		_buttonToggleFocusMode = ButtonToggle.FocusMode;
		ButtonToggle.MouseEntered += base.GrabFocusOnHover;
		UpdateInputChange();
	}

	public void OnUIUpdate(double delta)
	{
		if (!base.IsEnabled)
		{
			return;
		}
		bool hasFocus = HasFocus();
		if (hasFocus && Input.IsActionJustPressed(InputActions.UiAccept))
		{
			OnButtonTogglePressed();
			UISoundManager.Instance.Play(UISoundType.Click);
		}
		if (hasFocus != _hadFocusLastFrame)
		{
			if (hasFocus)
			{
				BackgroundRect.Visible = true;
			}
			else
			{
				BackgroundRect.Visible = false;
			}
		}
		_hadFocusLastFrame = hasFocus;
		UpdateInputChange();
	}

	public void UpdateInputChange()
	{
		InputSource inputSource = InputManager.LastInputSource;
		if (inputSource != _lastInputSource)
		{
			if (InputManager.IsInputSourceGamepad(inputSource))
			{
				ShowKeyboardControl.Visible = false;
				ShowGamepadControl.Visible = true;
			}
			if (InputManager.IsInputSourceKeyboardOrMouse(inputSource))
			{
				ShowGamepadControl.Visible = false;
				ShowKeyboardControl.Visible = true;
			}
		}
	}

	public void SetValues(Array<string> values)
	{
		Values = values;
		SetCurrentValue(_currentIndex, sendNotification: false);
	}

	public void SetCurrentValue(int index, bool sendNotification = true)
	{
		if (Values != null)
		{
			_currentIndex = index;
			if (_currentIndex < 0)
			{
				_currentIndex = Values.Count - 1;
			}
			else if (_currentIndex >= Values.Count)
			{
				_currentIndex = 0;
			}
			ButtonToggle.ToggleMode = _currentIndex == 1;
			ButtonToggle.ButtonPressed = _currentIndex == 1;
			ButtonToggle.Text = Values[_currentIndex];
			UpdateChangedRect();
			if (sendNotification)
			{
				OnValueChanged?.Invoke(_currentIndex);
			}
		}
	}

	public void SetDefaultValue(int defaultValue)
	{
		_defaultValue = defaultValue;
		UpdateChangedRect();
	}

	public override void ApplyDefaultValue()
	{
		SetCurrentValue(_defaultValue);
	}

	public void OnButtonTogglePressed()
	{
		SetCurrentValue(_currentIndex - 1);
	}

	public override void SetEnabled(bool enabled)
	{
		base.SetEnabled(enabled);
		ResetButton.Disabled = !enabled;
		ResetButton.FocusMode = (FocusModeEnum)(enabled ? 2 : 0);
		ButtonToggle.Disabled = !enabled;
		ButtonToggle.FocusMode = (enabled ? _buttonToggleFocusMode : FocusModeEnum.None);
	}

	private void UpdateChangedRect()
	{
		ChangeControl.Visible = ShowChangedRect && _currentIndex != _defaultValue;
	}
}
