using System;
using Godot;

[GlobalClass]
public partial class ModEntryUIController : UIControlBase
{
	[Export(PropertyHint.None, "")]
	public Label Title;

	[Export(PropertyHint.None, "")]
	public CheckButton EnableButton;

	[Export(PropertyHint.None, "")]
	public Control BackgroundRect;

	public Action<ModEntryUIController> OnButtonPressed;

	public Action<ModEntryUIController> OnFocus;

	private bool _hadFocusLastFrame;

	public ModManifest Manifest { get; private set; }

	public override void _EnterTree()
	{
		base._EnterTree();
		Title.MouseEntered += base.GrabFocus;
		EnableButton.MouseEntered += base.GrabFocus;
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		Title.MouseEntered -= base.GrabFocus;
		EnableButton.MouseEntered -= base.GrabFocus;
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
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
				OnFocus?.Invoke(this);
			}
			else
			{
				BackgroundRect.Visible = false;
			}
		}
		_hadFocusLastFrame = hasFocus;
	}

	public void SetManifest(ModManifest manifest)
	{
		Manifest = manifest;
		if (manifest != null)
		{
			Title.Text = manifest.Name;
		}
	}

	public void SetLoaded(bool isLoaded)
	{
		EnableButton.ButtonPressed = isLoaded;
	}

	private void OnButtonPressedInternal()
	{
		if (base.IsEnabled)
		{
			OnButtonPressed?.Invoke(this);
		}
	}

	public override void SetEnabled(bool enabled)
	{
		base.SetEnabled(enabled);
		EnableButton.Disabled = !enabled;
		EnableButton.FocusMode = (FocusModeEnum)(enabled ? 2 : 0);
	}
}
