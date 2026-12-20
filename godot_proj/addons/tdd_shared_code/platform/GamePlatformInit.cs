using Godot;

public static class GamePlatformInit
{
	public delegate GamePlatformBase CustomPlatformInitCallback();

	public static CustomPlatformInitCallback OnPlatformInit;

	public static GamePlatformBase GetPlatform()
	{
		GamePlatformBase platform = OnPlatformInit?.Invoke();
		if (platform != null)
		{
			return platform;
		}
		// Port: sem Steam. iOS usa IosGamePlatform; desktop usa DesktopGamePlatform (save em user://).
		// PORT_FORCE_IOS=1 permite testar o caminho mobile no Windows.
		if (OS.HasFeature("ios") || OS.GetEnvironment("PORT_FORCE_IOS") == "1")
		{
			return new IosGamePlatform();
		}
		return new DesktopGamePlatform();
	}
}
