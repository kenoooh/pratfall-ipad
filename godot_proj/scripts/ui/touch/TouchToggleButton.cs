using Godot;

[GlobalClass]
public partial class TouchToggleButton : TouchControl
{
	public enum Mode
	{
		Toggle,
		Hold
	}

	[Export(PropertyHint.None, "")]
	public bool IsEnabled = true;

	[Export(PropertyHint.None, "")]
	public string Title;

	[Export(PropertyHint.None, "")]
	public Texture2D Texture;

	[Export(PropertyHint.None, "")]
	public Mode InteractionMode;

	[Export(PropertyHint.None, "")]
	public Color ActiveModulate = Colors.White;

	[Export(PropertyHint.None, "")]
	public Color InactiveModulate = new Color(0.7f, 0.7f, 0.7f, 0.85f);

	[Export(PropertyHint.None, "")]
	public float MinScale = 0.5f;

	[Export(PropertyHint.None, "")]
	public float MaxScale = 2f;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public Label TitleLabel;

	[Export(PropertyHint.None, "")]
	public TextureRect IconRect;

	[Export(PropertyHint.None, "")]
	public TextureRect BackgroundRect;

	private int _touchIndex = -1;

	public bool IsActive { get; private set; }

	public override void _Ready()
	{
		base._Ready();
		if (!string.IsNullOrEmpty(Title) && TitleLabel.IsValid())
		{
			TitleLabel.Text = Title;
		}
		if (Texture.IsValid())
		{
			ApplyIcon(IconRect, TitleLabel, Texture);
		}
		ApplyVisualState();
	}

	public override void _Input(InputEvent inputEvent)
	{
		if (!(inputEvent is InputEventScreenTouch touch) || !IsEnabled)
		{
			return;
		}
		if (touch.Pressed && !touch.Canceled)
		{
			if (_touchIndex == -1 && TouchControlsController.IsAcceptingInput && IsVisibleInTree() && GetGlobalRect().HasPoint(touch.Position))
			{
				_touchIndex = touch.Index;
				GetViewport().SetInputAsHandled();
				SetActive(InteractionMode != Mode.Toggle || !IsActive);
			}
		}
		else if (touch.Index == _touchIndex)
		{
			ReleaseTouch();
			GetViewport().SetInputAsHandled();
		}
	}

	public override void ReleaseTouch()
	{
		if (_touchIndex != -1)
		{
			_touchIndex = -1;
			if (InteractionMode == Mode.Hold)
			{
				SetActive(active: false);
			}
		}
	}

	public void SetActive(bool active)
	{
		if (IsActive != active)
		{
			IsActive = active;
			ApplyVisualState();
		}
	}

	public override void UpdateOpacity(float opacity)
	{
		base.UpdateOpacity(opacity);
		ApplyVisualState();
	}

	private void ApplyVisualState()
	{
		Color modulate = (IsActive ? ActiveModulate : InactiveModulate);
		modulate.A *= base.VisibleAlpha;
		base.Modulate = modulate;
	}
}
