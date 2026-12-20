using System;
using System.Collections.Generic;
using Godot;
using Godot.Collections;

public static class InputSettingsHelper
{
	public static List<string> GetActionsWithEvent(InputEvent iEvent, InputType inputType)
	{
		List<string> duplicates = new List<string>();
		foreach (InputSettingsAction action in InputActions.CachedActionNames)
		{
			foreach (InputEvent eventItem in InputMap.ActionGetEvents(action.ActionName))
			{
				if ((inputType != InputType.KeyboardAndMouse || eventItem.IsKeyboardEvent()) && (inputType != InputType.Gamepad || eventItem.IsGamepadEvent()) && iEvent.IsEqualsToEvent(eventItem))
				{
					duplicates.Add(action.ActionName);
				}
			}
		}
		return duplicates;
	}

	public static void RemoveInputActionEvents(string action, Func<InputEvent, bool> predicate)
	{
		StringName actionName = new StringName(action);
		Array<InputEvent> events = InputMap.ActionGetEvents(actionName);
		for (int i = 0; i < events.Count; i++)
		{
			if (predicate(events[i]))
			{
				InputMap.ActionEraseEvent(actionName, events[i]);
			}
		}
	}

	public static bool GetCurrentEventFor(string action, InputType inputType, out InputEvent iEvent, out bool isCustom)
	{
		isCustom = false;
		foreach (InputSettingsKeyRemapping inputSettingsKeyRemapping in SettingsManager.Current.Input.InputActions)
		{
			if (inputSettingsKeyRemapping.ActionName == action)
			{
				if (inputSettingsKeyRemapping.HasKeyOverride && inputType == InputType.KeyboardAndMouse)
				{
					isCustom = true;
				}
				if (inputSettingsKeyRemapping.HasGamepadButtonOverride && inputType == InputType.Gamepad)
				{
					isCustom = true;
				}
			}
		}
		foreach (InputEvent inputEvent in InputMap.ActionGetEvents(new StringName(action)))
		{
			if (inputType == InputType.KeyboardAndMouse && inputEvent.IsKeyboardEvent())
			{
				iEvent = inputEvent;
				return true;
			}
			if (inputType == InputType.Gamepad && inputEvent.IsGamepadEvent())
			{
				iEvent = inputEvent;
				return true;
			}
		}
		iEvent = null;
		return false;
	}

	public static string ToDisplayString(this InputEvent inputEvent)
	{
		if (inputEvent == null)
		{
			return "None";
		}
		string text = inputEvent.AsText();
		if (text.Contains('('))
		{
			text = text.Substring(0, text.IndexOf('(', StringComparison.InvariantCulture));
		}
		return text;
	}

	public static bool IsKeyboardEvent(this InputEvent inputEvent)
	{
		if (!(inputEvent is InputEventKey))
		{
			return inputEvent is InputEventMouseButton;
		}
		return true;
	}

	public static bool IsGamepadEvent(this InputEvent inputEvent)
	{
		if (!(inputEvent is InputEventJoypadButton))
		{
			return inputEvent is InputEventJoypadMotion;
		}
		return true;
	}
}
