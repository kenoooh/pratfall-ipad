using System;
using Godot;
using Godot.Collections;

[GlobalClass]
public partial class ButtonPromptStaticControl : Control
{
	[Export(PropertyHint.None, "")]
	public StringName ActionName;

	[Export(PropertyHint.None, "")]
	public InputType InputType;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public TextureRect Icon;

	[Export(PropertyHint.None, "")]
	public Panel IconBackground;

	[Export(PropertyHint.None, "")]
	public Label Text;

	public override void _EnterTree()
	{
		base._EnterTree();
		InputManager.OnLastInputSourceChanged = (Action<InputSource>)Delegate.Combine(InputManager.OnLastInputSourceChanged, new Action<InputSource>(OnLastInputSourceChanged));
		SettingsManager.OnSettingsSaved = (Action)Delegate.Combine(SettingsManager.OnSettingsSaved, new Action(OnSettingsChanged));
		UpdateUI();
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		InputManager.OnLastInputSourceChanged = (Action<InputSource>)Delegate.Remove(InputManager.OnLastInputSourceChanged, new Action<InputSource>(OnLastInputSourceChanged));
		SettingsManager.OnSettingsSaved = (Action)Delegate.Remove(SettingsManager.OnSettingsSaved, new Action(OnSettingsChanged));
	}

	private void OnLastInputSourceChanged(InputSource inputSource)
	{
		UpdateUI();
	}

	private void OnSettingsChanged()
	{
		UpdateUI();
	}

	public void UpdateWithActionName(StringName actionName)
	{
		ActionName = actionName;
		UpdateUI();
	}

	private void UpdateUI()
	{
		base.Visible = false;
		Array<InputEvent> events = InputMap.ActionGetEvents(ActionName);
		InputSource inputSource = ((InputType == InputType.KeyboardAndMouse) ? InputSource.Keyboard : InputManager.LastInputSource);
		if (InputType == InputType.Gamepad && !InputManager.IsInputSourceGamepad(inputSource))
		{
			inputSource = InputManager.FallbackGamepadInputSource;
		}
		InputSourceButtonMapping inputMapping = InputButtonMappingManager.Instance.InputSourceButtonMappings[inputSource];
		foreach (InputEvent inputEvent in events)
		{
			InputSourceButtonMappingEntry mapping = inputMapping.GetForInputEvent(inputEvent);
			if (mapping != null)
			{
				base.Visible = true;
				Icon.Visible = mapping.Icon != null;
				Icon.Texture = mapping.Icon;
				Text.Text = ((mapping.Icon == null) ? inputEvent.AsText() : string.Empty);
				Text.Visible = mapping.Icon == null;
				return;
			}
		}
		if (InputType != InputType.KeyboardAndMouse)
		{
			return;
		}
		foreach (InputEvent item in events)
		{
			if (item is InputEventKey keyEvent)
			{
				base.Visible = true;
				Icon.Visible = false;
				Text.Text = OS.GetKeycodeString((keyEvent.KeyLabel != Key.None) ? keyEvent.KeyLabel : ((keyEvent.PhysicalKeycode != Key.None) ? keyEvent.PhysicalKeycode : keyEvent.Keycode));
				Text.Visible = true;
				break;
			}
		}
	}
}
