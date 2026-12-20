using System;
using Godot;
using Godot.Collections;

public partial class InputOptionsContentUIView : OptionsContentUIViewBase
{
	[Export(PropertyHint.None, "")]
	public SliderUIControl MouseSensitivitySlider;

	[Export(PropertyHint.None, "")]
	public SliderUIControl GamepadCameraSensitivitySlider;

	[Export(PropertyHint.None, "")]
	public SliderUIControl VerticalCameraSensitivitySlider;

	[Export(PropertyHint.None, "")]
	public SliderUIControl StickDeadzoneSlider;

	[Export(PropertyHint.None, "")]
	public SliderUIControl TouchCameraSensitivitySlider;

	[Export(PropertyHint.None, "")]
	public Control JoyConMousePanel;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl JoyConMouseCarousel;

	[Export(PropertyHint.None, "")]
	public SliderUIControl JoyConMouseSensitivitySlider;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl InvertXAxisCarousel;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl InvertYAxisCarousel;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl AutoOpenChestsCarousel;

	[Export(PropertyHint.None, "")]
	public CarouselUIControl DoubleTapModeCarousel;

	[Export(PropertyHint.None, "")]
	public ButtonUIControl TouchLayoutButton;

	[Export(PropertyHint.None, "")]
	public PackedScene RemappingRowScene;

	[Export(PropertyHint.None, "")]
	public Control RemappingTable;

