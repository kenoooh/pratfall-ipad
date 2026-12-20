using Godot;

public partial class TouchControl : MarginContainer
{
	[Export(PropertyHint.None, "")]
	public TouchControlId Id;

	[Export(PropertyHint.None, "")]
	public float IconScale = 0.62f;

	private const float HiddenEditorAlpha = 0.3f;

	public bool ShowWhenHidden;

	private bool _isInMode = true;

	private Vector2 _baseSize;

	protected float Opacity { get; private set; } = 1f;

	public bool IsHidden { get; private set; }

	public bool CanBeHidden => Id != TouchControlId.Pause;

	public bool IsSpectatorControl
	{
		get
		{
			TouchControlId id = Id;
			return id == TouchControlId.SpectatePrevious || id == TouchControlId.SpectateNext;
		}
	}

	protected float VisibleAlpha
	{
		get
		{
			if (!IsHidden)
			{
				return Opacity;
			}
			return Opacity * 0.3f;
		}
	}

	public override void _Ready()
	{
		base._Ready();
		_baseSize = ((base.CustomMinimumSize != Vector2.Zero) ? base.CustomMinimumSize : base.Size);
	}

	public static Rect2 GetViewportSafeRect(CanvasItem item)
	{
		Vector2 viewportSize = item.GetViewportRect().Size;
		if (viewportSize.X <= 0f || viewportSize.Y <= 0f)
		{
			return new Rect2(Vector2.Zero, viewportSize);
		}
		Vector2I windowSize = DisplayServer.WindowGetSize();
		if (windowSize.X <= 0 || windowSize.Y <= 0)
		{
			return new Rect2(Vector2.Zero, viewportSize);
		}
		Rect2I safeScreen = DisplayServer.GetDisplaySafeArea();
		if (safeScreen.Size.X <= 0 || safeScreen.Size.Y <= 0)
		{
			return new Rect2(Vector2.Zero, viewportSize);
		}
		Vector2I windowPos = DisplayServer.WindowGetPosition();
		Vector2 scale = new Vector2(viewportSize.X / windowSize.X, viewportSize.Y / windowSize.Y);
		float left = Mathf.Clamp((safeScreen.Position.X - windowPos.X) * scale.X, 0f, viewportSize.X * 0.2f);
		float top = Mathf.Clamp((safeScreen.Position.Y - windowPos.Y) * scale.Y, 0f, viewportSize.Y * 0.2f);
		float right = Mathf.Clamp((safeScreen.End.X - windowPos.X) * scale.X, viewportSize.X * 0.8f, viewportSize.X);
		float bottom = Mathf.Clamp((safeScreen.End.Y - windowPos.Y) * scale.Y, viewportSize.Y * 0.8f, viewportSize.Y);
		// Reserve a subtle inner margin on iOS/iPadOS to avoid Home Indicator and edge-swipe conflicts.
		if (OS.HasFeature("ios"))
		{
			float edgePad = Mathf.Max(16f, viewportSize.Y * 0.01f);
			left = Mathf.Max(left, edgePad);
			right = Mathf.Min(right, viewportSize.X - edgePad);
			bottom = Mathf.Min(bottom, viewportSize.Y - Mathf.Max(28f, viewportSize.Y * 0.02f));
		}
		return new Rect2(left, top, Mathf.Max(0f, right - left), Mathf.Max(0f, bottom - top));
	}

	public void UpdatePosition(Vector2 position)
	{
		Vector2 viewportSize = GetViewportRect().Size;
		Rect2 safeRect = GetViewportSafeRect(this);
		Vector2 target = position * viewportSize - base.Size / 2f;
		float maxX = Mathf.Max(safeRect.Position.X, safeRect.End.X - base.Size.X);
		float maxY = Mathf.Max(safeRect.Position.Y, safeRect.End.Y - base.Size.Y);
		target.X = Mathf.Clamp(target.X, safeRect.Position.X, maxX);
		target.Y = Mathf.Clamp(target.Y, safeRect.Position.Y, maxY);
		base.GlobalPosition = target;
	}

	public Vector2 GetButtonPosition()
	{
		Vector2 viewportSize = GetViewportRect().Size;
		return (base.GlobalPosition + base.Size / 2f) / viewportSize;
	}

	public void UpdateScale(float scale)
	{
		Vector2 center = base.GlobalPosition + base.Size / 2f;
		base.CustomMinimumSize = _baseSize * scale;
		base.Size = _baseSize * scale;
		base.GlobalPosition = center - base.Size / 2f;
	}

	public float GetButtonScale()
	{
		if (!(_baseSize.X > 0f))
		{
			return 1f;
		}
		return base.Size.X / _baseSize.X;
	}

	public virtual void UpdateOpacity(float opacity)
	{
		Opacity = Mathf.Clamp(opacity, 0f, 1f);
		Color modulate = base.Modulate;
		modulate.A = VisibleAlpha;
		base.Modulate = modulate;
	}

	public float GetButtonOpacity()
	{
		return Opacity;
	}

	public void SetInMode(bool isInMode)
	{
		_isInMode = isInMode;
		UpdateVisible();
		if (!isInMode)
		{
			ReleaseTouch();
		}
	}

	private void UpdateVisible()
	{
		base.Visible = _isInMode && (!IsHidden || ShowWhenHidden);
	}

	public void UpdateHidden(bool isHidden)
	{
		IsHidden = isHidden && CanBeHidden;
		UpdateVisible();
		UpdateOpacity(Opacity);
	}

	protected void ApplyIcon(TextureRect iconRect, Label titleLabel, Texture2D texture)
	{
		if (iconRect.IsValid())
		{
			iconRect.Texture = texture;
			iconRect.StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered;
			iconRect.PivotOffsetRatio = new Vector2(0.5f, 0.5f);
			iconRect.Scale = Vector2.One * IconScale;
			if (titleLabel.IsValid())
			{
				titleLabel.Visible = texture == null;
			}
		}
	}

	public virtual void ReleaseTouch()
	{
	}
}
