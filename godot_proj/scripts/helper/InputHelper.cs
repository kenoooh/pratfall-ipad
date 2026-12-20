using Godot;

public static class InputHelper
{
	private const float StickOuterDeadzone = 0.95f;

	private const float AccelerationStickThreshold = 0.9f;

	private const float AccelerationDelayMsec = 150f;

	private const float AccelerationRampMsec = 400f;

	private const float AccelerationMaxBoost = 1.8f;

	private static ulong _lookStickOutSinceMsec;

	public static Vector2 GetMovementInput()
	{
		return ApplyOuterDeadzone(Input.GetVector(InputActions.MoveLeft, InputActions.MoveRight, InputActions.MoveBackward, InputActions.MoveForward));
	}

	private static Vector2 ApplyOuterDeadzone(Vector2 stick)
	{
		return (stick / 0.95f).LimitLength();
	}

	public static Vector2 GetMovementStickScreen()
	{
		return Input.GetVector(InputActions.MoveLeft, InputActions.MoveRight, InputActions.MoveForward, InputActions.MoveBackward);
	}

	public static Vector2 GetLookInput()
	{
		return ShapeStickLook(ApplyOuterDeadzone(Input.GetVector(InputActions.LookLeft, InputActions.LookRight, InputActions.LookUp, InputActions.LookDown)));
	}

	private static Vector2 ShapeStickLook(Vector2 look)
	{
		InputSettings settings = SettingsManager.Current.Input;
		float length = look.Length();
		if (settings.CameraResponse == CameraResponseCurve.Exponential)
		{
			look *= length;
		}
		look.Y *= settings.VerticalCameraSensitivity;
		if (!settings.CameraAcceleration || length < 0.9f)
		{
			_lookStickOutSinceMsec = 0uL;
			return look;
		}
		ulong now = Time.GetTicksMsec();
		if (_lookStickOutSinceMsec == 0L)
		{
			_lookStickOutSinceMsec = now;
		}
		float ramp = Mathf.Clamp(((float)(now - _lookStickOutSinceMsec) - 150f) / 400f, 0f, 1f);
		look.X *= 1f + 0.79999995f * ramp;
		return look;
	}

	public static Vector2 ConsumeJoyConMouseLook()
	{
		return Vector2.Zero;
	}

	public static float GetLookSensitivity()
	{
		return SettingsManager.Current.Input.GamepadCameraSensitivity;
	}

	public static bool IsJumpActionPressed()
	{
		return Input.IsActionJustPressed(InputActions.Jump);
	}

	public static bool IsTrailerCameraActive()
	{
		return false;
	}

	public static bool IsUsePickaxeActionPressed()
	{
		if (IsTrailerCameraActive())
		{
			return false;
		}
		return Input.IsActionPressed(InputActions.UsePickaxe);
	}

	public static bool IsThrowFlareActionPressed()
	{
		if (IsTrailerCameraActive())
		{
			return false;
		}
		return Input.IsActionJustPressed(InputActions.ThrowFlare);
	}

	public static bool IsInteractActionPressed()
	{
		if (IsTrailerCameraActive())
		{
			return false;
		}
		return Input.IsActionPressed(InputActions.Interact);
	}

	public static bool IsSprintToggleActive()
	{
		return Input.IsActionJustPressed(InputActions.SprintToggle);
	}

	public static bool IsTouchSprintActive()
	{
		return false;
	}

	public static void ResetTouchSprint()
	{
	}

	public static bool IsPauseActionPressed()
	{
		return Input.IsActionJustPressed(InputActions.TogglePauseMenu);
	}
}
