using Godot;

public abstract partial class UIControlBase : MarginContainer
{
	public bool IsEnabled { get; private set; } = true;

	protected virtual bool SetFocusModeOnEnabled => true;

	public override void _EnterTree()
	{
		base._EnterTree();
		base.MouseEntered += OnMouseEntered;
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		base.MouseEntered -= OnMouseEntered;
	}

	private void OnMouseEntered()
	{
		if (IsEnabled)
		{
			GrabFocusOnHover();
		}
	}

	protected void GrabFocusOnHover()
	{
		if (!Game.IsRunningOnMobile || InputManager.LastInputType != InputType.Touch)
		{
			GrabFocus();
		}
	}

	public virtual void ApplyDefaultValue()
	{
	}

	public virtual void SetEnabled(bool enabled)
	{
		IsEnabled = enabled;
		if (SetFocusModeOnEnabled)
		{
			base.FocusMode = (FocusModeEnum)(enabled ? 2 : 0);
		}
	}

	public void SetAlpha(float alpha)
	{
		if (!IsEnabled)
		{
			alpha *= 0.5f;
		}
		Color color = base.Modulate;
		color.A = alpha;
		base.Modulate = color;
	}
}
