using System;
using Godot;

[GlobalClass]
public partial class TouchCameraLook : Node
{
	private const float PixelsPerSecondAtFullOutput = 500f;

	[Export(PropertyHint.None, "")]
	public bool IsEnabled = true;

	[Export(PropertyHint.None, "")]
	public float TouchSensitivity = 2f;

	[Export(PropertyHint.None, "")]
	public float ActivationZoneFraction = 0.5f;

	[Export(PropertyHint.None, "")]
	public float SmoothingSpeed = 20f;

	[Export(PropertyHint.None, "")]
	public float DoubleTapMaxInterval = 0.3f;

	[Export(PropertyHint.None, "")]
	public float DoubleTapMaxDistance = 60f;

	[Export(PropertyHint.None, "")]
	public float TapMaxDuration = 0.2f;

	[Export(PropertyHint.None, "")]
	public float TapMaxMovement = 24f;

	public Action OnDoubleTapped;

	private Vector2 _rawDelta = Vector2.Zero;

	private Vector2 _output = Vector2.Zero;

	private int _touchIndex = -1;

	private bool _mouseDragging;

	private ulong _pressTimeMsec;

	private Vector2 _pressPosition;

	private ulong _lastTapTimeMsec;

	private Vector2 _lastTapPosition;

	public Vector2 Output => _output;

	public override void _Input(InputEvent inputEvent)
	{
		if (!IsEnabled)
		{
			return;
		}
		if (!(inputEvent is InputEventScreenTouch touch))
		{
			if (inputEvent is InputEventScreenDrag drag && drag.Index == _touchIndex)
			{
			_rawDelta += drag.Relative;
			}
		}
		else
		{
			HandleTouch(touch);
		}
	}

	public override void _Process(double delta)
	{
		if (IsEnabled)
		{
			float frameDelta = Mathf.Max((float)delta, 1f / 240f);
			float weight = 1f - Mathf.Exp((0f - SmoothingSpeed) * frameDelta);
			Vector2 target = (_rawDelta * TouchSensitivity / (PixelsPerSecondAtFullOutput * frameDelta)).LimitLength();
			_output = _output.Lerp(target, weight);
			_rawDelta = Vector2.Zero;
		}
	}

	public void ClearOutput()
	{
		_touchIndex = -1;
		_output = Vector2.Zero;
		_rawDelta = Vector2.Zero;
		_lastTapTimeMsec = 0uL;
	}

	private void HandleTouch(InputEventScreenTouch touch)
	{
		if (touch.Pressed)
		{
			if (_touchIndex == -1 && TouchControlsController.IsAcceptingInput && IsInActivationZone(touch.Position) && IsLookTouch(touch.Position))
			{
				_touchIndex = touch.Index;
				_pressTimeMsec = Time.GetTicksMsec();
				_pressPosition = touch.Position;
			}
		}
		else if (touch.Index == _touchIndex)
		{
			_touchIndex = -1;
			if (!touch.Canceled)
			{
				EvaluateTap(touch.Position);
			}
		}
	}

	private void EvaluateTap(Vector2 releasePosition)
	{
		ulong now = Time.GetTicksMsec();
		float num = (float)(now - _pressTimeMsec) / 1000f;
		float movement = (releasePosition - _pressPosition).Length();
		if (!(num <= TapMaxDuration) || !(movement <= TapMaxMovement))
		{
			_lastTapTimeMsec = 0uL;
			return;
		}
		float sinceLastTapSec = (float)(now - _lastTapTimeMsec) / 1000f;
		float distanceFromLastTap = (releasePosition - _lastTapPosition).Length();
		if (_lastTapTimeMsec != 0L && sinceLastTapSec <= DoubleTapMaxInterval && distanceFromLastTap <= DoubleTapMaxDistance)
		{
			OnDoubleTapped?.Invoke();
			_lastTapTimeMsec = 0uL;
		}
		else
		{
			_lastTapTimeMsec = now;
			_lastTapPosition = releasePosition;
		}
	}

	private bool IsLookTouch(Vector2 screenPosition)
	{
		TouchControlsController controller = TouchControlsController.Instance;
		if (!controller.IsValid())
		{
			return true;
		}
		if (controller.MovementJoystick.IsValid() && controller.MovementJoystick.IsVisibleInTree() && controller.MovementJoystick.IsInActivationZone(screenPosition))
		{
			return false;
		}
		TouchControl[] allControls = controller.AllControls;
		foreach (TouchControl control in allControls)
		{
			if (control.IsValid() && control.IsVisibleInTree() && control.GetGlobalRect().HasPoint(screenPosition))
			{
				return false;
			}
		}
		return true;
	}

	private bool IsInActivationZone(Vector2 screenPosition)
	{
		float minX = GetViewport().GetVisibleRect().Size.X * (1f - ActivationZoneFraction);
		return screenPosition.X >= minX;
	}
}
