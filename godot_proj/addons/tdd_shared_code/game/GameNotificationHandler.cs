using Godot;

public partial class GameNotificationHandler : Node
{
	public static bool IsEnabled = true;

	public override void _Ready()
	{
		base._Ready();
		GetTree().AutoAcceptQuit = false;
	}

	public override void _Notification(int what)
	{
		base._Notification(what);
		if ((long)what == 1006 && IsEnabled)
		{
			Game.Quit();
		}
	}
}
