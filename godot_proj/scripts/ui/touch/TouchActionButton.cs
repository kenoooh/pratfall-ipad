using Godot;

[GlobalClass]
public partial class TouchActionButton : TouchButton
{
	private const double MinPressSeconds = 0.15;

	[Export(PropertyHint.None, "")]
	public StringName Action;

	public bool IsCustomLayoutButton { get; set; }

	private ulong _pressTicks;

	public void SetCustomAction(StringName action)
	{
		Action = action;
		Title = action.ToString();
		if (TitleLabel.IsValid())
		{
			TitleLabel.Text = Title;
		}
	}

	protected override void OnPressedChanged(bool isPressed)
	{
		if (Action == null || Action.IsEmpty)
		{
			return;
		}
		if (isPressed)
		{
			_pressTicks = Time.GetTicksMsec();
			SendAction(Action, isPressed: true);
			return;
		}
		double heldSeconds = (double)(Time.GetTicksMsec() - _pressTicks) / 1000.0;
		if (heldSeconds >= MinPressSeconds || !IsInsideTree())
		{
			SendAction(Action, isPressed: false);
			return;
		}
		GetTree().CreateTimer(MinPressSeconds - heldSeconds, processAlways: true, processInPhysics: false, ignoreTimeScale: true).Timeout += delegate
		{
			SendAction(Action, isPressed: false);
		};
	}

	public static void Tap(SceneTree tree, StringName action)
	{
		SendAction(action, isPressed: true);
		tree.CreateTimer(MinPressSeconds, processAlways: true, processInPhysics: false, ignoreTimeScale: true).Timeout += delegate
		{
			SendAction(action, isPressed: false);
		};
	}

	private static void SendAction(StringName action, bool isPressed)
	{
		InputEventAction actionEvent = new InputEventAction
		{
			Action = action,
			Pressed = isPressed,
			Strength = (isPressed ? 1f : 0f)
		};
		Callable.From(delegate
		{
			Input.ParseInputEvent(actionEvent);
		}).CallDeferred();
	}
}
