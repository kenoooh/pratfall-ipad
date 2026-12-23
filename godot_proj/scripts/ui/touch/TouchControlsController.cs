using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Godot;

[GlobalClass]
public partial class TouchControlsController : Node
{
	private struct LayoutEntry
	{
		public TouchControlId Id;

		public Vector2 Position;

		public float Scale;

		public bool HasAppearance;

		public float Opacity;

		public bool IsHidden;

		public bool IsCustom;

		public string? Action;

		public string? Title;
	}

	private const int FirstCustomControlId = 10000;

	private const string CustomButtonScenePath = "res://prefabs/touch_controls/touch_action_button.tscn";

	public static TouchControlsController Instance;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public TouchControlsConfig[] Configs;

	[Export(PropertyHint.None, "")]
	public CanvasLayer RootLayer;

	[Export(PropertyHint.None, "")]
	public TouchCameraLook CameraLook;

	[Export(PropertyHint.None, "")]
	public TouchJoystick MovementJoystick;

	[Export(PropertyHint.None, "")]
	public TouchButton JumpButton;

	[Export(PropertyHint.None, "")]
	public TouchButton PickaxeButton;

	[Export(PropertyHint.None, "")]
	public TouchButton ThrowFlareButton;

	[Export(PropertyHint.None, "")]
	public TouchButton InteractButton;

	[Export(PropertyHint.None, "")]
	public TouchToggleButton SprintToggle;

	[Export(PropertyHint.None, "")]
	public TouchButton PauseButton;

	[Export(PropertyHint.None, "")]
	public TouchControl[] AllControls;

	public bool IsLayoutEditor;

	private bool _isPauseMenuOpen;

	private bool _isDebugUIOpen;

	private TouchButton _useItemButton;

	private double _itemIconTime;

	public bool IsEnabled { get; private set; }

	public static bool IsAcceptingInput
	{
		get
		{
			if (Instance.IsValid() && Instance.IsEnabled)
			{
				return Instance.RootLayer.IsValid() && Instance.RootLayer.Visible;
			}
			return false;
		}
	}

	public override void _EnterTree()
	{
		base._EnterTree();
		PauseMenuUIViewController.OnShow = (Action)Delegate.Combine(PauseMenuUIViewController.OnShow, new Action(OnPauseMenuShow));
		PauseMenuUIViewController.OnHide = (Action)Delegate.Combine(PauseMenuUIViewController.OnHide, new Action(OnPauseMenuHide));
		ResolveSceneReferences();
		if (CameraLook.IsValid())
		{
			CameraLook.OnDoubleTapped += OnDoubleTapped;
		}
		GetViewport().SizeChanged += OnViewportSizeChanged;
	}

	public override void _Ready()
	{
		base._Ready();
		ResolveSceneReferences();
		TouchControl[] allControls;
		if (IsLayoutEditor)
		{
			IsEnabled = false;
			RootLayer.Visible = true;
			CameraLook.ProcessMode = ProcessModeEnum.Disabled;
			allControls = AllControls;
			foreach (TouchControl control in allControls)
			{
				if (control.IsValid())
				{
					control.ShowWhenHidden = true;
				}
			}
			ApplyLayout(SettingsManager.Current.Input.TouchLayout);
			return;
		}
		Instance = this;
		allControls = AllControls;
		foreach (TouchControl control2 in allControls)
		{
			if (control2 is TouchButton button && control2.Id == TouchControlId.UseItem)
			{
				_useItemButton = button;
			}
		}
		SetEnabled(isEnabled: false);
		SetSpectating(isSpectating: false);
		ApplyLayout(SettingsManager.Current.Input.TouchLayout);
	}

	private void ResolveSceneReferences()
	{
		RootLayer ??= GetNodeOrNull<CanvasLayer>("CanvasLayer");
		CameraLook ??= GetNodeOrNull<TouchCameraLook>("TouchCameraLook");
		MovementJoystick ??= GetNodeOrNull<TouchJoystick>("CanvasLayer/MovementJoystick");
		if (AllControls == null || AllControls.Length == 0)
		{
			var controls = new List<TouchControl>();
			CollectTouchControls(this, controls);
			AllControls = controls.ToArray();
		}
	}

