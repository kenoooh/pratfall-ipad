using Godot;

[GlobalClass]
public partial class TouchJoystick : Control
{
	private static readonly NodePath GlobalPositionPath = new NodePath("global_position");

	[Export(PropertyHint.None, "")]
	public float ClampRadius = 120f;

	[Export(PropertyHint.None, "")]
	public float DeadZone = 0.15f;

	[Export(PropertyHint.None, "")]
	public bool FloatingBase = true;

	[Export(PropertyHint.None, "")]
	public float ActivationZoneHorizontalFraction = 0.5f;

	[Export(PropertyHint.None, "")]
	public float ActivationZoneVerticalFraction = 0.5f;

	[Export(PropertyHint.None, "")]
	public float SnapBackDuration = 0.12f;

	[Export(PropertyHint.None, "")]
	private Control _base;

	[Export(PropertyHint.None, "")]
	private Control _knob;

	private int _touchIndex = -1;

	private Vector2 _center;

	private Vector2 _originalCenter;

	private Vector2 _output = Vector2.Zero;

	private Tween _snapTween;

	public Vector2 Output => _output;

	public bool IsPressed => _touchIndex != -1;

	public override void _Ready()
	{
		RefreshOrigin();
		GetViewport().SizeChanged += OnViewportSizeChanged;
		SetKnobOffset(Vector2.Zero);
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		if (GetViewport() != null)
		{
			GetViewport().SizeChanged -= OnViewportSizeChanged;
		}
	}

	private void OnViewportSizeChanged()
	{
		Callable.From(delegate
		{
			if (this.IsValid())
			{
				RefreshOrigin();
			}
		}).CallDeferred();
	}

	public void RefreshOrigin()
	{
		if (!_base.IsValid())
		{
			return;
		}
		_originalCenter = _base.GlobalPosition + _base.Size / 2f;
		if (_touchIndex == -1)
		{
			_center = _originalCenter;
			SetKnobOffset(Vector2.Zero);
		}
	}

	public override void _Input(InputEvent inputEvent)
	{
		if (!(inputEvent is InputEventScreenTouch touch))
		{
			if (inputEvent is InputEventScreenDrag drag && drag.Index == _touchIndex)
			{
				UpdateFromPosition(drag.Position);
				GetViewport().SetInputAsHandled();
			}
		}
		else
		{
			HandleTouch(touch);
		}
	}

	private void HandleTouch(InputEventScreenTouch touch)
	{
		if (touch.Pressed && !touch.Canceled)
		{
			if (_touchIndex == -1 && TouchControlsController.IsAcceptingInput && IsVisibleInTree() && IsInActivationZone(touch.Position))
			{
				_touchIndex = touch.Index;
				_snapTween?.Kill();
				if (FloatingBase)
				{
					Rect2 safeRect = TouchControl.GetViewportSafeRect(this);
					float pad = Mathf.Max(ClampRadius, _base.Size.X * 0.5f);
					_center = new Vector2(
						Mathf.Clamp(touch.Position.X, safeRect.Position.X + pad, Mathf.Max(safeRect.Position.X + pad, safeRect.End.X - pad)),
						Mathf.Clamp(touch.Position.Y, safeRect.Position.Y + pad, Mathf.Max(safeRect.Position.Y + pad, safeRect.End.Y - pad))
					);
					_base.GlobalPosition = _center - _base.Size / 2f;
				}
				UpdateFromPosition(touch.Position);
				GetViewport().SetInputAsHandled();
			}
		}
		else if (touch.Index == _touchIndex)
		{
			ReleaseTouch();
			GetViewport().SetInputAsHandled();
		}
	}

	public void ReleaseTouch()
	{
		if (_touchIndex != -1)
		{
			_touchIndex = -1;
			_output = Vector2.Zero;
			if (FloatingBase)
			{
				SnapBackToOrigin();
			}
			else
			{
				SetKnobOffset(Vector2.Zero);
			}
		}
	}

	public bool IsInActivationZone(Vector2 screenPosition)
	{
		Vector2 size = GetViewportRect().Size;
		float maxX = size.X * ActivationZoneHorizontalFraction;
		float minY = size.Y * (1f - ActivationZoneVerticalFraction);
		if (screenPosition.X <= maxX)
		{
			return screenPosition.Y >= minY;
		}
		return false;
	}

	private void SnapBackToOrigin()
	{
		_center = _originalCenter;
		_snapTween?.Kill();
		_snapTween = CreateTween();
		_snapTween.SetParallel();
		_snapTween.TweenProperty(_base, GlobalPositionPath, _originalCenter - _base.Size / 2f, SnapBackDuration).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
		_snapTween.TweenProperty(_knob, GlobalPositionPath, _originalCenter - _knob.Size / 2f, SnapBackDuration).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
	}

	private void UpdateFromPosition(Vector2 screenPosition)
	{
		Vector2 delta = screenPosition - _center;
		float length = Mathf.Min(delta.Length(), ClampRadius);
		Vector2 clamped = ((length > 0.001f) ? (delta.Normalized() * length) : Vector2.Zero);
		SetKnobOffset(clamped);
		float normalized = length / ClampRadius;
		if (normalized < DeadZone)
		{
			_output = Vector2.Zero;
			return;
		}
		float rescaled = (normalized - DeadZone) / (1f - DeadZone);
		_output = clamped.Normalized() * rescaled;
		_output.Y *= -1f;
	}

	private void SetKnobOffset(Vector2 offset)
	{
		_knob.GlobalPosition = _base.GlobalPosition + _base.Size / 2f + offset - _knob.Size / 2f;
	}
}
