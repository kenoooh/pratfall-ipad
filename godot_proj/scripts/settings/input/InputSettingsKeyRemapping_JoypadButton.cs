using Godot;

public class InputSettingsKeyRemapping_JoypadButton
{
	[Export(PropertyHint.None, "")]
	public JoyButton ButtonIndex { get; set; } = JoyButton.Invalid;

	[Export(PropertyHint.None, "")]
	public JoyAxis Axis { get; set; } = JoyAxis.Invalid;

	public InputSettingsKeyRemapping_JoypadButton()
	{
	}

	public InputSettingsKeyRemapping_JoypadButton(InputEvent e)
	{
		if (e is InputEventJoypadButton btn)
		{
			ButtonIndex = btn.ButtonIndex;
		}
		if (e is InputEventJoypadMotion mtn)
		{
			Axis = mtn.Axis;
		}
	}

	public InputEvent GetInputEvent()
	{
		if (Axis != JoyAxis.Invalid)
		{
			return new InputEventJoypadMotion
			{
				Axis = Axis
			};
		}
		return new InputEventJoypadButton
		{
			ButtonIndex = ButtonIndex
		};
	}
}
