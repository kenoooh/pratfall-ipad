using Godot;

public static class InputSourceButtonMappingHelper
{
	public static bool IsEqualsToEvent(this InputEvent inputEvent, InputEvent other)
	{
		if (inputEvent == null && other == null)
		{
			return true;
		}
		if (inputEvent == null || other == null)
		{
			return false;
		}
		if (inputEvent is InputEventKey keyEvent && other is InputEventKey otherKeyEvent)
		{
			if (keyEvent.Keycode == otherKeyEvent.Keycode || keyEvent.PhysicalKeycode == otherKeyEvent.PhysicalKeycode)
			{
				return keyEvent.GetModifiersMask() == otherKeyEvent.GetModifiersMask();
			}
			return false;
		}
		if (inputEvent is InputEventMouseButton button1 && other is InputEventMouseButton button2)
		{
			return button1.ButtonIndex == button2.ButtonIndex;
		}
		if (inputEvent is InputEventJoypadButton joypadButtonEvent && other is InputEventJoypadButton otherJoypadButtonEvent)
		{
			return joypadButtonEvent.ButtonIndex == otherJoypadButtonEvent.ButtonIndex;
		}
		if (inputEvent is InputEventJoypadMotion joypadMotion && other is InputEventJoypadMotion otherJoypadMotion)
		{
			bool ignoreAxisValue = joypadMotion.Axis == JoyAxis.TriggerLeft || joypadMotion.Axis == JoyAxis.TriggerRight;
			if (joypadMotion.Axis == otherJoypadMotion.Axis)
			{
				if (!ignoreAxisValue)
				{
					return Mathf.Sign(joypadMotion.AxisValue) == Mathf.Sign(otherJoypadMotion.AxisValue);
				}
				return true;
			}
			return false;
		}
		return false;
	}
}
