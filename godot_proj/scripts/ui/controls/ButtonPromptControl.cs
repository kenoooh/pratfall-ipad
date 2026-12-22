using System;
using Godot;
using Godot.Collections;

[GlobalClass]
public partial class ButtonPromptControl : MarginContainer
{
	[Export(PropertyHint.None, "")]
	public string ActionName;

	[Export(PropertyHint.None, "")]
	public string Description = "";

	[Export(PropertyHint.None, "")]
	public LocalizedString LocalizedDescription;

	[Export(PropertyHint.None, "")]
	public bool ShowOnKeyboard = true;

	[Export(PropertyHint.None, "")]
	public bool ShowOnGamepad = true;

	[Export(PropertyHint.None, "")]
	public bool ShowOnTouch;

	[Export(PropertyHint.None, "")]
	public bool ShowBackgroundForIcon;

	[Export(PropertyHint.None, "")]
	public bool IsClickable;

	[Export(PropertyHint.None, "")]
	public StringName DontShowIfActionIsMapped = new StringName("");

	[Export(PropertyHint.None, "")]
	public StringName FallbackActionName = new StringName("");

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public Control PromptControl;

	[Export(PropertyHint.None, "")]
	public TextureRect Icon;

	[Export(PropertyHint.None, "")]
	public PanelContainer Background;

	[Export(PropertyHint.None, "")]
	public Control IconBackground;

	[Export(PropertyHint.None, "")]
	public Label Text;

	[Export(PropertyHint.None, "")]
	public Control TextHolder;

	[Export(PropertyHint.None, "")]
	public Label ActionText;

	[Export(PropertyHint.None, "")]
	public Button Button;

	[Export(PropertyHint.None, "")]
	public Control[] Spacers;

	public Action<ButtonPromptControl> OnButtonPressed;

	private InputSource _lastInputSource;

	private bool _showEvenWithoutButton;

	private StringName _cachedActionName;

	public override void _EnterTree()
	{
		base._EnterTree();
		_cachedActionName = new StringName(ActionName);
		InputManager.OnLastInputSourceChanged = (Action<InputSource>)Delegate.Combine(InputManager.OnLastInputSourceChanged, new Action<InputSource>(OnLastInputSourceChanged));
		SettingsManager.OnSettingsSaved = (Action)Delegate.Combine(SettingsManager.OnSettingsSaved, new Action(OnSettingsChanged));
		LocalizationManager.OnLocalChanged += OnOnLocalChanged;
	}

	public override void _Ready()
	{
		base._Ready();
		UpdateUI(force: true);
		if (Button.IsValid())
		{
			Button.Visible = IsClickable;
		}
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		InputManager.OnLastInputSourceChanged = (Action<InputSource>)Delegate.Remove(InputManager.OnLastInputSourceChanged, new Action<InputSource>(OnLastInputSourceChanged));
		SettingsManager.OnSettingsSaved = (Action)Delegate.Remove(SettingsManager.OnSettingsSaved, new Action(OnSettingsChanged));
		LocalizationManager.OnLocalChanged -= OnOnLocalChanged;
	}

	private void OnSettingsChanged()
	{
		UpdateUI(force: true);
	}

	private void OnLastInputSourceChanged(InputSource obj)
	{
		UpdateUI();
	}

	private void OnOnLocalChanged(string locale)
	{
		UpdateUI(force: true);
	}

	public void UpdateWithActionName(string actionName, string description, bool showEvenWithoutButton = false)
	{
		_showEvenWithoutButton = showEvenWithoutButton;
		ActionName = actionName;
		_cachedActionName = new StringName(ActionName);
		Description = description;
		UpdateUI(force: true);
	}

	private void UpdateUI(bool force = false)
	{
		UpdateContent(force);
	}

