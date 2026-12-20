using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
public partial class MenuDogAnimationsComponent : Node3D, ILifecycleHandler
{
	public static MenuDogAnimationsComponent Instance;

	[Export(PropertyHint.None, "")]
	public AnimationTree DogAnimationTree;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D HeartParticles;

	[Export(PropertyHint.None, "")]
	public LookAtMousePositionComponent LookAtMousePosition;

	[Export(PropertyHint.None, "")]
	public AudioClip SwitchedToHappySound;

	[Export(PropertyHint.None, "")]
	public float HappySoundCooldown = 1f;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer HappyAudioPlayer;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer SadAudioPlayer;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer PetAudioPlayer;

	private static readonly StringName Condition_Idle = new StringName("parameters/conditions/idle");

	private static readonly StringName Condition_Happy = new StringName("parameters/conditions/happy");

	private static readonly StringName Condition_Sad = new StringName("parameters/conditions/sad");

	private static readonly StringName Condition_Pet = new StringName("parameters/conditions/pet");

	private Vector2 _lastMousePosition = Vector2.Zero;

	private Vector2 _lastControllerPetPosition = Vector2.Zero;

	private DogAnimationState _lastDogAnimationState;

	private DogAnimationState _lastNotPetAnimation;

	private float _mouseVelocity;

	private double _lastHappySoundPlayTime;

	public void OnReady()
	{
		Instance = this;
	}

	public void OnStart()
	{
		PlayAnimation(DogAnimationState.Idle);
	}

	public override void _Process(double delta)
	{
		if (!MainMenuUIViewController.Instance.IsVisible())
		{
			if (HappyAudioPlayer.IsPlaying())
			{
				HappyAudioPlayer.Stop();
			}
			if (SadAudioPlayer.IsPlaying())
			{
				SadAudioPlayer.Stop();
			}
			if (PetAudioPlayer.IsPlaying())
			{
				PetAudioPlayer.Stop();
			}
			return;
		}
		Vector2 petController = Input.GetVector(InputActions.LookLeft, InputActions.LookRight, InputActions.LookUp, InputActions.LookDown);
		bool isPettingWithController = false;
		if (!petController.IsEqualApprox(_lastControllerPetPosition))
		{
			_lastControllerPetPosition = petController;
			_mouseVelocity = 10000f;
			PlayAnimation(DogAnimationState.Pet);
			isPettingWithController = true;
		}
		Vector2 mousePosition = GetViewport().GetMousePosition();
		if (_lastDogAnimationState == DogAnimationState.Pet && !mousePosition.IsEqualApprox(_lastMousePosition) && delta > 0.0)
		{
			_mouseVelocity += (float)((double)(_lastMousePosition - mousePosition).Length() / delta);
			_lastMousePosition = mousePosition;
		}
		else if (!isPettingWithController)
		{
			_mouseVelocity *= 0.9f;
		}
		if (_mouseVelocity > 0.01f)
		{
			HeartParticles.Emitting = true;
			LookAtMousePosition.LookForward = InputManager.LastInputType == InputType.Gamepad;
			return;
		}
		HeartParticles.Emitting = false;
		LookAtMousePosition.LookForward = false;
		if (_lastDogAnimationState == DogAnimationState.Pet && InputManager.LastInputType == InputType.Gamepad)
		{
			PlayAnimation(_lastNotPetAnimation);
		}
	}

	public void PlayAnimation(DogAnimationState state)
	{
		if (_lastDogAnimationState != state)
		{
			_lastDogAnimationState = state;
			if (state == DogAnimationState.Happy && (double)Time.GetTicksMsec() - _lastHappySoundPlayTime > (double)(HappySoundCooldown * 1000f))
			{
				_lastHappySoundPlayTime = Time.GetTicksMsec();
				SwitchedToHappySound.Play();
			}
		}
		if ((state == DogAnimationState.Happy) & !HappyAudioPlayer.IsPlaying())
		{
			HappyAudioPlayer.Play();
		}
		if ((state != DogAnimationState.Happy) & HappyAudioPlayer.IsPlaying())
		{
			HappyAudioPlayer.Stop();
		}
		if ((state == DogAnimationState.Sad) & !SadAudioPlayer.IsPlaying())
		{
			SadAudioPlayer.Play();
		}
		if ((state != DogAnimationState.Sad) & SadAudioPlayer.IsPlaying())
		{
			SadAudioPlayer.Stop();
		}
		if (state == DogAnimationState.Pet && !PetAudioPlayer.IsPlaying())
		{
			PetAudioPlayer.Play();
		}
		if (state != DogAnimationState.Pet && PetAudioPlayer.IsPlaying())
		{
			PetAudioPlayer.Stop();
		}
		if (state != DogAnimationState.Pet)
		{
			_lastNotPetAnimation = state;
		}
		if (DogAnimationTree.IsValid())
		{
			DogAnimationTree.Set(Condition_Idle, state == DogAnimationState.Idle);
			DogAnimationTree.Set(Condition_Happy, state == DogAnimationState.Happy);
			DogAnimationTree.Set(Condition_Sad, state == DogAnimationState.Sad);
			DogAnimationTree.Set(Condition_Pet, state == DogAnimationState.Pet);
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
