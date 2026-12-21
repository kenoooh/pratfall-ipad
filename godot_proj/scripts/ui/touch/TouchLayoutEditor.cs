using System;
using System.Collections.Generic;
using Godot;
using Godot.Collections;

public partial class TouchLayoutEditor : UIViewControllerBase
{
	public const float MinScale = 0.4f;

	public const float MaxScale = 2f;

	public const float MinOpacity = 0.2f;

	private const string ScenePath = "res://prefabs/ui/touch_layout_editor_ui.tscn";

	private const string TouchControlsScenePath = "res://prefabs/ui/touch_controls_ui.tscn";

	private const float NudgePixels = 8f;

	private const float SelectionMargin = 6f;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public VBoxContainer PanelColumn;

	[Export(PropertyHint.None, "")]
	public Control Panel;

	[Export(PropertyHint.None, "")]
	public Control Content;

	[Export(PropertyHint.None, "")]
	public Label SelectedLabel;

	[Export(PropertyHint.None, "")]
	public SliderUIControl ScaleSlider;

	[Export(PropertyHint.None, "")]
	public SliderUIControl OpacitySlider;

	[Export(PropertyHint.None, "")]
	public ToggleUIControl HideToggle;

	[Export(PropertyHint.None, "")]
	public OptionButton ActionOption;

	[Export(PropertyHint.None, "")]
	public Button AddButton;

	[Export(PropertyHint.None, "")]
	public Button RemoveButton;

	[Export(PropertyHint.None, "")]
	public Button CancelButton;

	[Export(PropertyHint.None, "")]
	public Button ResetButton;

	[Export(PropertyHint.None, "")]
	public Button ConfirmButton;

	[Export(PropertyHint.None, "")]
	public Button NudgeLeftButton;

	[Export(PropertyHint.None, "")]
	public Button NudgeRightButton;

	[Export(PropertyHint.None, "")]
	public Button NudgeUpButton;

	[Export(PropertyHint.None, "")]
	public Button NudgeDownButton;

	[Export(PropertyHint.None, "")]
	public Button CollapseButton;

	[Export(PropertyHint.None, "")]
	public Control CollapseIcon;

	[Export(PropertyHint.None, "")]
	public ReferenceRect SelectionFrame;

	private TouchControlsController _controls;

	private TouchControl _selected;

	private readonly List<StringName> _actionNames = new List<StringName>();

	private string _openedLayout;

	private int _dragIndex = -1;

	private Vector2 _dragOffset;

	private Vector2 _dragPosition;

	private int _pinchIndex = -1;

	private Vector2 _pinchPosition;

	private float _pinchStartDistance;

	private float _pinchStartScale;

	private bool _mouseDragging;

	public static void Open(Node parent)
	{
		PackedScene scene = GD.Load<PackedScene>("res://prefabs/ui/touch_layout_editor_ui.tscn");
		if (scene.IsValid())
		{
			TouchLayoutEditor editor = scene.Instantiate<TouchLayoutEditor>(PackedScene.GenEditState.Disabled);
			editor.ProcessMode = ProcessModeEnum.Always;
			parent.GetTree().Root.AddChild(editor, forceReadableName: false, InternalMode.Disabled);
			editor.Show();
		}
	}

