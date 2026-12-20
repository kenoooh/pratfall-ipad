using Godot;

[GlobalClass]
public partial class MainMenuDogAnimationController : Node
{
	[Export(PropertyHint.None, "")]
	public Button HostButton;

	[Export(PropertyHint.None, "")]
	public Button LocalButton;

	[Export(PropertyHint.None, "")]
	public Button JoinButton;

	[Export(PropertyHint.None, "")]
	public Button QuitButton;

	[Export(PropertyHint.None, "")]
	public Control PetControl;

	[Export(PropertyHint.None, "")]
	public Control PetIcon;

	[Export(PropertyHint.None, "")]
	public float PetDistance = 300f;

	private DogAnimationState _lastDogAnimationState;

	private Vector2 _lastControllerPetPosition;

	private float _petAmount;

	public override void _EnterTree()
	{
		base._EnterTree();
		GetViewport().GuiFocusChanged += OnGuiFocusChanged;
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		GetViewport().GuiFocusChanged -= OnGuiFocusChanged;
	}

	private void OnGuiFocusChanged(Control node)
	{
		if (InputManager.LastInputType == InputType.Gamepad)
		{
			if (node == HostButton || node == LocalButton)
			{
				PlayDogAnimation(DogAnimationState.Happy);
			}
			else if (node == QuitButton)
			{
				PlayDogAnimation(DogAnimationState.Sad);
			}
			else
			{
				PlayDogAnimation(DogAnimationState.Idle);
			}
		}
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		if (!MainMenuUIViewController.Instance.IsVisible())
		{
			return;
		}
		if (InputManager.LastInputType == InputType.Gamepad)
		{
			Vector2 petController = Input.GetVector(InputActions.LookLeft, InputActions.LookRight, InputActions.LookUp, InputActions.LookDown);
			if (!petController.IsEqualApprox(_lastControllerPetPosition))
			{
				_lastControllerPetPosition = petController;
				PetIcon.Visible = true;
				Control parent = PetIcon.GetParentControl();
				PetIcon.Position = petController * PetDistance + parent.Size * 0.5f - PetIcon.PivotOffsetRatio * PetIcon.Size;
				_petAmount = 1000f;
			}
		}
		if (_petAmount > 0.01f)
		{
			_petAmount *= 0.9f;
			PetIcon.Visible = _petAmount > 0.01f;
		}
		else
		{
			PetIcon.Visible = false;
		}
		if (InputManager.LastInputType != InputType.Gamepad)
		{
			Vector2 mousePosition = GetViewport().GetMousePosition();
			if (HostButton.GetGlobalRect().HasPoint(mousePosition) || LocalButton.GetGlobalRect().HasPoint(mousePosition) || JoinButton.GetGlobalRect().HasPoint(mousePosition))
			{
				PlayDogAnimation(DogAnimationState.Happy);
			}
			else if (QuitButton.GetGlobalRect().HasPoint(mousePosition))
			{
				PlayDogAnimation(DogAnimationState.Sad);
			}
			else if (PetControl.GetGlobalRect().HasPoint(mousePosition))
			{
				PlayDogAnimation(DogAnimationState.Pet);
			}
			else
			{
				PlayDogAnimation(DogAnimationState.Idle);
			}
		}
	}

	private void PlayDogAnimation(DogAnimationState state)
	{
		if (MenuDogAnimationsComponent.Instance.IsValid() && _lastDogAnimationState != state)
		{
			_lastDogAnimationState = state;
			MenuDogAnimationsComponent.Instance.PlayAnimation(state);
		}
	}
}
