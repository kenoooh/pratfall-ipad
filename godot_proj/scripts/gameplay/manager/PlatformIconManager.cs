using Godot;

[GlobalClass]
public partial class PlatformIconManager : Node
{
	public static PlatformIconManager Instance;

	[Export(PropertyHint.None, "")]
	public Texture2D IconUnknown;

	[Export(PropertyHint.None, "")]
	public Texture2D IconDesktop;

	[Export(PropertyHint.None, "")]
	public Texture2D IconSteam;

	[Export(PropertyHint.None, "")]
	public Texture2D IconPlayStation5;

	[Export(PropertyHint.None, "")]
	public Texture2D IconXbox;

	[Export(PropertyHint.None, "")]
	public Texture2D IconSwitch1;

	[Export(PropertyHint.None, "")]
	public Texture2D IconSwitch2;

	[Export(PropertyHint.None, "")]
	public Texture2D IconNativePlaystation5;

	[Export(PropertyHint.None, "")]
	public Texture2D IconNativeXbox;

	[Export(PropertyHint.None, "")]
	public Texture2D IconNativeSwitch1;

	[Export(PropertyHint.None, "")]
	public Texture2D IconNativeSwitch2;

	public override void _EnterTree()
	{
		Instance = this;
	}

	public bool ShowCrossPlatformIcons()
	{
		if (!Game.IsRunningOnConsole)
		{
			return GamePlatformUser.IsXboxPlatform(Game.Platform.GetPlatform());
		}
		return true;
	}

	public Texture2D GetIconForPlatform(GamePlatformType type)
	{
		if (!ShowCrossPlatformIcons())
		{
			return null;
		}
		if (type == GamePlatformType.WinGdk)
		{
			type = GamePlatformType.Xbox;
		}
		if (GamePlatformUser.IsSamePlatform(type, Game.Platform.GetPlatform()))
		{
			switch (type)
			{
			case GamePlatformType.PlayStation5:
				return IconNativePlaystation5;
			case GamePlatformType.Xbox:
				return IconNativeXbox;
			case GamePlatformType.Switch1:
				return IconNativeSwitch1;
			case GamePlatformType.Switch2:
				return IconNativeSwitch2;
			}
		}
		return type switch
		{
			GamePlatformType.Unknown => IconUnknown, 
			GamePlatformType.Desktop => IconDesktop, 
			GamePlatformType.Steam => IconSteam, 
			GamePlatformType.PlayStation5 => IconPlayStation5, 
			GamePlatformType.Xbox => IconXbox, 
			GamePlatformType.Switch1 => IconSwitch1, 
			GamePlatformType.Switch2 => IconSwitch2, 
			_ => IconUnknown, 
		};
	}
}