	public override void _Ready()
	{
		base._Ready();
		PackedScene controlsScene = GD.Load<PackedScene>("res://prefabs/ui/touch_controls_ui.tscn");
		if (controlsScene.IsValid())
		{
			_controls = controlsScene.Instantiate<TouchControlsController>(PackedScene.GenEditState.Disabled);
			_controls.IsLayoutEditor = true;
			_controls.ProcessMode = ProcessModeEnum.Always;
			AddChild(_controls, forceReadableName: false, InternalMode.Disabled);
			_controls.RootLayer.Visible = false;
			_openedLayout = TouchControlsController.SerializeLayout(_controls.AllControls);
		}
		ScaleSlider.Title.Text = Localization.ScaleText;
		ScaleSlider.SetValues(40f, 200f, 10f, "F0", "%");
		SliderUIControl scaleSlider = ScaleSlider;
		scaleSlider.OnValueChanged = (Action<float>)Delegate.Combine(scaleSlider.OnValueChanged, new Action<float>(OnScaleChanged));
		OpacitySlider.Title.Text = Localization.OpacityText;
		OpacitySlider.SetValues(20f, 100f, 10f, "F0", "%");
		SliderUIControl opacitySlider = OpacitySlider;
		opacitySlider.OnValueChanged = (Action<float>)Delegate.Combine(opacitySlider.OnValueChanged, new Action<float>(OnOpacityChanged));
		HideToggle.Title.Text = Localization.TouchHideButtonText;
		HideToggle.SetValues(new Array<string>
		{
			Localization.OffText,
			Localization.OnText
		});
		ToggleUIControl hideToggle = HideToggle;
		hideToggle.OnValueChanged = (Action<int>)Delegate.Combine(hideToggle.OnValueChanged, new Action<int>(OnHideChanged));
		PopulateActionOptions();
		AddButton.Text = "Add Button";
		RemoveButton.Text = "Remove Button";
		ActionOption.ItemSelected += OnActionOptionSelected;
		AddButton.Pressed += OnAddButtonPressed;
		RemoveButton.Pressed += OnRemoveButtonPressed;
		CancelButton.Text = Localization.MidGameJoinPopupCancel;
		ResetButton.Text = Localization.TouchResetLayoutText;
		ConfirmButton.Text = Localization.TouchConfirmText;
		CancelButton.Pressed += OnCancelPressed;
		ResetButton.Pressed += OnResetPressed;
		ConfirmButton.Pressed += OnConfirmPressed;
		NudgeLeftButton.Pressed += delegate
		{
			Nudge(Vector2.Left);
		};
		NudgeRightButton.Pressed += delegate
		{
			Nudge(Vector2.Right);
		};
		NudgeUpButton.Pressed += delegate
		{
			Nudge(Vector2.Up);
		};
		NudgeDownButton.Pressed += delegate
		{
			Nudge(Vector2.Down);
		};
		CollapseButton.Pressed += OnCollapsePressed;
		Select((_controls.IsValid() && _controls.AllControls.Length != 0) ? _controls.AllControls[0] : null);
	}

	public override void ViewDidAppear()
	{
		base.ViewDidAppear();
		if (_controls.IsValid())
		{
			_controls.RootLayer.Visible = true;
		}
	}

	public override void ViewDidDisappear()
	{
		base.ViewDidDisappear();
		if (_controls.IsValid())
		{
			_controls.RootLayer.Visible = false;
		}
	}

	public override void OnUIUpdate(double delta)
	{
		base.OnUIUpdate(delta);
		ScaleSlider.OnUIUpdate(delta);
		OpacitySlider.OnUIUpdate(delta);
		HideToggle.OnUIUpdate(delta);
		UpdateSelectionFrame();
	}

	public override void _Input(InputEvent inputEvent)
	{
		base._Input(inputEvent);
		if (!IsVisible())
		{
			return;
		}
		if (inputEvent.IsActionPressed(InputActions.UiCancel))
		{
			GetViewport().SetInputAsHandled();
			OnCancelPressed();
		}
		else if (!(inputEvent is InputEventScreenTouch touch))
		{
			if (inputEvent is InputEventScreenDrag drag)
			{
				HandleDrag(drag);
			}
			else if (inputEvent is InputEventMouseButton mouseButton && mouseButton.ButtonIndex == MouseButton.Left)
			{
				HandleMouseButton(mouseButton);
			}
			else if (inputEvent is InputEventMouseMotion mouseMotion && _mouseDragging && _selected.IsValid())
			{
				MoveSelectedTo(mouseMotion.Position - _dragOffset);
				GetViewport().SetInputAsHandled();
			}
		}
		else
		{
			HandleTouch(touch);
		}
	}

