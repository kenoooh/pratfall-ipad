using Godot;

public abstract partial class UIViewControllerBase : Node
{
	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public CanvasLayer RootLayer;

	[Export(PropertyHint.None, "")]
	public Control RootControl;

	[Export(PropertyHint.None, "")]
	public Control DefaultFocusControl;

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public bool IsVisibleOnReady;

	[Export(PropertyHint.None, "")]
	public bool OverrideProcessMode = true;

	private ProcessModeEnum _defaultProcessMode;

	public UIViewControllerBase ParentViewController { get; set; }

	public Control LastFocusedControl { get; set; }

	public override void _Ready()
	{
		base._Ready();
		if (OverrideProcessMode)
		{
			base.ProcessMode = ProcessModeEnum.Always;
		}
		_defaultProcessMode = base.ProcessMode;
		if (RootLayer.IsValid())
		{
			RootLayer.Visible = false;
		}
		SetProcess(enable: false);
		if (DefaultFocusControl.IsValid())
		{
			DefaultFocusControl.VisibilityChanged += OnDefaultFocusControlVisibilityChanged;
		}
		if (IsVisibleOnReady)
		{
			Show();
		}
	}

	public virtual void ViewDidAppear()
	{
		ResetFocus();
	}

	public virtual void ViewDidDisappear()
	{
	}

	public virtual void OnUIUpdate(double delta)
	{
	}

	public virtual void OnGuiFocusChanged(Control node)
	{
	}

	public virtual bool ShowAsOverlay()
	{
		return false;
	}

	public virtual UIViewControllerAnimationType GetAnimationType()
	{
		return UIViewControllerAnimationType.Fade;
	}

	private void OnDefaultFocusControlVisibilityChanged()
	{
		CallDeferred(MethodName.RestoreFocusIfLost);
	}

	private void RestoreFocusIfLost()
	{
		if (this.IsValid() && DefaultFocusControl.IsValid() && IsVisible() && DefaultFocusControl.IsVisibleInTree() && !GetViewport().GuiGetFocusOwner().IsValid())
		{
			ResetFocus();
		}
	}

	public void ResetFocus()
	{
		if (LastFocusedControl.IsValid())
		{
			LastFocusedControl.GrabFocus();
		}
		else if (DefaultFocusControl.IsValid())
		{
			DefaultFocusControl.GrabFocus();
		}
	}

	public virtual void Show()
	{
		if (!IsVisible())
		{
			base.ProcessMode = _defaultProcessMode;
			UIViewControllerManager.Instance.ShowViewController(this, GetAnimationType());
		}
	}

	public virtual void Hide()
	{
		if (IsVisible())
		{
			base.ProcessMode = ProcessModeEnum.Disabled;
			UIViewControllerManager.Instance.HideViewController(this, GetAnimationType());
		}
	}

	public bool IsVisible()
	{
		if (RootLayer.IsValid())
		{
			return RootLayer.IsVisible();
		}
		return false;
	}
}
