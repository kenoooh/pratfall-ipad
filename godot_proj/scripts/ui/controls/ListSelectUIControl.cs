using System;
using Godot;
using Godot.Collections;

[GlobalClass]
public partial class ListSelectUIControl : UIControlBase
{
	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public Label Title;

	[Export(PropertyHint.None, "")]
	public Label Value;

	[Export(PropertyHint.None, "")]
	public Button OpenButton;

	[Export(PropertyHint.None, "")]
	public Control BackgroundRect;

	[Export(PropertyHint.None, "")]
	public Control ChangeControl;

	[Export(PropertyHint.None, "")]
	public Control ShowGamepadControl;

	[Export(PropertyHint.None, "")]
	public Control ShowKeyboardControl;

	[Export(PropertyHint.None, "")]
	public Control OpenIcon;

	[Export(PropertyHint.None, "")]
	public Control OpenPrompt;

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public bool ShowChangedRect = true;

	public Action<int> OnValueChanged;

	public Action OnOpenRequested;

	private const float ClickMaxDistance = 32f;

	private int _currentIndex;

	private bool _isPointerDown;

	private Vector2 _pointerDownPosition;

	private int _defaultValue;

	private bool _hadFocusLastFrame;

	private FocusModeEnum _openButtonFocusMode;

	private InputSource _lastInputSource;

	public Array<string> Values { get; private set; }

	public int CurrentIndex => _currentIndex;

	public override void _Ready()
	{
		base._Ready();
		_openButtonFocusMode = OpenButton.FocusMode;
		OpenButton.MouseEntered += base.GrabFocusOnHover;
		UpdateInputChange();
	}

	public override void _GuiInput(InputEvent inputEvent)
	{
		base._GuiInput(inputEvent);
		if (!base.IsEnabled || !(inputEvent is InputEventMouseButton mouseButton) || mouseButton.ButtonIndex != MouseButton.Left)
		{
			return;
		}
		if (mouseButton.Pressed)
		{
			_isPointerDown = true;
			_pointerDownPosition = mouseButton.GlobalPosition;
		}
		else if (_isPointerDown)
		{
			_isPointerDown = false;
			if (mouseButton.GlobalPosition.DistanceTo(_pointerDownPosition) <= 32f)
			{
				AcceptEvent();
				OnOpenPressed();
			}
		}
	}

	public void OnUIUpdate(double delta)
	{
		if (base.IsEnabled)
		{
			bool hasFocus = HasFocus();
			if (hasFocus && Input.IsActionJustPressed(InputActions.UiAccept))
			{
				OnOpenPressed();
			}
			if (hasFocus != _hadFocusLastFrame)
			{
				BackgroundRect.Visible = hasFocus;
			}
			_hadFocusLastFrame = hasFocus;
			UpdateInputChange();
			UpdateOpenHint(hasFocus);
		}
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

	public void SetCurrentValue(int index, bool sendNotification = true)
	{
		if (Values == null || Values.Count == 0)
		{
			_currentIndex = Math.Max(index, 0);
			return;
		}
		_currentIndex = Mathf.Clamp(index, 0, Values.Count - 1);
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

	public void OnOpenPressed()
	{
		if (base.IsEnabled)
		{
			UISoundManager.Instance.Play(UISoundType.Click);
			OnOpenRequested?.Invoke();
		}
	}

	public override void SetEnabled(bool enabled)
	{
		base.SetEnabled(enabled);
		OpenButton.Disabled = !enabled;
		OpenButton.FocusMode = (enabled ? _openButtonFocusMode : FocusModeEnum.None);
	}

	private void UpdateOpenHint(bool hasFocus)
	{
		bool showPrompt = hasFocus && InputManager.IsInputSourceGamepad(InputManager.LastInputSource);
		OpenPrompt.Visible = showPrompt;
		OpenIcon.Visible = !showPrompt;
	}

	private void UpdateChangedRect()
	{
		ChangeControl.Visible = ShowChangedRect && _currentIndex != _defaultValue;
	}
}