	private void HandleTouch(InputEventScreenTouch touch)
	{
		if (touch.Pressed && !touch.Canceled)
		{
			if (_dragIndex != -1 && _pinchIndex == -1 && _selected.IsValid())
			{
				_pinchIndex = touch.Index;
				_pinchPosition = touch.Position;
				_pinchStartDistance = Mathf.Max(1f, _dragPosition.DistanceTo(_pinchPosition));
				_pinchStartScale = _selected.GetButtonScale();
				GetViewport().SetInputAsHandled();
			}
			else if ((!Panel.IsVisibleInTree() || !Panel.GetGlobalRect().HasPoint(touch.Position)) && (!CollapseButton.IsVisibleInTree() || !CollapseButton.GetGlobalRect().HasPoint(touch.Position)))
			{
				TouchControl control = FindControlAt(touch.Position);
				if (control != null)
				{
					Select(control);
					_dragIndex = touch.Index;
					_dragPosition = touch.Position;
					_dragOffset = touch.Position - control.GlobalPosition;
					GetViewport().SetInputAsHandled();
				}
			}
		}
		else if (touch.Index == _pinchIndex)
		{
			_pinchIndex = -1;
			if (_selected.IsValid())
			{
				_dragOffset = _dragPosition - _selected.GlobalPosition;
			}
			UpdateSelectedValues();
			GetViewport().SetInputAsHandled();
		}
		else if (touch.Index == _dragIndex)
		{
			_dragIndex = -1;
			_pinchIndex = -1;
			UpdatePanelPosition();
			GetViewport().SetInputAsHandled();
		}
	}

	private void HandleDrag(InputEventScreenDrag drag)
	{
		if (!_selected.IsValid())
		{
			return;
		}
		if (drag.Index == _dragIndex)
		{
			_dragPosition = drag.Position;
		}
		else
		{
			if (drag.Index != _pinchIndex)
			{
				return;
			}
			_pinchPosition = drag.Position;
		}
		if (_pinchIndex != -1)
		{
			float scale = _pinchStartScale * _dragPosition.DistanceTo(_pinchPosition) / _pinchStartDistance;
			_selected.UpdateScale(TouchControlsController.GetEffectiveTouchScale(scale));
		}
		else
		{
			MoveSelectedTo(_dragPosition - _dragOffset);
		}
		GetViewport().SetInputAsHandled();
	}

	private void OnScaleChanged(float percent)
	{
		if (_selected.IsValid())
		{
			_selected.UpdateScale(TouchControlsController.GetEffectiveTouchScale(percent / 100f));
			UpdatePanelPosition();
		}
	}

	private void OnOpacityChanged(float percent)
	{
		if (_selected.IsValid())
		{
			_selected.UpdateOpacity(Mathf.Clamp(percent / 100f, 0.2f, 1f));
		}
	}

	private void OnHideChanged(int index)
	{
		if (_selected.IsValid())
		{
			_selected.UpdateHidden(index == 1);
		}
	}

	private void PopulateActionOptions()
	{
		List<StringName> actions = new List<StringName>();
		foreach (StringName action in InputMap.GetActions())
		{
			if (!action.ToString().StartsWith("ui_", StringComparison.Ordinal))
			{
				actions.Add(action);
			}
		}
		actions.Sort((left, right) => StringComparer.OrdinalIgnoreCase.Compare(left.ToString(), right.ToString()));
		foreach (StringName action in actions)
		{
			ActionOption.AddItem(action.ToString());
			_actionNames.Add(action);
		}
		if (_actionNames.Count > 0)
		{
			ActionOption.Select(0);
		}
	}

	private void OnActionOptionSelected(long index)
	{
		if (_selected is TouchActionButton button && button.IsCustomLayoutButton && index >= 0 && index < _actionNames.Count)
		{
			button.SetCustomAction(_actionNames[(int)index]);
			SelectedLabel.Text = GetControlName(button.Id);
			if (string.IsNullOrEmpty(SelectedLabel.Text))
			{
				SelectedLabel.Text = button.Title;
			}
		}
	}

	private void OnAddButtonPressed()
	{
		if (!_controls.IsValid() || _actionNames.Count == 0)
		{
			return;
		}
		int selectedIndex = Mathf.Clamp(ActionOption.Selected, 0, _actionNames.Count - 1);
		TouchActionButton? button = _controls.AddCustomButton(_actionNames[selectedIndex], _actionNames[selectedIndex].ToString());
		if (button != null && button.IsValid())
		{
			Select(button);
		}
	}

