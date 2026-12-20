#define QH_CRASH_REPORTER_ENABLED
using System;
using Godot;

[GlobalClass]
public partial class OptionsUIViewController : UIViewControllerBase
{
	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public ColorRect Background;

	[Export(PropertyHint.None, "")]
	public TabBar TabBar;

	[Export(PropertyHint.None, "")]
	public OptionsContentUIViewBase[] TabBarItems;

	[Export(PropertyHint.None, "")]
	public ButtonPromptControl ResetCategoryButtonPrompt;

	[Export(PropertyHint.None, "")]
	public ButtonPromptControl BackButtonPrompt;

	[Export(PropertyHint.None, "")]
	public Control ShowGamepadControl;

	[Export(PropertyHint.None, "")]
	public Control ShowKeyboardControl;

	private InputSource _lastInputSource;

	private int _currentTabIndex;

	private UIControlBase _currentControl;

	private Control _currentNode;

	public override void _EnterTree()
	{
		base._EnterTree();
		InputManager.OnLastInputSourceChanged = (Action<InputSource>)Delegate.Combine(InputManager.OnLastInputSourceChanged, new Action<InputSource>(OnLastInputSourceChanged));
		if (ResetCategoryButtonPrompt.IsValid())
		{
			ButtonPromptControl resetCategoryButtonPrompt = ResetCategoryButtonPrompt;
			resetCategoryButtonPrompt.OnButtonPressed = (Action<ButtonPromptControl>)Delegate.Combine(resetCategoryButtonPrompt.OnButtonPressed, new Action<ButtonPromptControl>(OnResetCategoryButtonPressed));
		}
		if (BackButtonPrompt.IsValid())
		{
			ButtonPromptControl backButtonPrompt = BackButtonPrompt;
			backButtonPrompt.OnButtonPressed = (Action<ButtonPromptControl>)Delegate.Combine(backButtonPrompt.OnButtonPressed, new Action<ButtonPromptControl>(OnButtonPressed));
		}
	}

	public override void _Ready()
	{
		base._Ready();
		OptionsContentUIViewBase[] tabBarItems = TabBarItems;
		foreach (OptionsContentUIViewBase obj in tabBarItems)
		{
			obj.Visible = false;
			obj.OptionsViewController = this;
		}
		UpdateInputChange();
	}

	public override void ViewDidAppear()
	{
		base.ViewDidAppear();
		TabBar.SetCurrentTab(_currentTabIndex);
		TouchScrollHelper.EnableDragScroll(this);
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		InputManager.OnLastInputSourceChanged = (Action<InputSource>)Delegate.Remove(InputManager.OnLastInputSourceChanged, new Action<InputSource>(OnLastInputSourceChanged));
		if (BackButtonPrompt.IsValid())
		{
			ButtonPromptControl backButtonPrompt = BackButtonPrompt;
			backButtonPrompt.OnButtonPressed = (Action<ButtonPromptControl>)Delegate.Remove(backButtonPrompt.OnButtonPressed, new Action<ButtonPromptControl>(OnButtonPressed));
		}
	}

	private void OnLastInputSourceChanged(InputSource source)
	{
		if (IsVisible())
		{
			TouchScrollHelper.EnableDragScroll(this);
		}
	}

	private void OnResetCategoryButtonPressed(ButtonPromptControl prompt)
	{
		ShowResetAllDialog();
	}

	private void OnButtonPressed(ButtonPromptControl prompt)
	{
		CloseOptionsUI();
	}

	public void CloseOptionsUI()
	{
		WaitFrameJob.Create(delegate
		{
			if (this.IsValid())
			{
				Hide();
			}
		}, 1uL);
	}

	public override void OnGuiFocusChanged(Control node)
	{
		base.OnGuiFocusChanged(node);
		if (node is UIControlBase control)
		{
			_currentControl = control;
			OptionsContentUIViewBase currentTab = GetActiveTabView();
			if (currentTab.IsValid() && currentTab.IsAncestorOf(node))
			{
				currentTab.LastFocusedControl = node;
				currentTab.OnGuiFocusChanged(node);
			}
		}
		else
		{
			_currentControl = null;
		}
		_currentNode = node;
	}

