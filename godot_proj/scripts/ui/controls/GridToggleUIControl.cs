using System;
using Godot;
using Godot.Collections;

[GlobalClass]
public partial class GridToggleUIControl : UIControlBase
{
	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public TextureRect Icon;

	[Export(PropertyHint.None, "")]
	public Button ButtonToggle;

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public Array<string> Values;

	[Export(PropertyHint.None, "")]
	public bool AutoSetup = true;

	[Export(PropertyHint.None, "")]
	public Texture2D IconTexture;

	[Export(PropertyHint.None, "")]
	public CustomGameSettings CustomGameSettings;

	[Export(PropertyHint.None, "")]
	public LocalizedString Title;

	[Export(PropertyHint.None, "")]
	public bool DefaultValue = true;

	[Export(PropertyHint.None, "")]
	public Color IconActive;

	[Export(PropertyHint.None, "")]
	public Color IconInactive;

	public Action<int> OnValueChanged;

	private int _currentIndex;

	private int _defaultValue;

	private bool _hadFocusLastFrame;

	private FocusModeEnum _buttonToggleFocusMode;

	private InputSource _lastInputSource;

	protected override bool SetFocusModeOnEnabled => false;

	public override void _Ready()
	{
		base._Ready();
		if (AutoSetup)
		{
			if (Title.IsValid())
			{
				ButtonToggle.Text = Title.GetLocalizedValue();
			}
			Icon.Texture = IconTexture;
			SetValues(new Array<string>
			{
				Localization.OffText,
				Localization.OnText
			});
			SetCurrentValue(CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings, DefaultValue ? 1 : 0));
			SetDefaultValue(DefaultValue ? 1 : 0);
			OnValueChanged = (Action<int>)Delegate.Combine(OnValueChanged, (Action<int>)delegate(int value)
			{
				if (base.IsEnabled)
				{
					if (value == (DefaultValue ? 1 : 0))
					{
						CustomGameManager.Instance.ClearSetting(CustomGameSettings);
					}
					else
					{
						CustomGameManager.Instance.SetSetting(CustomGameSettings, value);
					}
				}
			});
		}
		_buttonToggleFocusMode = ButtonToggle.FocusMode;
		ButtonToggle.MouseEntered += base.GrabFocusOnHover;
		UpdateInputChange();
	}

	public void ResetToCurrentSetting()
	{
		if (AutoSetup)
		{
			SetCurrentValue(CustomGameManager.GetGameSettingsIntRaw(CustomGameSettings, DefaultValue ? 1 : 0));
		}
	}

	public void UpdateText()
	{
		if (AutoSetup)
		{
			ButtonToggle.Text = Title.GetLocalizedValue();
		}
	}

	public void OnUIUpdate(double delta)
	{
		if (base.IsEnabled)
		{
			bool hasFocus = HasFocus();
			if (hasFocus && Input.IsActionJustPressed(InputActions.UiAccept))
			{
				OnButtonTogglePressed();
				UISoundManager.Instance.Play(UISoundType.Click);
			}
			_hadFocusLastFrame = hasFocus;
			UpdateInputChange();
		}
	}

	public void UpdateInputChange()
	{
		_ = InputManager.LastInputSource;
		_ = _lastInputSource;
	}

	public void SetValues(Array<string> values)
	{
		Values = values;
		SetCurrentValue(_currentIndex, sendNotification: false);
	}

	public void SetCurrentValue(int index, bool sendNotification = true)
	{
		if (Values != null)
		{
			_currentIndex = index;
			if (_currentIndex < 0)
			{
				_currentIndex = Values.Count - 1;
			}
			else if (_currentIndex >= Values.Count)
			{
				_currentIndex = 0;
			}
			ButtonToggle.ToggleMode = _currentIndex == 1;
			ButtonToggle.ButtonPressed = _currentIndex == 1;
			Icon.SelfModulate = ((_currentIndex == 1) ? IconActive : IconInactive);
			if (sendNotification)
			{
				OnValueChanged?.Invoke(_currentIndex);
			}
		}
	}

	public void SetDefaultValue(int defaultValue)
	{
		_defaultValue = defaultValue;
	}

	public override void ApplyDefaultValue()
	{
		SetCurrentValue(_defaultValue);
	}

	public void OnButtonTogglePressed()
	{
		SetCurrentValue(_currentIndex - 1);
	}

	public override void SetEnabled(bool enabled)
	{
		base.SetEnabled(enabled);
		ButtonToggle.Disabled = !enabled;
		ButtonToggle.FocusMode = (enabled ? _buttonToggleFocusMode : FocusModeEnum.None);
	}
}