	private void OnRemoveButtonPressed()
	{
		if (_selected is TouchActionButton button && button.IsCustomLayoutButton && _controls.IsValid())
		{
			_controls.RemoveCustomButton(button);
			Select(_controls.AllControls.Length > 0 ? _controls.AllControls[0] : null);
		}
	}

	private void HandleMouseButton(InputEventMouseButton mouseButton)
	{
		if (mouseButton.Pressed)
		{
			if (Panel.IsVisibleInTree() && Panel.GetGlobalRect().HasPoint(mouseButton.Position))
			{
				return;
			}
			TouchControl control = FindControlAt(mouseButton.Position);
			if (control != null)
			{
				Select(control);
				_mouseDragging = true;
				_dragOffset = mouseButton.Position - control.GlobalPosition;
				GetViewport().SetInputAsHandled();
			}
		}
		else if (_mouseDragging)
		{
			_mouseDragging = false;
			UpdatePanelPosition();
			GetViewport().SetInputAsHandled();
		}
	}

	private void OnCancelPressed()
	{
		if (!_controls.IsValid() || TouchControlsController.SerializeLayout(_controls.AllControls) == _openedLayout)
		{
			Close();
			return;
		}
		DialogUIShowOptions options = new DialogUIShowOptions
		{
			Title = Localization.TouchDiscardChangesTitleText,
			Message = Localization.TouchDiscardChangesText,
			OkButtonText = Localization.DialogYesText,
			CancelButtonText = Localization.DialogNoText
		};
		DialogUIViewController.Instance.Show(options, delegate(bool result)
		{
			if (result && this.IsValid())
			{
				Close();
			}
		});
	}

	private void OnResetPressed()
	{
		if (_controls.IsValid())
		{
			_controls.ApplyLayout("");
			Select(_controls.AllControls.Length > 0 ? _controls.AllControls[0] : null);
			UpdatePanelPosition();
		}
	}

	private void OnConfirmPressed()
	{
		if (_controls.IsValid())
		{
			SettingsManager.Current.Input.TouchLayout = TouchControlsController.SerializeLayout(_controls.AllControls);
			SettingsManager.SaveSettings();
			if (TouchControlsController.Instance.IsValid())
			{
				TouchControlsController.Instance.ApplyLayout(SettingsManager.Current.Input.TouchLayout);
			}
		}
		Close();
	}

	private void OnCollapsePressed()
	{
		Content.Visible = !Content.Visible;
		UpdateCollapseIcon();
	}

	private void Close()
	{
		SetProcessInput(enable: false);
		Hide();
		QueueFree();
	}

	private void Select(TouchControl control)
	{
		_selected = control;
		UpdateSelectedValues();
		UpdatePanelPosition();
	}

	private void UpdateSelectedValues()
	{
		bool hasSelection = _selected.IsValid();
		SelectedLabel.Text = (hasSelection ? GetControlName(_selected.Id) : "");
		ScaleSlider.SetEnabled(hasSelection);
		OpacitySlider.SetEnabled(hasSelection);
		HideToggle.SetEnabled(hasSelection && _selected.CanBeHidden);
		bool isCustomButton = _selected is TouchActionButton actionButton && actionButton.IsCustomLayoutButton;
		ActionOption.Disabled = !isCustomButton || _actionNames.Count == 0;
		RemoveButton.Disabled = !isCustomButton;
		NudgeLeftButton.Disabled = !hasSelection;
		NudgeRightButton.Disabled = !hasSelection;
		NudgeUpButton.Disabled = !hasSelection;
		NudgeDownButton.Disabled = !hasSelection;
		if (hasSelection)
		{
			_controls.GetDefaultAppearance(_selected.Id, out var defaultScale, out var defaultOpacity);
			ScaleSlider.SetDefaultValue(Mathf.Round(defaultScale * 100f));
			ScaleSlider.SetCurrentValue(Mathf.Round(_selected.GetButtonScale() * 100f), sendNotification: false);
			OpacitySlider.SetDefaultValue(Mathf.Round(defaultOpacity * 100f));
			OpacitySlider.SetCurrentValue(Mathf.Round(_selected.GetButtonOpacity() * 100f), sendNotification: false);
			HideToggle.SetDefaultValue(0);
			HideToggle.SetCurrentValue(_selected.IsHidden ? 1 : 0, sendNotification: false);
			if (_selected is TouchActionButton customButton && customButton.IsCustomLayoutButton)
			{
				int actionIndex = _actionNames.IndexOf(customButton.Action);
				if (actionIndex >= 0)
				{
					ActionOption.Select(actionIndex);
				}
			}
		}
	}