	public override void _Ready()
	{
		base._Ready();
		MouseSensitivitySlider.SetValues(10f, 400f, 1f, "F0", "%");
		MouseSensitivitySlider.SetCurrentValue(SettingsManager.Current.Input.MouseSensitivity * 100f);
		MouseSensitivitySlider.SetDefaultValue(InputSettings.Defaults.MouseSensitivity * 100f);
		SliderUIControl mouseSensitivitySlider = MouseSensitivitySlider;
		mouseSensitivitySlider.OnValueChanged = (Action<float>)Delegate.Combine(mouseSensitivitySlider.OnValueChanged, (Action<float>)delegate(float value)
		{
			SettingsManager.Current.Input.MouseSensitivity = value * 0.01f;
			SettingsManager.SaveSettings();
		});
		GamepadCameraSensitivitySlider.SetValues(10f, 400f, 1f, "F0", "%");
		GamepadCameraSensitivitySlider.SetCurrentValue(SettingsManager.Current.Input.GamepadCameraSensitivity * 100f);
		GamepadCameraSensitivitySlider.SetDefaultValue(InputSettings.Defaults.GamepadCameraSensitivity * 100f);
		SliderUIControl gamepadCameraSensitivitySlider = GamepadCameraSensitivitySlider;
		gamepadCameraSensitivitySlider.OnValueChanged = (Action<float>)Delegate.Combine(gamepadCameraSensitivitySlider.OnValueChanged, (Action<float>)delegate(float value)
		{
			SettingsManager.Current.Input.GamepadCameraSensitivity = value * 0.01f;
			SettingsManager.SaveSettings();
		});
		VerticalCameraSensitivitySlider.SetValues(25f, 200f, 1f, "F0", "%");
		VerticalCameraSensitivitySlider.SetCurrentValue(SettingsManager.Current.Input.VerticalCameraSensitivity * 100f);
		VerticalCameraSensitivitySlider.SetDefaultValue(InputSettings.Defaults.VerticalCameraSensitivity * 100f);
		SliderUIControl verticalCameraSensitivitySlider = VerticalCameraSensitivitySlider;
		verticalCameraSensitivitySlider.OnValueChanged = (Action<float>)Delegate.Combine(verticalCameraSensitivitySlider.OnValueChanged, (Action<float>)delegate(float value)
		{
			SettingsManager.Current.Input.VerticalCameraSensitivity = value * 0.01f;
			SettingsManager.SaveSettings();
		});
		StickDeadzoneSlider.SetValues(5f, 40f, 1f, "F0", "%");
		StickDeadzoneSlider.SetCurrentValue(SettingsManager.Current.Input.StickDeadzone * 100f);
		StickDeadzoneSlider.SetDefaultValue(InputSettings.Defaults.StickDeadzone * 100f);
		SliderUIControl stickDeadzoneSlider = StickDeadzoneSlider;
		stickDeadzoneSlider.OnValueChanged = (Action<float>)Delegate.Combine(stickDeadzoneSlider.OnValueChanged, (Action<float>)delegate(float value)
		{
			SettingsManager.Current.Input.StickDeadzone = value * 0.01f;
			SettingsManager.Current.Input.ApplyStickDeadzone();
			SettingsManager.SaveSettings();
		});
		TouchCameraSensitivitySlider.SetValues(10f, 400f, 1f, "F0", "%");
		TouchCameraSensitivitySlider.SetCurrentValue(SettingsManager.Current.Input.TouchCameraSensitivity * 100f);
		TouchCameraSensitivitySlider.SetDefaultValue(InputSettings.Defaults.TouchCameraSensitivity * 100f);
		SliderUIControl touchCameraSensitivitySlider = TouchCameraSensitivitySlider;
		touchCameraSensitivitySlider.OnValueChanged = (Action<float>)Delegate.Combine(touchCameraSensitivitySlider.OnValueChanged, (Action<float>)delegate(float value)
		{
			SettingsManager.Current.Input.TouchCameraSensitivity = value * 0.01f;
			SettingsManager.SaveSettings();
		});
		JoyConMouseCarousel.SetCurrentValue((int)SettingsManager.Current.Input.JoyConMouse);
		JoyConMouseCarousel.SetDefaultValue((int)InputSettings.Defaults.JoyConMouse);
		CarouselUIControl joyConMouseCarousel = JoyConMouseCarousel;
		joyConMouseCarousel.OnValueChanged = (Action<int>)Delegate.Combine(joyConMouseCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			SettingsManager.Current.Input.JoyConMouse = (JoyConMouseMode)index;
			SettingsManager.SaveSettings();
		});
		JoyConMouseSensitivitySlider.SetValues(10f, 400f, 1f, "F0", "%");
		JoyConMouseSensitivitySlider.SetCurrentValue(SettingsManager.Current.Input.JoyConMouseSensitivity * 100f);
		JoyConMouseSensitivitySlider.SetDefaultValue(InputSettings.Defaults.JoyConMouseSensitivity * 100f);
		SliderUIControl joyConMouseSensitivitySlider = JoyConMouseSensitivitySlider;
		joyConMouseSensitivitySlider.OnValueChanged = (Action<float>)Delegate.Combine(joyConMouseSensitivitySlider.OnValueChanged, (Action<float>)delegate(float value)
		{
			SettingsManager.Current.Input.JoyConMouseSensitivity = value * 0.01f;
			SettingsManager.SaveSettings();
		});
		InvertXAxisCarousel.SetCurrentValue(SettingsManager.Current.Input.InvertXAxis ? 1 : 0);
		InvertXAxisCarousel.SetDefaultValue(InputSettings.Defaults.InvertXAxis ? 1 : 0);
		CarouselUIControl invertXAxisCarousel = InvertXAxisCarousel;
		invertXAxisCarousel.OnValueChanged = (Action<int>)Delegate.Combine(invertXAxisCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			SettingsManager.Current.Input.InvertXAxis = index == 1;
			SettingsManager.SaveSettings();
		});
		InvertYAxisCarousel.SetCurrentValue(SettingsManager.Current.Input.InvertYAxis ? 1 : 0);
		InvertYAxisCarousel.SetDefaultValue(InputSettings.Defaults.InvertYAxis ? 1 : 0);
		CarouselUIControl invertYAxisCarousel = InvertYAxisCarousel;
		invertYAxisCarousel.OnValueChanged = (Action<int>)Delegate.Combine(invertYAxisCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			SettingsManager.Current.Input.InvertYAxis = index == 1;
			SettingsManager.SaveSettings();
		});
		AutoOpenChestsCarousel.SetCurrentValue(SettingsManager.Current.Input.AutoOpenChest ? 1 : 0);
		AutoOpenChestsCarousel.SetDefaultValue(InputSettings.Defaults.AutoOpenChest ? 1 : 0);
		CarouselUIControl autoOpenChestsCarousel = AutoOpenChestsCarousel;
		autoOpenChestsCarousel.OnValueChanged = (Action<int>)Delegate.Combine(autoOpenChestsCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			SettingsManager.Current.Input.AutoOpenChest = index == 1;
			SettingsManager.SaveSettings();
		});
		DoubleTapModeCarousel.SetCurrentValue((int)SettingsManager.Current.Input.DoubleTapMode);
		DoubleTapModeCarousel.SetDefaultValue((int)InputSettings.Defaults.DoubleTapMode);
		CarouselUIControl doubleTapModeCarousel = DoubleTapModeCarousel;
		doubleTapModeCarousel.OnValueChanged = (Action<int>)Delegate.Combine(doubleTapModeCarousel.OnValueChanged, (Action<int>)delegate(int index)
		{
			SettingsManager.Current.Input.DoubleTapMode = (DoubleTapMode)index;
			SettingsManager.SaveSettings();
		});
		TouchLayoutButton.Title.Visible = false;
		TouchLayoutButton.Button.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		ButtonUIControl touchLayoutButton = TouchLayoutButton;
		touchLayoutButton.OnButtonPressed = (Action)Delegate.Combine(touchLayoutButton.OnButtonPressed, new Action(OnOpenCustomLayoutButtonPressed));
		foreach (InputSettingsAction action in InputActions.CachedActionNames)
		{
			InputRemappingControl control = (InputRemappingControl)RemappingRowScene.Instantiate(PackedScene.GenEditState.Disabled);
			control.DisplayName = action.DisplayName;
			control.ActionName = action.ActionName;
			RemappingTable.AddChild(control, forceReadableName: false, InternalMode.Disabled);
		}
		if (!Game.IsRunningOnMobile)
		{
			TouchCameraSensitivitySlider.Visible = false;
			DoubleTapModeCarousel.Visible = false;
			TouchLayoutButton.Visible = false;
		}
		else
		{
			DefaultFocusControl = GamepadCameraSensitivitySlider;
			MouseSensitivitySlider.Visible = false;
		}
		if (Game.IsRunningOnConsole)
		{
			DefaultFocusControl = GamepadCameraSensitivitySlider;
			MouseSensitivitySlider.Visible = false;
		}
		bool showJoyConMouse = false;
		JoyConMousePanel.Visible = showJoyConMouse;
		VerticalCameraSensitivitySlider.Visible = true;
		StickDeadzoneSlider.Visible = true;
		Control stickPanel = GetNodeOrNull<Control>("ControllerStickPanel");
		if (stickPanel != null)
		{
			stickPanel.Visible = true;
		}
	}

	public override void OnUIUpdate(double delta)
	{
		base.OnUIUpdate(delta);
		MouseSensitivitySlider.OnUIUpdate(delta);
		GamepadCameraSensitivitySlider.OnUIUpdate(delta);
		VerticalCameraSensitivitySlider.OnUIUpdate(delta);
		StickDeadzoneSlider.OnUIUpdate(delta);
		TouchCameraSensitivitySlider.OnUIUpdate(delta);
		JoyConMouseCarousel.OnUIUpdate(delta);
		JoyConMouseSensitivitySlider.OnUIUpdate(delta);
		InvertXAxisCarousel.OnUIUpdate(delta);
		InvertYAxisCarousel.OnUIUpdate(delta);
		AutoOpenChestsCarousel.OnUIUpdate(delta);
		DoubleTapModeCarousel.OnUIUpdate(delta);
		TouchLayoutButton.OnUIUpdate(delta);
	}

	public override bool IsResetCategoryEnabled()
	{
		return !InputRemappingControl.IsListeningForInput;
	}

	public override void OnResetCategory()
	{
	}

	protected override void UpdateText()
	{
		MouseSensitivitySlider.Title.Text = Localization.MouseSensitivityText;
		GamepadCameraSensitivitySlider.Title.Text = Localization.GamepadCameraSensitivityText;
		VerticalCameraSensitivitySlider.Title.Text = Localization.VerticalCameraSensitivityText;
		StickDeadzoneSlider.Title.Text = Localization.StickDeadzoneText;
		TouchCameraSensitivitySlider.Title.Text = Localization.TouchCameraSensitivityText;
		JoyConMouseCarousel.Title.Text = Localization.JoyConMouseText;
		JoyConMouseCarousel.SetValues(new Array<string>
		{
			Localization.OffText,
			Localization.JoyConMouseRightText,
			Localization.JoyConMouseLeftText
		});
		JoyConMouseSensitivitySlider.Title.Text = Localization.JoyConMouseSensitivityText;
		InvertXAxisCarousel.Title.Text = Localization.InvertXAxisText;
		InvertXAxisCarousel.SetValues(new Array<string>
		{
			Localization.OffText,
			Localization.OnText
		});
		InvertYAxisCarousel.Title.Text = Localization.InvertYAxisText;
		InvertYAxisCarousel.SetValues(new Array<string>
		{
			Localization.OffText,
			Localization.OnText
		});
		AutoOpenChestsCarousel.Title.Text = Localization.AutoOpenChestsText;
		AutoOpenChestsCarousel.SetValues(new Array<string>
		{
			Localization.OffText,
			Localization.OnText
		});
		DoubleTapModeCarousel.Title.Text = Localization.DoubleTapModeText;
		DoubleTapModeCarousel.SetValues(new Array<string>
		{
			Localization.NoneText,
			Localization.DoubleTapSprintModeText,
			Localization.DoubleTapJumpModeText,
			Localization.DoubleTapFlareModeText
		});
		TouchLayoutButton.Button.Text = Localization.CustomLayoutText;
	}

	private void OnOpenCustomLayoutButtonPressed()
	{
		TouchLayoutEditor.Open(this);
	}
}
