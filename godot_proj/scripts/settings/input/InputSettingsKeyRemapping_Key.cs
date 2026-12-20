using Godot;

public class InputSettingsKeyRemapping_Key
{
	[Export(PropertyHint.None, "")]
	public MouseButton MouseButton { get; set; }

	[Export(PropertyHint.None, "")]
	public MouseButtonMask MouseButtonMask { get; set; } = MouseButtonMask.Left;

	[Export(PropertyHint.None, "")]
	public Key Keycode { get; set; }

	[Export(PropertyHint.None, "")]
	public Key PhysicalKeycode { get; set; }

	[Export(PropertyHint.None, "")]
	public Key KeyLabel { get; set; }

	[Export(PropertyHint.None, "")]
	public long Unicode { get; set; }

	[Export(PropertyHint.None, "")]
	public KeyLocation Location { get; set; }

	[Export(PropertyHint.None, "")]
	public bool CommandOrControlAutoremap { get; set; }

	[Export(PropertyHint.None, "")]
	public bool AltPressed { get; set; }

	[Export(PropertyHint.None, "")]
	public bool ShiftPressed { get; set; }

	[Export(PropertyHint.None, "")]
	public bool CtrlPressed { get; set; }

	[Export(PropertyHint.None, "")]
	public bool MetaPressed { get; set; }

	public InputSettingsKeyRemapping_Key()
	{
	}

	public InputSettingsKeyRemapping_Key(InputEvent e)
	{
		if (e is InputEventKey key)
		{
			Keycode = key.Keycode;
			PhysicalKeycode = key.PhysicalKeycode;
			KeyLabel = key.KeyLabel;
			Unicode = key.Unicode;
			Location = key.Location;
			CommandOrControlAutoremap = key.CommandOrControlAutoremap;
			AltPressed = key.AltPressed;
			ShiftPressed = key.ShiftPressed;
			CtrlPressed = key.CtrlPressed;
			MetaPressed = key.MetaPressed;
		}
		if (e is InputEventMouseButton btn)
		{
			MouseButton = btn.ButtonIndex;
			MouseButtonMask = btn.ButtonMask;
			CommandOrControlAutoremap = btn.CommandOrControlAutoremap;
			AltPressed = btn.AltPressed;
			ShiftPressed = btn.ShiftPressed;
			CtrlPressed = btn.CtrlPressed;
			MetaPressed = btn.MetaPressed;
		}
	}

	public InputEvent GetInputEvent()
	{
		if (MouseButton != MouseButton.None)
		{
			return new InputEventMouseButton
			{
				ButtonIndex = MouseButton,
				AltPressed = AltPressed,
				ButtonMask = MouseButtonMask,
				CommandOrControlAutoremap = CommandOrControlAutoremap,
				ShiftPressed = ShiftPressed,
				CtrlPressed = CtrlPressed,
				MetaPressed = MetaPressed
			};
		}
		return new InputEventKey
		{
			Keycode = Keycode,
			PhysicalKeycode = PhysicalKeycode,
			KeyLabel = KeyLabel,
			Unicode = Unicode,
			Location = Location,
			CommandOrControlAutoremap = CommandOrControlAutoremap,
			AltPressed = AltPressed,
			ShiftPressed = ShiftPressed,
			CtrlPressed = CtrlPressed,
			MetaPressed = MetaPressed
		};
	}
}
