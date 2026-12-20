using Godot;

[GlobalClass]
public partial class RepeatingInputManager : Node
{
	private float _uiTimerDown;

	private float _uiTimerLeft;

	private float _uiTimerRight;

	private float _uiTimerUp;

	private float _uiTimerDelayCurrent;

	private float _uiTimerDelay = 0.1f;

	private float _uiTimerDelayMin = 0.01f;

	private float _uiTimerDelayReduction = 0.02f;

	private float _uiTimerInitialDelay = 0.4f;

	public override void _Process(double delta)
	{
		base._Process(delta);
		HandleRepeatingInput(InputActions.UiLeft, Side.Left, allowSlider: true, -1f, ref _uiTimerLeft, (float)delta);
		HandleRepeatingInput(InputActions.UiRight, Side.Right, allowSlider: true, 1f, ref _uiTimerRight, (float)delta);
		HandleRepeatingInput(InputActions.UiUp, Side.Top, allowSlider: false, 0f, ref _uiTimerUp, (float)delta);
		HandleRepeatingInput(InputActions.UiDown, Side.Bottom, allowSlider: false, 0f, ref _uiTimerDown, (float)delta);
	}

	private void HandleRepeatingInput(StringName input, Side side, bool allowSlider, float direction, ref float timer, float delta)
	{
		if (Input.IsActionJustPressed(input))
		{
			timer = _uiTimerInitialDelay;
			_uiTimerDelayCurrent = _uiTimerDelay;
		}
		if (!Input.IsActionPressed(input))
		{
			return;
		}
		timer -= delta;
		_uiTimerDelayCurrent -= _uiTimerDelayReduction * delta;
		_uiTimerDelayCurrent = Mathf.Max(_uiTimerDelayCurrent, _uiTimerDelayMin);
		if (!(timer <= 0f))
		{
			return;
		}
		timer = _uiTimerDelayCurrent;
		Control focused = GetViewport().GuiGetFocusOwner();
		if (!focused.IsValid())
		{
			return;
		}
		if (allowSlider && focused is SliderUIControl slider)
		{
			slider.InjectInput(direction);
			return;
		}
		Control next = focused.FindValidFocusNeighbor(side);
		if (next.IsValid())
		{
			next.GrabFocus();
		}
	}
}
