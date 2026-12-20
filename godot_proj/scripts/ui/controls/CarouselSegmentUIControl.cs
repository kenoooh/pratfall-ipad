using System;
using Godot;
using Godot.Collections;

[GlobalClass]
public partial class CarouselSegmentUIControl : UIControlBase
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
	public Button ResetButton;

	[Export(PropertyHint.None, "")]
	public Control ShowGamepadControl;

	[Export(PropertyHint.None, "")]
	public Control ShowKeyboardControl;

	[Export(PropertyHint.None, "")]
	public Color ActiveSegmentColor;

	[Export(PropertyHint.None, "")]
	public Color InactiveSegmentColor;

	[Export(PropertyHint.None, "")]
	public Control SegmentParent;

	[Export(PropertyHint.None, "")]
	public TextureRect IconTitle;

	[Export(PropertyHint.None, "")]
	public TextureRect IconValue;

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public Array<string> Values;

	[Export(PropertyHint.None, "")]
	public bool ShowChangedRect = true;

	public Action<int> OnValueChanged;

	private Array<ColorRect> _segments = new Array<ColorRect>();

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
		foreach (string value in Values)
		{
			_ = value;
			ColorRect segment = new ColorRect();
			segment.SizeFlagsHorizontal = SizeFlags.ExpandFill;
			segment.SizeFlagsVertical = SizeFlags.ExpandFill;
			SegmentParent.AddChild(segment, forceReadableName: false, InternalMode.Disabled);
			_segments.Add(segment);
		}
		SetCurrentValue(_currentIndex, sendNotification: false);
	}

	public void SetCurrentValue(int index, bool sendNotification = true)
	{
		if (Values == null)
		{
			return;
		}
		_currentIndex = index;
		if (_currentIndex < 0)
		{
			_currentIndex = Values.Count - 1;
		}
		else if (_currentIndex >= Values.Count)
		{
			_currentIndex = 0;
		}
		foreach (ColorRect segment in _segments)
		{
			segment.Color = InactiveSegmentColor;
		}
		_segments[_currentIndex].Color = ActiveSegmentColor;
		Value.Text = Values[_currentIndex];
		UpdateChangedRect();
		if (sendNotification)
		{
			OnValueChanged?.Invoke(_currentIndex);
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
		ResetButton.Disabled = !enabled;
		ResetButton.FocusMode = (FocusModeEnum)(enabled ? 2 : 0);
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
