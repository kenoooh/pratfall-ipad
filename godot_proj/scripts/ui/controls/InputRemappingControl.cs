using System.Collections.Generic;
using Godot;

[GlobalClass]
public partial class InputRemappingControl : UIControlBase
{
	public static bool IsListeningForInput;

	private static JobHandle _resetHandle;

	[Export(PropertyHint.None, "")]
	public Label ActionTitle;

	[Export(PropertyHint.None, "")]
	public Button ButtonKeyboard;

	[Export(PropertyHint.None, "")]
	public Button ButtonResetKeyboard;

	[Export(PropertyHint.None, "")]
	public Button ButtonGamepad;

	[Export(PropertyHint.None, "")]
	public Button ButtonResetGamepad;

	[Export(PropertyHint.None, "")]
	public Button RestoreButton;

	[Export(PropertyHint.None, "")]
	public Control ChangedRect;

	[Export(PropertyHint.None, "")]
	public ButtonPromptStaticControl ButtonPromptKeyboard;

	[Export(PropertyHint.None, "")]
	public ButtonPromptStaticControl ButtonPromptGamepad;

	public string DisplayName;

	public StringName ActionName;

	public override void _Ready()
	{
		base._Ready();
		if (Game.IsRunningOnConsole || Game.IsRunningOnMobile)
		{
			ButtonKeyboard.Visible = false;
			ButtonResetKeyboard.Visible = false;
		}
		ButtonResetKeyboard.Pressed += delegate
		{
			SettingsManager.Current.Input.SetRemapping(ActionName, InputType.KeyboardAndMouse, null);
			UpdateUI();
		};
		ButtonResetGamepad.Pressed += delegate
		{
			SettingsManager.Current.Input.SetRemapping(ActionName, InputType.Gamepad, null);
			UpdateUI();
		};
		RestoreButton.Pressed += delegate
		{
			ApplyDefaultValue();
			Focus();
		};
		ButtonKeyboard.Pressed += delegate
		{
			ShowListenUI(InputType.KeyboardAndMouse);
		};
		ButtonGamepad.Pressed += delegate
		{
			ShowListenUI(InputType.Gamepad);
		};
		UpdateUI();
	}

	private void ShowListenUI(InputType inputType)
	{
		Job.Cancel(ref _resetHandle);
		IsListeningForInput = true;
		string gamepadText = Localization.InputRemappingDialogGamepadText;
		ListenInputUIViewController.Instance.Show(inputType, Localization.InputRemappingDialogTitleText, (inputType == InputType.KeyboardAndMouse) ? Localization.InputRemappingDialogKeyboardText : gamepadText, Localization.DialogCancelText, delegate(bool success, InputEvent inputEvent)
		{
			if (success)
			{
				List<string> actionsWithEvent = InputSettingsHelper.GetActionsWithEvent(inputEvent, inputType);
				if (actionsWithEvent.Count > 0)
				{
					for (int i = 0; i < actionsWithEvent.Count; i++)
					{
						actionsWithEvent[i] = InputActions.GetInputActionName(actionsWithEvent[i]);
					}
					string message = Localization.InputRemappingDialogDuplicatesText + string.Join(", ", actionsWithEvent);
					DialogUIViewController.Instance.Show(new DialogUIShowOptions
					{
						Title = Localization.InputRemappingDialogDuplicatesTitleText,
						Message = message,
						CancelButtonText = Localization.DialogCancelText,
						HideCancelButton = false,
						OkButtonText = Localization.DialogConfirmText
					}, delegate(bool b)
					{
						if (b)
						{
							SettingsManager.Current.Input.SetRemapping(ActionName, inputType, inputEvent);
							UpdateUI();
						}
						ResetIsListeningForInput();
					});
				}
				else
				{
					SettingsManager.Current.Input.SetRemapping(ActionName, inputType, inputEvent);
					UpdateUI();
					ResetIsListeningForInput();
				}
			}
		});
	}

	public void Focus()
	{
		if (ButtonKeyboard.Visible)
		{
			ButtonKeyboard.GrabFocus();
		}
		else
		{
			ButtonGamepad.GrabFocus();
		}
	}

	public override void ApplyDefaultValue()
	{
		SettingsManager.Current.Input.ResetRemapping(ActionName, InputType.KeyboardAndMouse);
		SettingsManager.Current.Input.ResetRemapping(ActionName, InputType.Gamepad);
		UpdateUI();
	}

	private void UpdateUI()
	{
		ActionTitle.Text = DisplayName;
		bool hasKeyboardMapping = InputSettingsHelper.GetCurrentEventFor(ActionName, InputType.KeyboardAndMouse, out var _, out var isCustomKey);
		bool hasGamepadMapping = InputSettingsHelper.GetCurrentEventFor(ActionName, InputType.Gamepad, out var _, out var isCustomGamepad);
		ButtonPromptKeyboard.UpdateWithActionName(ActionName);
		ButtonPromptGamepad.UpdateWithActionName(ActionName);
		ButtonResetKeyboard.Disabled = !hasKeyboardMapping;
		ButtonResetGamepad.Disabled = !hasGamepadMapping;
		RestoreButton.Disabled = !isCustomKey && !isCustomGamepad;
		ChangedRect.Visible = isCustomKey | isCustomGamepad;
	}

	private static void ResetIsListeningForInput()
	{
		_resetHandle = WaitFrameJob.Create(delegate
		{
			IsListeningForInput = false;
		}, 2uL);
	}
}
