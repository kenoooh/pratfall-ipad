using Godot;

public static class TouchScrollHelper
{
	public static void EnableDragScroll(Node root)
	{
		if (!Game.IsRunningOnMobile || !root.IsValid())
		{
			return;
		}
		foreach (Node item in root.FindChildren("*", "ScrollContainer", recursive: true, owned: false))
		{
			if (item is ScrollContainer scroll)
			{
				PassThrough(scroll);
				scroll.FollowFocus = InputManager.LastInputType == InputType.Gamepad;
			}
		}
	}

	private static void PassThrough(Node node)
	{
		foreach (Node child in node.GetChildren())
		{
			Control control = child as Control;
			bool flag = control != null && control.MouseFilter == Control.MouseFilterEnum.Stop;
			if (flag)
			{
				bool flag2 = ((control is BaseButton || control is Range || control is LineEdit || control is TextEdit || control is ScrollContainer) ? true : false);
				flag = !flag2;
			}
			if (flag)
			{
				control.MouseFilter = Control.MouseFilterEnum.Pass;
			}
			PassThrough(child);
		}
	}
}
