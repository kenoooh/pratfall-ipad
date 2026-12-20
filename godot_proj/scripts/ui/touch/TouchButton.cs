using Godot;

[GlobalClass]
public partial class TouchButton : TouchControl
{
	[Export(PropertyHint.None, "")]
	public bool IsEnabled = true;

	[Export(PropertyHint.None, "")]
	public string Title;

	[Export(PropertyHint.None, "")]
	public Texture2D Texture;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public Label TitleLabel;

	[Export(PropertyHint.None, "")]
	public TextureRect IconRect;

	[Export(PropertyHint.None, "")]
	public TextureRect BackgroundRect;

	private int _touchIndex = -1;

	public bool IsPressed { get; private set; }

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
	}

	public void SetIcon(Texture2D texture)
	{
		Texture2D icon = texture ?? Texture;
		if (IconRect.IsValid() && IconRect.Texture != icon)
		{
			ApplyIcon(IconRect, TitleLabel, icon);
		}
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
				IsPressed = true;
				OnPressedChanged(isPressed: true);
				GetViewport().SetInputAsHandled();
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
		if (_touchIndex != -1 || IsPressed)
		{
			_touchIndex = -1;
			IsPressed = false;
			OnPressedChanged(isPressed: false);
		}
	}

	protected virtual void OnPressedChanged(bool isPressed)
	{
	}
}
