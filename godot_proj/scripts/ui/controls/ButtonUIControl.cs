using System;
using Godot;

[GlobalClass]
public partial class ButtonUIControl : UIControlBase
{
	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public Label Title;

	[Export(PropertyHint.None, "")]
	public Button Button;

	[Export(PropertyHint.None, "")]
	public Control BackgroundRect;

	public Action OnButtonPressed;

	private bool _hadFocusLastFrame;

	public override void _EnterTree()
	{
		base._EnterTree();
		Button.MouseEntered += ButtonOnMouseEntered;
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		Button.MouseEntered -= ButtonOnMouseEntered;
	}

	private void ButtonOnMouseEntered()
	{
		GrabFocus();
	}

	public void OnUIUpdate(double delta)
	{
		if (!base.IsEnabled)
		{
			return;
		}
		bool hasFocus = HasFocus();
		if (hasFocus && Input.IsActionJustPressed(InputActions.UiAccept))
		{
			OnButtonPressedInternal();
		}
		if (hasFocus != _hadFocusLastFrame)
		{
			if (hasFocus)
			{
				BackgroundRect.Visible = true;
			}
			else
			{
				BackgroundRect.Visible = false;
			}
		}
		_hadFocusLastFrame = hasFocus;
	}

	protected virtual void OnButtonPressedInternal()
	{
		if (base.IsEnabled)
		{
			OnButtonPressed?.Invoke();
		}
	}

	public override void SetEnabled(bool enabled)
	{
		base.SetEnabled(enabled);
		Button.Disabled = !enabled;
		Button.FocusMode = (FocusModeEnum)(enabled ? 2 : 0);
	}
}