	private void UpdateContent(bool force = false)
	{
		if (InputButtonMappingManager.Instance == null || !InputButtonMappingManager.Instance.IsValid() ||
			!IconBackground.IsValid() || !PromptControl.IsValid() || !ActionText.IsValid() ||
			!Background.IsValid() || Spacers == null || !Text.IsValid() || !TextHolder.IsValid() || !Icon.IsValid())
		{
			return;
		}
		InputSource inputSource = InputManager.LastInputSource;
		if (inputSource == _lastInputSource && !force)
		{
			return;
		}
		bool num = _lastInputSource == InputSource.Keyboard || _lastInputSource == InputSource.Mouse;
		bool isMkb = inputSource == InputSource.Keyboard || inputSource == InputSource.Mouse;
		if ((num & isMkb) && !force)
		{
			return;
		}
		_lastInputSource = inputSource;
		if (LocalizedDescription.IsValid())
		{
			Description = LocalizedDescription.GetLocalizedValue();
		}
		if (!InputButtonMappingManager.Instance.InputSourceButtonMappings.TryGetValue(inputSource, out var inputMapping))
		{
			return;
		}
		IconBackground.GetParentControl().Visible = true;
		bool showDescription = Description.IsNotNullOrEmpty();
		PromptControl.Visible = false;
		ActionText.Visible = showDescription;
		ActionText.Text = Description;
		Control[] spacers = Spacers;
		for (int i = 0; i < spacers.Length; i++)
		{
			spacers[i].Visible = showDescription;
		}
		Background.Visible = showDescription;
		if ((InputManager.IsInputSourceGamepad(inputSource) && !ShowOnGamepad) || (InputManager.IsInputSourceKeyboardOrMouse(inputSource) && !ShowOnKeyboard))
		{
			return;
		}
		if (string.IsNullOrEmpty(ActionName))
		{
			if (_showEvenWithoutButton)
			{
				PromptControl.Visible = true;
				IconBackground.Visible = false;
				IconBackground.SelfModulate = Colors.White;
				IconBackground.GetParentControl().Visible = false;
				Icon.Visible = false;
				Icon.Texture = null;
				Text.Text = string.Empty;
				TextHolder.Visible = true;
			}
			return;
		}
		Array<InputEvent> events = InputMap.ActionGetEvents(_cachedActionName);
		if (DontShowIfActionIsMapped != null && !DontShowIfActionIsMapped.IsEmpty)
		{
			Array<InputEvent> deactivateEvents = InputMap.ActionGetEvents(DontShowIfActionIsMapped);
			foreach (InputEvent inputEvent in deactivateEvents)
			{
				if (inputMapping.GetForInputEvent(inputEvent) != null)
				{
					return;
				}
			}
			if (inputSource == InputSource.Keyboard || inputSource == InputSource.Mouse)
			{
				foreach (InputEvent item in deactivateEvents)
				{
					if (item is InputEventKey)
					{
						return;
					}
				}
			}
		}
		if (!TryShowPrompt(events, inputSource, inputMapping) && FallbackActionName != null && !FallbackActionName.IsEmpty)
		{
			TryShowPrompt(InputMap.ActionGetEvents(FallbackActionName), inputSource, inputMapping);
		}
	}

	private bool TryShowPrompt(Array<InputEvent> events, InputSource inputSource, InputSourceButtonMapping inputMapping)
	{
		foreach (InputEvent inputEvent in events)
		{
			InputSourceButtonMappingEntry mapping = inputMapping.GetForInputEvent(inputEvent);
			if (mapping != null)
			{
				PromptControl.Visible = true;
				IconBackground.Visible = mapping.Icon == null;
				IconBackground.SelfModulate = Colors.White;
				if (mapping.Icon != null && ShowBackgroundForIcon)
				{
					IconBackground.Visible = true;
					IconBackground.SelfModulate = Colors.Gray;
				}
				Icon.Visible = mapping.Icon != null;
				Icon.Texture = mapping.Icon;
				Text.Text = ((mapping.Icon == null) ? inputEvent.AsText() : string.Empty);
				TextHolder.Visible = mapping.Icon == null;
				return true;
			}
		}
		if (inputSource == InputSource.Keyboard || inputSource == InputSource.Mouse)
		{
			foreach (InputEvent @event in events)
			{
				if (@event is InputEventKey keyEvent)
				{
					PromptControl.Visible = true;
					Key key = ((keyEvent.KeyLabel != Key.None) ? keyEvent.KeyLabel : ((keyEvent.PhysicalKeycode != Key.None) ? keyEvent.PhysicalKeycode : keyEvent.Keycode));
					IconBackground.Visible = true;
					IconBackground.SelfModulate = Colors.White;
					Icon.Visible = false;
					Text.Text = ((key == Key.Escape) ? "ESC" : OS.GetKeycodeString(key));
					TextHolder.Visible = true;
					return true;
				}
			}
		}
		return false;
	}

	private void OnButtonClicked()
	{
		OnButtonPressed?.Invoke(this);
	}
}