	public override void OnUIUpdate(double delta)
	{
		base.OnUIUpdate(delta);
		if (!InputManager.IsCursorVisible)
		{
			return;
		}
		if (Input.IsActionJustPressed(InputActions.UiTabNext))
		{
			int currentTabIndex = _currentTabIndex;
			currentTabIndex = (currentTabIndex + 1) % TabBar.TabCount;
			TabBar.SetCurrentTab(currentTabIndex);
		}
		if (Input.IsActionJustPressed(InputActions.UiTabPrev))
		{
			int currentTabIndex2 = _currentTabIndex;
			currentTabIndex2 = (currentTabIndex2 - 1 + TabBar.TabCount) % TabBar.TabCount;
			TabBar.SetCurrentTab(currentTabIndex2);
		}
		if (Input.IsActionJustPressed(InputActions.UiResetOption))
		{
			if (_currentControl.IsValid())
			{
				_currentControl.ApplyDefaultValue();
				UISoundManager.Instance.Play(UISoundType.Click);
			}
			else if (_currentNode.IsValid() && _currentNode is InputRemappingButton button)
			{
				button.ApplyDefaultValue();
				UISoundManager.Instance.Play(UISoundType.Click);
			}
		}
		if (Input.IsActionJustPressed(InputActions.UiResetCategoryOption))
		{
			ShowResetAllDialog();
		}
		OptionsContentUIViewBase currentTab = GetActiveTabView();
		if (currentTab.IsValid())
		{
			try
			{
				currentTab.OnUIUpdate(delta);
			}
			catch (Exception exception)
			{
				CrashReporter.CaptureException(exception);
			}
		}
		UpdateInputChange();
	}

	public override void _Input(InputEvent inputEvent)
	{
		base._Input(inputEvent);
		if (!IsVisible() || !InputManager.IsCursorVisible || !inputEvent.IsActionPressed(InputActions.UiCancel))
		{
			return;
		}
		WaitFrameJob.Create(delegate
		{
			if (this.IsValid())
			{
				GetViewport().SetInputAsHandled();
				Hide();
			}
		}, 1uL);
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
			if (InputManager.IsInputSourceKeyboardOrMouse(inputSource) || InputManager.IsInputSourceTouch(inputSource))
			{
				ShowGamepadControl.Visible = false;
				ShowKeyboardControl.Visible = true;
			}
		}
	}

	public void SetTabActive(int index)
	{
		OptionsContentUIViewBase currentTabView = GetActiveTabView();
		if (currentTabView.IsValid() && currentTabView.IsVisible())
		{
			currentTabView.Visible = false;
			currentTabView.OnViewDidDisappear();
		}
		_currentTabIndex = index;
		currentTabView = GetActiveTabView();
		if (currentTabView.IsValid())
		{
			currentTabView.Visible = true;
			currentTabView.OnViewDidAppear();
		}
	}

	private OptionsContentUIViewBase GetActiveTabView()
	{
		return TabBarItems[_currentTabIndex];
	}

	private void ShowResetAllDialog()
	{
		OptionsContentUIViewBase tabView = GetActiveTabView();
		if (!tabView.IsValid() || !tabView.IsResetCategoryEnabled())
		{
			return;
		}
		DialogUIShowOptions options = new DialogUIShowOptions
		{
			Title = Localization.DialogResetSettingsCategoryTitleText,
			Message = Localization.DialogResetSettingsCategoryText,
			OkButtonText = Localization.DialogYesText,
			CancelButtonText = Localization.DialogNoText
		};
		DialogUIViewController.Instance.Show(options, delegate(bool result)
		{
			if (result)
			{
				tabView.FindChildrenRecursive(delegate(UIControlBase control)
				{
					if (control.IsValid())
					{
						control.ApplyDefaultValue();
					}
				});
				tabView.OnResetCategory();
				UISoundManager.Instance.Play(UISoundType.Click);
				SettingsManager.SaveSettings();
			}
		});
	}

	private void ApplySettings()
	{
		SettingsManager.SaveSettings();
	}
}
