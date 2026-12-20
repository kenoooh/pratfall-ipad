using Godot;

public static class VibrationHelper
{
	private const float PlatformScale = 1f;

	public static void Vibrate(float weak, float strong, float duration)
	{
		if (InputManager.LastInputType == InputType.Gamepad && InputManager.LastDeviceId >= 0)
		{
			float scale = SettingsManager.Current.General.VibrationIntensity * 1f;
			if (!(scale <= 0f))
			{
				Input.StartJoyVibration(InputManager.LastDeviceId, Mathf.Clamp(weak * scale, 0f, 1f), Mathf.Clamp(strong * scale, 0f, 1f), duration);
			}
		}
	}

	public static void VibrateAt(Vector3 position, float maxDistance, float weak, float strong, float duration)
	{
		Player player = Player.LocalPlayer;
		if (player.IsValid())
		{
			float falloff = 1f - player.GlobalPosition.DistanceTo(position) / maxDistance;
			if (!(falloff <= 0f))
			{
				Vibrate(weak * falloff, strong * falloff, duration);
			}
		}
	}
}
