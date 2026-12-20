using System;
using Godot;

[GlobalClass]
public partial class SliderUIControl : UIControlBase
{
	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public Label Title;

	[Export(PropertyHint.None, "")]
	public LineEdit Value;

	[Export(PropertyHint.None, "")]
	public Slider Slider;

	[Export(PropertyHint.None, "")]
	public Control BackgroundRect;

	[Export(PropertyHint.None, "")]
	public Control ChangedControl;

	[Export(PropertyHint.None, "")]
	public Control ShowGamepadControl;

	[Export(PropertyHint.None, "")]
	public Control ShowKeyboardControl;

	[Export(PropertyHint.None, "")]
	public bool ShowDecimals = true;

	[ExportGroup("Layout Settings", "")]
	[Export(PropertyHint.None, "")]
	public bool OverrideSliderWidth;

	[Export(PropertyHint.None, "")]
	public float MinSliderWidth = 500f;

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public float MinValue;

	[Export(PropertyHint.None, "")]
	public float MaxValue = 1f;

	[Export(PropertyHint.None, "")]
	public float Step = 0.1f;

	public Action<float> OnValueChanged;

	private float _currentValue;

	private float _defaultValue;

	private bool _hadFocusLastFrame;

	private string _format = "F0";

	private string _suffix;

	private FocusModeEnum _sliderFocusMode;

	private FocusModeEnum _valueFocusMode;

	private InputSource _lastInputSource;

	private static readonly StringName FontColorName = new StringName("font_color");

	private static readonly StringName FontUneditableColorName = new StringName("font_uneditable_color");

	private static readonly StringName NormalStyleName = new StringName("normal");

	private static readonly StringName ReadOnlyStyleName = new StringName("read_only");

	public float CurrentValue => _currentValue;

	public override void _Ready()
	{
		base._Ready();
		if (Game.IsRunningOnMobile)
		{
			Value.Editable = false;
			Value.FocusMode = FocusModeEnum.None;
			Value.MouseFilter = MouseFilterEnum.Ignore;
			Value.AddThemeColorOverride(FontUneditableColorName, Value.GetThemeColor(FontColorName));
			Value.AddThemeStyleboxOverride(ReadOnlyStyleName, Value.GetThemeStylebox(NormalStyleName));
		}
		_sliderFocusMode = Slider.FocusMode;
		_valueFocusMode = Value.FocusMode;
		Slider.MouseEntered += base.GrabFocusOnHover;
		Value.MouseEntered += base.GrabFocusOnHover;
		if (OverrideSliderWidth)
		{
			Vector2 minSliderSize = Slider.CustomMinimumSize;
			minSliderSize.X = MinSliderWidth;
			Slider.CustomMinimumSize = minSliderSize;
		}
		Slider.Step = Step;
		Slider.MinValue = MinValue;
		Slider.MaxValue = MaxValue;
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
				Slider.SetValue(_currentValue - Step);
				UISoundManager.Instance.Play(UISoundType.Click);
			}
			else if (Input.IsActionJustPressed(InputActions.UiRight))
			{
				Slider.SetValue(_currentValue + Step);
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

	public void InjectInput(float value)
	{
		Slider.SetValue(_currentValue + value * Step);
		UISoundManager.Instance.Play(UISoundType.Click);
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

	public void SetValues(float min, float max, float step, string format = "F1", string suffix = null)
	{
		MinValue = min;
		MaxValue = max;
		Step = step;
		_format = format;
		_suffix = suffix;
		Slider.MinValue = MinValue;
		Slider.MaxValue = MaxValue;
		Slider.Step = Step;
	}

	public void SetCurrentValue(float val, bool sendNotification = true, bool forceUpdate = false)
	{
		float oldValue = _currentValue;
		_currentValue = Mathf.Clamp(val, MinValue, MaxValue);
		string text = _currentValue.ToString(ShowDecimals ? _format : "F0");
		if (!string.IsNullOrEmpty(_suffix))
		{
			text += _suffix;
		}
		Value.Text = text;
		UpdateChangedRect();
		Slider.SetValueNoSignal(_currentValue);
		if (forceUpdate || (sendNotification && Math.Abs(oldValue - _currentValue) > 1E-06f))
		{
			OnValueChanged?.Invoke(_currentValue);
		}
	}

	public void SetDefaultValue(float defaultValue)
	{
		_defaultValue = defaultValue;
		UpdateChangedRect();
	}

	public override void ApplyDefaultValue()
	{
		SetCurrentValue(_defaultValue);
	}

	private void UpdateChangedRect()
	{
		ChangedControl.Visible = Math.Abs(_currentValue - _defaultValue) > 1E-06f;
	}

	public void OnValueEditLostFocus()
	{
		SetCurrentValue(_currentValue, sendNotification: false);
	}

	public void OnSliderValueChanged(float val)
	{
		SetCurrentValue(val);
		UISoundManager.Instance.Play(UISoundType.Click);
	}

	public void OnSliderDragEnded(bool valueChanged)
	{
		if (valueChanged)
		{
			SetCurrentValue(_currentValue, sendNotification: true, forceUpdate: true);
		}
	}

	public void OnValueEditEnded(string newText)
	{
		string sanitizedText = SanitizeFloatInput(newText);
		Value.Text = sanitizedText;
		if (float.TryParse(sanitizedText, out var value))
		{
			float val = Mathf.Clamp(value, MinValue, MaxValue);
			SetCurrentValue(val);
		}
	}

	public override void SetEnabled(bool enabled)
	{
		base.SetEnabled(enabled);
		Slider.Editable = enabled;
		Slider.FocusMode = (enabled ? _sliderFocusMode : FocusModeEnum.None);
		Value.Editable = enabled && !Game.IsRunningOnMobile;
		Value.FocusMode = (enabled ? _valueFocusMode : FocusModeEnum.None);
	}

	private string SanitizeFloatInput(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return string.Empty;
		}
		string result = string.Empty;
		bool hasDecimalPoint = false;
		foreach (char c in input)
		{
			if ((c == '.' || c == ',') && !hasDecimalPoint)
			{
				result += c;
				hasDecimalPoint = true;
			}
			else if (char.IsDigit(c))
			{
				result += c;
			}
		}
		return result;
	}
}
