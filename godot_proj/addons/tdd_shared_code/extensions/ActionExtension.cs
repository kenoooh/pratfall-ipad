using System;
using Godot;

public static class ActionExtension
{
	public static bool IsValid(this Action action)
	{
		object target = action.Target;
		if (target is GodotObject godotObject)
		{
			return godotObject.IsValid();
		}
		return target != null;
	}
}