	private void UpdatePanelPosition()
	{
		if (_selected.IsValid())
		{
			Rect2 selectedRect = _selected.GetGlobalRect();
			Rect2 panelRect = Panel.GetGlobalRect();
			if (selectedRect.Intersects(panelRect))
			{
				PanelColumn.Alignment = (BoxContainer.AlignmentMode)((PanelColumn.Alignment == BoxContainer.AlignmentMode.Begin) ? 2 : 0);
				PanelColumn.MoveChild(CollapseButton, (PanelColumn.Alignment == BoxContainer.AlignmentMode.Begin) ? (-1) : 0);
				UpdateCollapseIcon();
			}
		}
	}

	private void UpdateCollapseIcon()
	{
		bool isTop = PanelColumn.Alignment == BoxContainer.AlignmentMode.Begin;
		CollapseIcon.RotationDegrees = ((isTop == Content.Visible) ? (-90f) : 90f);
	}

	private void UpdateSelectionFrame()
	{
		SelectionFrame.Visible = _selected.IsValid();
		if (_selected.IsValid())
		{
			Rect2 rect = _selected.GetGlobalRect().Grow(6f);
			SelectionFrame.GlobalPosition = rect.Position;
			SelectionFrame.Size = rect.Size;
		}
	}

	private void Nudge(Vector2 direction)
	{
		if (_selected.IsValid())
		{
			MoveSelectedTo(_selected.GlobalPosition + direction * 8f);
		}
	}

	private void MoveSelectedTo(Vector2 target)
	{
		Vector2 viewportSize = GetViewport().GetVisibleRect().Size;
		target.X = Mathf.Clamp(target.X, 0f, viewportSize.X - _selected.Size.X);
		target.Y = Mathf.Clamp(target.Y, 0f, viewportSize.Y - _selected.Size.Y);
		_selected.GlobalPosition = target;
	}

	private TouchControl FindControlAt(Vector2 position)
	{
		for (int i = _controls.AllControls.Length - 1; i >= 0; i--)
		{
			TouchControl control = _controls.AllControls[i];
			if (control.IsValid() && control.IsVisibleInTree() && control.GetGlobalRect().HasPoint(position))
			{
				return control;
			}
		}
		return null;
	}

	private static string GetControlName(TouchControlId id)
	{
		return id switch
		{
			TouchControlId.Jump => Localization.TouchJumpText, 
			TouchControlId.Pickaxe => Localization.TouchPickaxeText, 
			TouchControlId.Interact => Localization.TouchInteractText, 
			TouchControlId.Sprint => Localization.TouchSprintText, 
			TouchControlId.Catch => Localization.TouchCatchText, 
			TouchControlId.ThrowFlare => Localization.TouchFlareText, 
			TouchControlId.Emote => Localization.TouchEmoteText, 
			TouchControlId.Pause => Localization.TouchPauseText, 
			TouchControlId.UseItem => Localization.TouchUseText, 
			TouchControlId.DropItem => Localization.TouchDropText, 
			TouchControlId.ItemNext => Localization.TouchNextItemText, 
			TouchControlId.Ping => Localization.TouchPingText, 
			TouchControlId.SpectatePrevious => Localization.TouchSpectatePreviousText, 
			TouchControlId.SpectateNext => Localization.TouchSpectateNextText, 
			_ => "", 
		};
	}
}