	private static void CollectTouchControls(Node parent, List<TouchControl> controls)
	{
		foreach (Node child in parent.GetChildren())
		{
			if (child is TouchControl touchControl)
			{
				controls.Add(touchControl);
			}
			CollectTouchControls(child, controls);
		}
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		if (!IsEnabled || !_useItemButton.IsValid())
		{
			return;
		}
		_itemIconTime += delta;
		if (!(_itemIconTime < 0.2))
		{
			_itemIconTime = 0.0;
			Texture2D icon = null;
			InventoryComponent inventory = (Player.LocalPlayer.IsValid() ? Player.LocalPlayer.InventoryComponent : null);
			if (inventory.IsValid() && inventory.GetInteractable(inventory.CurrentSelectedSlot) is IEntity entity && entity.IconComponent.IsValid())
			{
				icon = entity.IconComponent.Icon;
			}
			_useItemButton.SetIcon(icon);
		}
	}

	public override void _Notification(int what)
	{
		base._Notification(what);
		long w = what;
		if (w == NotificationApplicationFocusOut || w == NotificationApplicationPaused)
		{
			ReleaseAll();
		}
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		PauseMenuUIViewController.OnShow = (Action)Delegate.Remove(PauseMenuUIViewController.OnShow, new Action(OnPauseMenuShow));
		PauseMenuUIViewController.OnHide = (Action)Delegate.Remove(PauseMenuUIViewController.OnHide, new Action(OnPauseMenuHide));
		if (CameraLook.IsValid())
		{
			TouchCameraLook cameraLook = CameraLook;
			cameraLook.OnDoubleTapped = (Action)Delegate.Remove(cameraLook.OnDoubleTapped, new Action(OnDoubleTapped));
		}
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
				ApplyLayout(SettingsManager.Current.Input.TouchLayout);
			}
		}).CallDeferred();
	}

	private void OnPauseMenuShow()
	{
		if (!IsLayoutEditor)
		{
			_isPauseMenuOpen = true;
			UpdateVisibility();
		}
	}

	private void OnPauseMenuHide()
	{
		if (!IsLayoutEditor)
		{
			_isPauseMenuOpen = false;
			UpdateVisibility();
		}
	}

	private void OnDebugUIVisibilityChanged(bool isVisible)
	{
		if (!IsLayoutEditor)
		{
			_isDebugUIOpen = isVisible;
			UpdateVisibility();
		}
	}

	private void OnDoubleTapped()
	{
		switch (SettingsManager.Current.Input.DoubleTapMode)
		{
		case DoubleTapMode.Sprint:
			SprintToggle.SetActive(!SprintToggle.IsActive);
			break;
		case DoubleTapMode.Jump:
			TouchActionButton.Tap(GetTree(), InputActions.Jump);
			break;
		case DoubleTapMode.Flare:
			TouchActionButton.Tap(GetTree(), InputActions.ThrowFlare);
			break;
		case DoubleTapMode.None:
			break;
		}
	}

	public void SetEnabled(bool isEnabled)
	{
		IsEnabled = isEnabled;
		UpdateVisibility();
	}

	private void UpdateVisibility()
	{
		if (!RootLayer.IsValid())
		{
			return;
		}
		// Keep mobile controls available while pause/options screens are open.
		// Hiding the whole touch layer here also removed the only touch input on
		// devices without a keyboard or gamepad, leaving options inaccessible.
		RootLayer.Visible = IsEnabled && !_isDebugUIOpen;
		if (!RootLayer.Visible)
		{
			ReleaseAll();
		}
	}

	public void SetConfig(TouchControlsConfig config)
	{
		if (!config.IsValid())
		{
			return;
		}
		TouchControl[] allControls = AllControls ?? Array.Empty<TouchControl>();
		foreach (TouchControl button in allControls)
		{
			if (config.Items.TryGetValue(button.Id, out var item) && item.IsValid())
			{
				button.UpdatePosition(item.Position);
				button.UpdateScale(GetEffectiveTouchScale(item.Scale));
				button.UpdateOpacity(item.Opacity);
				button.UpdateHidden(isHidden: false);
			}
		}
	}

	public void ApplyLayout(string layout)
	{
		List<LayoutEntry> entries = ParseLayout(layout);
		RemoveCustomButtons();
		foreach (LayoutEntry entry in entries)
		{
			if (entry.IsCustom)
			{
				CreateCustomButton(new StringName(entry.Action ?? ""), entry.Title, (int)entry.Id);
			}
		}
		if (Configs != null && Configs.Length > 0)
		{
			SetConfig(Configs[0]);
		}
		foreach (LayoutEntry entry in entries)
		{
			TouchControl[] allControls = AllControls;
			foreach (TouchControl control in allControls)
			{
				if (control.IsValid() && control.Id == entry.Id)
				{
					control.UpdateScale(GetEffectiveTouchScale(entry.Scale));
					control.UpdatePosition(entry.Position);
					if (entry.HasAppearance)
					{
						control.UpdateOpacity(entry.Opacity);
						// Saved layouts from desktop or an earlier mobile build can mark
						// every control hidden. Keep essential touch actions available on
						// mobile so interaction, pickaxe, flare and pause remain usable.
						control.UpdateHidden(Game.IsRunningOnMobile ? false : entry.IsHidden);
					}
				}
			}
		}
	}

	public TouchActionButton? AddCustomButton(StringName action, string title)
	{
		if (action.IsEmpty || !InputMap.HasAction(action))
		{
			GD.PushWarning($"Cannot add touch button for unknown input action '{action}'.");
			return null;
		}
		return CreateCustomButton(action, title, GetNextCustomControlId());
	}

	public void RemoveCustomButton(TouchActionButton button)
	{
		if (!button.IsValid() || !button.IsCustomLayoutButton)
		{
			return;
		}
		button.ReleaseTouch();
		button.QueueFree();
		List<TouchControl> controls = new List<TouchControl>();
		foreach (TouchControl control in AllControls)
		{
			if (control.IsValid() && control != button)
			{
				controls.Add(control);
			}
		}
		AllControls = controls.ToArray();
	}

	public void GetDefaultAppearance(TouchControlId id, out float scale, out float opacity)
	{
		scale = 1f;
		opacity = 1f;
		if ((int)id >= FirstCustomControlId)
		{
			scale = 0.55f;
			opacity = 0.9f;
			return;
		}
		if (Configs != null && Configs.Length != 0 && Configs[0].IsValid() && Configs[0].Items.TryGetValue(id, out var item) && item.IsValid())
		{
			scale = item.Scale;
			opacity = item.Opacity;
		}
	}

	public void SetSpectating(bool isSpectating)
	{
		if (MovementJoystick.IsValid())
		{
			MovementJoystick.Visible = !isSpectating;
			if (isSpectating)
			{
				MovementJoystick.ReleaseTouch();
			}
		}
		TouchControl[] allControls = AllControls ?? Array.Empty<TouchControl>();
		foreach (TouchControl control in allControls)
		{
			if (control.IsValid())
			{
				control.SetInMode(control.IsSpectatorControl ? isSpectating : (!isSpectating || control.Id == TouchControlId.Pause));
			}
		}
	}

	public void ReleaseAll()
	{
		if (CameraLook.IsValid())
		{
			CameraLook.ClearOutput();
		}
		if (MovementJoystick.IsValid())
		{
			MovementJoystick.ReleaseTouch();
		}
		TouchControl[] allControls = AllControls ?? System.Array.Empty<TouchControl>();
		foreach (TouchControl control in allControls)
		{
			if (control.IsValid())
			{
				control.ReleaseTouch();
			}
		}
	}

	public static string SerializeLayout(IEnumerable<TouchControl> controls)
	{
		StringBuilder sb = new StringBuilder();
		foreach (TouchControl control in controls)
		{
			if (control.IsValid())
			{
				Vector2 position = control.GetButtonPosition();
				if (sb.Length > 0)
				{
					sb.Append(';');
				}
				sb.Append((int)control.Id).Append(':').Append(position.X.ToString("F4", CultureInfo.InvariantCulture))
					.Append(':')
					.Append(position.Y.ToString("F4", CultureInfo.InvariantCulture))
					.Append(':')
					.Append(control.GetButtonScale().ToString("F3", CultureInfo.InvariantCulture))
					.Append(':')
					.Append(control.GetButtonOpacity().ToString("F2", CultureInfo.InvariantCulture))
					.Append(':')
					.Append(control.IsHidden ? '1' : '0');
				if (control is TouchActionButton actionButton && actionButton.IsCustomLayoutButton)
				{
					sb.Append(':')
						.Append(Convert.ToBase64String(Encoding.UTF8.GetBytes(actionButton.Action.ToString())))
						.Append(':')
						.Append(Convert.ToBase64String(Encoding.UTF8.GetBytes(actionButton.Title ?? "")));
				}
			}
		}
		return sb.ToString();
	}

	private static List<LayoutEntry> ParseLayout(string layout)
	{
		List<LayoutEntry> result = new List<LayoutEntry>();
		if (string.IsNullOrEmpty(layout))
		{
			return result;
		}
		string[] array = layout.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			string[] parts = array[i].Split(':');
			if ((parts.Length == 4 || parts.Length == 6 || parts.Length == 8) && int.TryParse(parts[0], out var id) && TryParseFloat(parts[1], out var x) && TryParseFloat(parts[2], out var y) && TryParseFloat(parts[3], out var scale))
			{
				LayoutEntry entry = new LayoutEntry
				{
					Id = (TouchControlId)id,
					Position = new Vector2(x, y),
					Scale = Mathf.Clamp(scale, 0.4f, 2f)
				};
				if (parts.Length >= 6 && TryParseFloat(parts[4], out var opacity))
				{
					entry.HasAppearance = true;
					entry.Opacity = Mathf.Clamp(opacity, 0.2f, 1f);
					entry.IsHidden = parts[5] == "1";
				}
				if (parts.Length == 8)
				{
					try
					{
						entry.Action = Encoding.UTF8.GetString(Convert.FromBase64String(parts[6]));
						entry.Title = Encoding.UTF8.GetString(Convert.FromBase64String(parts[7]));
						entry.IsCustom = id >= FirstCustomControlId && !string.IsNullOrWhiteSpace(entry.Action);
					}
					catch (FormatException exception)
					{
						GD.PushWarning($"Ignoring malformed custom touch button entry: {exception.Message}");
						continue;
					}
				}
				result.Add(entry);
			}
		}
		return result;
	}

	public static float GetEffectiveTouchScale(float scale)
	{
		// Preserve small saved desktop layouts while keeping mobile hit targets practical.
		float minimumScale = Game.IsRunningOnMobile ? 1.2f : 0.4f;
		return Mathf.Clamp(Mathf.Max(scale, minimumScale), minimumScale, 2f);
	}

	private static bool TryParseFloat(string text, out float value)
	{
		return float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
	}

	private TouchActionButton? CreateCustomButton(StringName action, string? title, int id)
	{
		if (action.IsEmpty || !InputMap.HasAction(action))
		{
			GD.PushWarning($"Ignoring custom touch button for unknown input action '{action}'.");
			return null;
		}
		PackedScene scene = GD.Load<PackedScene>(CustomButtonScenePath);
		if (!scene.IsValid())
		{
			GD.PushError($"Could not load custom touch button scene at '{CustomButtonScenePath}'.");
			return null;
		}
		TouchActionButton button = scene.Instantiate<TouchActionButton>(PackedScene.GenEditState.Disabled);
		button.Id = (TouchControlId)id;
		button.Action = action;
		button.Title = string.IsNullOrWhiteSpace(title) ? action.ToString() : title;
		button.IsCustomLayoutButton = true;
		RootLayer.AddChild(button, forceReadableName: false, InternalMode.Disabled);
		button.UpdateScale(GetEffectiveTouchScale(0.55f));
		button.UpdateOpacity(0.9f);
		button.UpdatePosition(new Vector2(0.82f, 0.82f));

		List<TouchControl> controls = new List<TouchControl>(AllControls) { button };
		AllControls = controls.ToArray();
		return button;
	}

	private void RemoveCustomButtons()
	{
		List<TouchControl> controls = new List<TouchControl>();
		foreach (TouchControl control in AllControls)
		{
			if (control is TouchActionButton button && button.IsCustomLayoutButton)
			{
				if (button.IsValid())
				{
					button.ReleaseTouch();
					button.QueueFree();
				}
			}
			else if (control.IsValid())
			{
				controls.Add(control);
			}
		}
		AllControls = controls.ToArray();
	}

	private int GetNextCustomControlId()
	{
		int nextId = FirstCustomControlId;
		foreach (TouchControl control in AllControls)
		{
			if ((int)control.Id >= nextId)
			{
				nextId = (int)control.Id + 1;
			}
		}
		return nextId;
	}

	public Vector2 GetMovementInput()
	{
		return MovementJoystick.IsValid() ? MovementJoystick.Output : Vector2.Zero;
	}

	public Vector2 GetLookInput()
	{
		return CameraLook.IsValid() ? CameraLook.Output : Vector2.Zero;
	}

	public bool IsUsePickaxeButtonPressed()
	{
		return PickaxeButton.IsValid() && PickaxeButton.IsPressed;
	}

	public bool IsInteractButtonPressed()
	{
		return InteractButton.IsValid() && InteractButton.IsPressed;
	}

	public bool IsSprintToggleActive()
	{
		return SprintToggle.IsValid() && SprintToggle.IsActive;
	}
}
