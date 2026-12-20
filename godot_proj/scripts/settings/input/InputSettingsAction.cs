using Godot;

public class InputSettingsAction
{
	public StringName ActionName { get; private set; }

	public StringName DisplayName { get; private set; }

	public InputSettingsAction(StringName actionName)
	{
		ActionName = actionName;
		DisplayName = actionName;
	}

	public InputSettingsAction(StringName actionName, StringName displayName)
	{
		ActionName = actionName;
		DisplayName = displayName;
	}
}
