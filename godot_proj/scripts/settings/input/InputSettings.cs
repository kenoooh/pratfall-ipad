using System.Collections.Generic;
using Godot;

public class InputSettings
{
	private static readonly InputSettings _defaults = new InputSettings();

	private static readonly StringName[] StickActions = new StringName[8]
	{
		global::InputActions.MoveLeft,
		global::InputActions.MoveRight,
		global::InputActions.MoveForward,
		global::InputActions.MoveBackward,
		global::InputActions.LookLeft,
		global::InputActions.LookRight,
		global::InputActions.LookUp,
		global::InputActions.LookDown
	};

	public static InputSettings Defaults => _defaults;

	public List<InputSettingsKeyRemapping> InputActions { get; set; } = new List<InputSettingsKeyRemapping>();

	[Export(PropertyHint.None, "")]
	public float MouseSensitivity { get; set; } = 1f;

	[Export(PropertyHint.None, "")]
	public float GamepadCameraSensitivity { get; set; } = 1f;

	[Export(PropertyHint.None, "")]
	public float VerticalCameraSensitivity { get; set; } = 1f;

	[Export(PropertyHint.None, "")]
	public CameraResponseCurve CameraResponse { get; set; } = CameraResponseCurve.Exponential;

	[Export(PropertyHint.None, "")]
	public bool CameraAcceleration { get; set; } = true;

	[Export(PropertyHint.None, "")]
	public float StickDeadzone { get; set; } = 0.15f;

	[Export(PropertyHint.None, "")]
	public float TouchCameraSensitivity { get; set; } = 1f;

	[Export(PropertyHint.None, "")]
	public bool InvertXAxis { get; set; }

	[Export(PropertyHint.None, "")]
	public bool InvertYAxis { get; set; }

	[Export(PropertyHint.None, "")]
	public bool AutoOpenChest { get; set; }

	[Export(PropertyHint.None, "")]
	public DoubleTapMode DoubleTapMode { get; set; } = DoubleTapMode.Jump;

	[Export(PropertyHint.None, "")]
	public string TouchLayout { get; set; } = "";

	[Export(PropertyHint.None, "")]
	public JoyConMouseMode JoyConMouse { get; set; }

	[Export(PropertyHint.None, "")]
	public float JoyConMouseSensitivity { get; set; } = 1f;

	public void Apply(bool isInitialApply = false)
	{
		InputMap.LoadFromProjectSettings();
		foreach (InputSettingsKeyRemapping remapping in InputActions)
		{
			if (remapping.HasKeyOverride)
			{
				InputSettingsHelper.RemoveInputActionEvents(remapping.ActionName, (InputEvent e) => e.IsKeyboardEvent());
				if (remapping.Key != null)
				{
					InputMap.ActionAddEvent(new StringName(remapping.ActionName), remapping.Key.GetInputEvent());
				}
			}
			if (remapping.HasGamepadButtonOverride)
			{
				InputSettingsHelper.RemoveInputActionEvents(remapping.ActionName, (InputEvent e) => e.IsGamepadEvent());
				if (remapping.GamepadButton != null)
				{
					InputMap.ActionAddEvent(new StringName(remapping.ActionName), remapping.GamepadButton.GetInputEvent());
				}
			}
		}
		ApplyStickDeadzone();
	}

	public void ApplyStickDeadzone()
	{
		StringName[] stickActions = StickActions;
		foreach (StringName action in stickActions)
		{
			if (InputMap.HasAction(action))
			{
				InputMap.ActionSetDeadzone(action, StickDeadzone);
			}
		}
	}

	public void SetRemapping(string actionName, InputType inputType, InputEvent inputEvent)
	{
		InputSettingsKeyRemapping target = null;
		foreach (InputSettingsKeyRemapping remapping in InputActions)
		{
			if (remapping.ActionName == actionName)
			{
				target = remapping;
				break;
			}
		}
		if (target == null)
		{
			target = new InputSettingsKeyRemapping
			{
				ActionName = actionName
			};
			InputActions.Add(target);
		}
		switch (inputType)
		{
		case InputType.KeyboardAndMouse:
			target.HasKeyOverride = true;
			target.Key = ((inputEvent != null) ? new InputSettingsKeyRemapping_Key(inputEvent) : null);
			break;
		case InputType.Gamepad:
			target.HasGamepadButtonOverride = true;
			target.GamepadButton = ((inputEvent != null) ? new InputSettingsKeyRemapping_JoypadButton(inputEvent) : null);
			break;
		}
		SettingsManager.SaveSettings();
		Apply();
	}

	public void ResetRemapping(string actionName, InputType inputType)
	{
		foreach (InputSettingsKeyRemapping remapping in InputActions)
		{
			if (remapping.ActionName == actionName)
			{
				switch (inputType)
				{
				case InputType.KeyboardAndMouse:
					remapping.HasKeyOverride = false;
					remapping.Key = null;
					break;
				case InputType.Gamepad:
					remapping.HasGamepadButtonOverride = false;
					remapping.GamepadButton = null;
					break;
				}
				if (!remapping.HasKeyOverride && !remapping.HasGamepadButtonOverride)
				{
					InputActions.Remove(remapping);
				}
				break;
			}
		}
		SettingsManager.SaveSettings();
		Apply();
	}
}
