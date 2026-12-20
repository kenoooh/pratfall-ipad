using System;
using Godot;
using Godot.Collections;

[GlobalClass]
public partial class ValueInputUIControl : UIControlBase
{
	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public Label Title;

	[Export(PropertyHint.None, "")]
	public Label Value;

	[Export(PropertyHint.None, "")]
	public Button ButtonLeft;

	[Export(PropertyHint.None, "")]
	public Button ButtonRight;

	[Export(PropertyHint.None, "")]
	public Control BackgroundRect;

	[Export(PropertyHint.None, "")]
	public Control ChangeControl;

	[Export(PropertyHint.None, "")]
	public Button ResetButton;

	[Export(PropertyHint.None, "")]
	public Control ShowGamepadControl;

	[Export(PropertyHint.None, "")]
	public Control ShowKeyboardControl;

	[Export(PropertyHint.None, "")]
	public LineEdit LineEdit;

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public Array<string> Values;

	[Export(PropertyHint.None, "")]
	public bool ShowChangedRect = true;

	public Action<string> OnTextChanged;

	private bool _hadFocusLastFrame;

	private string _lastText;

	private InputSource _lastInputSource;

	public override void _Ready()
	{
		base._Ready();
		UpdateInputChange();
	}

	private void LineEditOnTextChanged(string newText)
	{
		OnTextChanged?.Invoke(newText);
	}

	public void OnUIUpdate(double delta)
	{
		if (_lastText != LineEdit.Text)
		{
			_lastText = LineEdit.Text;
			UpdateChangedRect();
		}
		if (!base.IsEnabled)
		{
			return;
		}
		if (Game.Platform.IsSupportingVirtualKeyboard() && HasFocus() && Input.IsActionJustPressed(InputActions.UiAccept))
		{
			Game.Platform.ShowVirtualKeyboard(Localization.CustomModeSeed, LineEdit.Text, 125, delegate(string text)
			{
				if (text != null && this.IsValid())
				{
					LineEdit.SetText(text);
					OnTextChanged?.Invoke(LineEdit.Text);
				}
			});
		}
		bool hasFocus = HasFocus();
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
		UpdateInputChange();
	}

	public void UpdateInputChange()
	{
		InputSource inputSource = InputManager.LastInputSource;
		if (inputSource != _lastInputSource)
		{
			if (InputManager.IsInputSourceGamepad(inputSource))
			{
				ShowKeyboardControl.Visible = false;
				ShowGamepadControl.Visible = true;
			}
			if (InputManager.IsInputSourceKeyboardOrMouse(inputSource))
			{
				ShowGamepadControl.Visible = false;
				ShowKeyboardControl.Visible = true;
			}
		}
	}

	public override void SetEnabled(bool enabled)
	{
		base.SetEnabled(enabled);
		ResetButton.Disabled = !enabled;
		ResetButton.FocusMode = (FocusModeEnum)(enabled ? 2 : 0);
		LineEdit.SetEditable(enabled);
		LineEdit.FocusMode = (FocusModeEnum)(enabled ? 2 : 0);
	}

	public override void ApplyDefaultValue()
	{
		LineEdit.Text = "";
		OnTextChanged?.Invoke("");
	}

	private void UpdateChangedRect()
	{
		ChangeControl.Visible = ShowChangedRect && LineEdit.Text != "";
	}
}
