using Godot;

public class InputSettingsKeyRemapping
{
	[Export(PropertyHint.None, "")]
	public string ActionName { get; set; } = string.Empty;

	[Export(PropertyHint.None, "")]
	public InputSettingsKeyRemapping_Key Key { get; set; }

	[Export(PropertyHint.None, "")]
	public bool HasKeyOverride { get; set; }

	[Export(PropertyHint.None, "")]
	public InputSettingsKeyRemapping_JoypadButton GamepadButton { get; set; }

	[Export(PropertyHint.None, "")]
	public bool HasGamepadButtonOverride { get; set; }
}
