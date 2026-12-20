using System;
using System.Collections.Generic;
using Godot;

public partial class UIViewControllerManager : Node
{
	public static UIViewControllerManager Instance;

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public double FadeDuration = 0.2;

	private readonly TaskQueue _tasks = new TaskQueue(TaskQueueUpdateMode.Call);

	private readonly Stack<UIViewControllerBase> _viewControllerStack = new Stack<UIViewControllerBase>(8);

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
		base.ProcessMode = ProcessModeEnum.Always;
		GetTree().NodeAdded += OnNodeAdded;
		GetViewport().GuiFocusChanged += OnGuiFocusChanged;
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		GetTree().NodeAdded -= OnNodeAdded;
		GetViewport().GuiFocusChanged -= OnGuiFocusChanged;
	}

	private void OnNodeAdded(Node node)
	{
		if (node.IsValid() && !(node.GetType() != typeof(Button)) && node is Button button && button.FocusMode == Control.FocusModeEnum.All)
		{
			RegisterFocusOnMouseEntered(button);
		}
	}

	private static void RegisterFocusOnMouseEntered(Button button)
	{
		Action onMouseEntered = delegate
		{
			if (!Game.IsRunningOnMobile || InputManager.LastInputType != InputType.Touch)
			{
				button.GrabFocus();
			}
		};
		button.MouseEntered += onMouseEntered;
		button.TreeExiting += delegate
		{
			button.MouseEntered -= onMouseEntered;
		};
	}

	private void OnGuiFocusChanged(Control node)
	{
		UIViewControllerBase currentViewController = GetTopViewController();
		if (currentViewController.IsValid() && currentViewController.IsVisible())
		{
			if (InputManager.IsInputSourceGamepad(InputManager.LastInputSource))
			{
				UISoundManager.Instance.Play(UISoundType.Hover);
			}
			currentViewController.LastFocusedControl = node;
			currentViewController.OnGuiFocusChanged(node);
		}
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		UIViewControllerBase currentViewController = GetTopViewController();
		if (currentViewController.IsValid() && currentViewController.IsVisible())
		{
			currentViewController.OnUIUpdate(delta);
		}
		if (_tasks.Count > 0)
		{
			_tasks.UpdateQueue(delta);
		}
	}

	public void ShowViewController(UIViewControllerBase viewController, UIViewControllerAnimationType animationType)
	{
		UIViewControllerBase currentViewController = GetTopViewController();
		if (!viewController.ShowAsOverlay() && currentViewController.IsValid())
		{
			SetViewControllerVisible(currentViewController, visible: false, animationType);
		}
		viewController.ParentViewController = currentViewController;
		SetViewControllerVisible(viewController, visible: true, animationType);
		_viewControllerStack.Push(viewController);
	}

	public void HideViewController(UIViewControllerBase viewController, UIViewControllerAnimationType animationType)
	{
		viewController.ParentViewController = null;
		SetViewControllerVisible(viewController, visible: false, animationType);
		if (_viewControllerStack.Count > 0)
		{
			_viewControllerStack.Pop();
		}
		UIViewControllerBase previousViewController = GetTopViewController();
		if (previousViewController.IsValid())
		{
			if (!viewController.ShowAsOverlay())
			{
				SetViewControllerVisible(previousViewController, visible: true, animationType);
			}
			else
			{
				previousViewController.ResetFocus();
			}
		}
	}

	public void ClearStack()
	{
		_viewControllerStack.Clear();
	}

	public UIViewControllerBase GetTopViewController()
	{
		if (_viewControllerStack.Count == 0)
		{
			return null;
		}
		return _viewControllerStack.Peek();
	}

	private void SetViewControllerVisible(UIViewControllerBase viewController, bool visible, UIViewControllerAnimationType animationType)
	{
		if (viewController.RootControl.IsValid() && animationType == UIViewControllerAnimationType.Fade)
		{
			if (visible)
			{
				viewController.RootLayer.Visible = true;
				viewController.RootControl.Modulate = Colors.Transparent;
				viewController.SetProcess(enable: true);
				viewController.ViewDidAppear();
				_tasks.Add(CommonTasks.FadeIn(viewController.RootControl, FadeDuration));
			}
			else
			{
				viewController.RootLayer.Visible = false;
				viewController.RootControl.Modulate = Colors.White;
				viewController.SetProcess(enable: false);
				viewController.ViewDidDisappear();
				_tasks.Add(CommonTasks.FadeOut(viewController.RootControl, FadeDuration));
			}
		}
		else
		{
			viewController.RootLayer.Visible = visible;
			viewController.SetProcess(visible);
			if (visible)
			{
				viewController.ViewDidAppear();
			}
			else
			{
				viewController.ViewDidDisappear();
			}
		}
	}
}
