using System.Runtime.CompilerServices;
using Godot;

public partial class PlayerEmoteUIController : Control, ILifecycleHandler
{
	public static PlayerEmoteUIController Instance;

	[Export(PropertyHint.None, "")]
	public EmoteButton[] EmoteButtons;

	[Export(PropertyHint.None, "")]
	public float MaxDistance;

	[Export(PropertyHint.None, "")]
	public float MinDistance;

	private readonly TaskQueue _tasks = new TaskQueue();

	private bool _isActive;

	private EmoteButton _lastHoveredButton;

	private Vector2 _touchPosition;

	private bool _hasTouchPosition;

	private int _selectionTouch = -1;
	private static bool IsMobile => OS.GetName() == "iOS" || OS.GetName() == "Android";

	public void OnReady()
	{
		Instance = this;
	}

	public override void _Input(InputEvent @event)
	{
		base._Input(@event);
		if (!IsMobile && @event is InputEventMouseButton && _isActive)
		{
			HideEmoteView();
			return;
		}
		if (!_isActive)
		{
			return;
		}
		if (@event is InputEventScreenDrag drag && drag.Index == _selectionTouch)
		{
			_touchPosition = drag.Position;
			_hasTouchPosition = true;
			SetLastHoveredButton(GetEmoteButtonAtPosition(_touchPosition));
		}
		else if (@event is InputEventScreenTouch touch && touch.Pressed && _selectionTouch == -1)
		{
			_selectionTouch = touch.Index;
			_touchPosition = touch.Position;
			_hasTouchPosition = true;
			SetLastHoveredButton(GetEmoteButtonAtPosition(_touchPosition));
		}
		else if (@event is InputEventScreenTouch released && !released.Pressed && released.Index == _selectionTouch)
		{
			_touchPosition = released.Position;
			_hasTouchPosition = true;
			SetLastHoveredButton(GetEmoteButtonAtPosition(_touchPosition));
			HideEmoteView();
		}
	}

	public override void _Process(double delta)
	{
		if (Input.IsActionJustPressed(InputActions.Emote) && !InputManager.IsCursorVisible && !InputHelper.IsTrailerCameraActive() && Player.LocalPlayer.IsValid() && !Player.LocalPlayer.PlayerUnconsciousComponent.IsUnconscious)
		{
			_isActive = true;
			_hasTouchPosition = false;
			_selectionTouch = -1;
			SetLastHoveredButton(null);
			_tasks.Clear();
			base.Visible = true;
			_tasks.Add(CommonTasks.FadeIn(this, 0.25));
			InputManager.Instance.RequestShowCursor(this);
		}
		if (Input.IsActionJustPressed(InputActions.UiAccept) && _isActive)
		{
			HideEmoteView();
		}
		if (!IsMobile && Input.IsActionJustReleased(InputActions.Emote) && _isActive)
		{
			HideEmoteView();
		}
		if (_isActive)
		{
			SetLastHoveredButton(_hasTouchPosition ? GetEmoteButtonAtPosition(_touchPosition) : (IsMobile ? null : GetEmoteButtonAtMousePosition()));
		}
	}

	private void SetLastHoveredButton(EmoteButton button)
	{
		if (_lastHoveredButton != button)
		{
			if (_lastHoveredButton.IsValid())
			{
				_lastHoveredButton.SetHovered(hovered: false);
			}
			_lastHoveredButton = button;
			if (_lastHoveredButton.IsValid())
			{
				_lastHoveredButton.SetHovered(hovered: true);
			}
		}
	}

	public void HideEmoteView()
	{
		_isActive = false;
		bool playingEmote = false;
		if (_lastHoveredButton.IsValid())
		{
			_lastHoveredButton.TriggerPressed();
			playingEmote = true;
		}
		if (!playingEmote && Player.LocalPlayer.IsValid() && Player.LocalPlayer.PlayerEmoteComponent.IsValid())
		{
			Player.LocalPlayer.PlayerEmoteComponent.PlayEmote(AnimationStateEmoteType.None);
		}
		_tasks.Clear();
		_tasks.Add(CommonTasks.FadeOut(this, 0.25));
		_tasks.Add(CommonTasks.Execute(delegate
		{
			base.Visible = false;
		}));
		InputManager.Instance.ReleaseShowCursor(this);
		SetLastHoveredButton(null);
	}

	public EmoteButton GetEmoteButtonAtMousePosition()
	{
		return GetEmoteButtonAtPosition(GetGlobalMousePosition());
	}

	private EmoteButton GetEmoteButtonAtPosition(Vector2 globalPosition)
	{
		Vector2 localMousePosition = GetGlobalTransformWithCanvas().AffineInverse() * globalPosition;
		Vector2 center = base.Size / 2f;
		Vector2 diff = localMousePosition - center;
		if (!IsMobile && InputManager.LastInputType == InputType.Gamepad)
		{
			diff = InputHelper.GetMovementStickScreen();
			if (diff.Length() < 0.5f)
			{
				return null;
			}
		}
		else if (diff.Length() > MaxDistance || diff.Length() < MinDistance)
		{
			return null;
		}
		if (EmoteButtons == null || EmoteButtons.Length == 0)
		{
			return null;
		}
		int index = (int)((Mathf.RadToDeg(Mathf.Atan2(diff.Y, diff.X)) + 112.5f + 360f) % 360f / 45f);
		index = Mathf.Clamp(index, 0, EmoteButtons.Length - 1);
		return EmoteButtons[index];
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
