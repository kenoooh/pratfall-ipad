using System;
using Godot;
using Godot.Collections;

[GlobalClass]
public partial class CarouselUIControl : UIControlBase
{
	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public Label Title;

	[Export(PropertyHint.None, "")]
	public Label Value;

	[Export(PropertyHint.None, "")]
	public Button ButtonLeft;

	[Export(PropertyHint.None, "")]
	public Button ButtonRight;

	[Export(PropertyHint.None, "")]
	public Control BackgroundRect;

	[Export(PropertyHint.None, "")]
	public Control ChangeControl;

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

	private FocusModeEnum _buttonLeftFocusMode;

	private FocusModeEnum _buttonRightFocusMode;

	private InputSource _lastInputSource;

	public int CurrentIndex => _currentIndex;

	public override void _Ready()
	{
		base._Ready();
		_buttonLeftFocusMode = ButtonLeft.FocusMode;
		_buttonRightFocusMode = ButtonRight.FocusMode;
		ButtonLeft.MouseEntered += base.GrabFocusOnHover;
		ButtonRight.MouseEntered += base.GrabFocusOnHover;
		Value.MouseEntered += base.GrabFocusOnHover;
		UpdateInputChange();
	}

	public void OnUIUpdate(double delta)
	{
		if (!base.IsEnabled)
		{
			return;
		}
		bool hasFocus = HasFocus();
		if (hasFocus)
		{
			if (Input.IsActionJustPressed(InputActions.UiLeft))
			{
				OnButtonLeftPressed();
				UISoundManager.Instance.Play(UISoundType.Click);
			}
			if (Input.IsActionJustPressed(InputActions.UiRight))
			{
				OnButtonRightPressed();
				UISoundManager.Instance.Play(UISoundType.Click);
			}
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
			if (InputManager.IsInputSourceKeyboardOrMouse(inputSource) || InputManager.IsInputSourceTouch(inputSource))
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

	public void SetValuesArray(string[] values)
	{
		if (Values == null)
		{
			Values = new Array<string>();
		}
		else
		{
			Values.Clear();
		}
		if (values != null)
		{
			foreach (string value in values)
			{
				Values.Add(value);
			}
		}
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
			if (_currentIndex >= 0 && _currentIndex < Values.Count)
			{
				Value.Text = Values[_currentIndex];
			}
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

	public void OnButtonLeftPressed()
	{
		SetCurrentValue(_currentIndex - 1);
	}

	public void OnButtonRightPressed()
	{
		SetCurrentValue(_currentIndex + 1);
	}

	public override void SetEnabled(bool enabled)
	{
		base.SetEnabled(enabled);
		ButtonLeft.Disabled = !enabled;
		ButtonLeft.FocusMode = (enabled ? _buttonLeftFocusMode : FocusModeEnum.None);
		ButtonRight.Disabled = !enabled;
		ButtonRight.FocusMode = (enabled ? _buttonRightFocusMode : FocusModeEnum.None);
	}

	private void UpdateChangedRect()
	{
		ChangeControl.Visible = ShowChangedRect && _currentIndex != _defaultValue;
	}
}
