using System;
using Godot;

// Plataforma iOS escrita para o port (a implementacao original foi compilada fora no build Windows).
// Reaproveita DesktopGamePlatform: save data em user:// via SaveDataManager.
public class IosGamePlatform : DesktopGamePlatform
{
	public override GamePlatformType GetPlatform()
	{
		return GamePlatformType.iOS;
	}

	public override string GetPlatformName()
	{
		return "iOS";
	}

	public override bool IsMobile()
	{
		return true;
	}

	public override bool IsSupportingTouchInput()
	{
		return true;
	}

	public override bool UseThreadedResourceLoading()
	{
		return true;
	}

	public override bool UseDynamicResolutionByDefault()
	{
		return true;
	}

	public override bool HasHighFrameRateOption()
	{
		return true;
	}

	public override bool IsHighFrameRateSupported()
	{
		return true;
	}

	public override bool SetHighFrameRate(bool enabled)
	{
		Engine.MaxFps = enabled ? 120 : 60;
		return true;
	}

	public override GamePlatformUser GetUser()
	{
		return new GamePlatformUser
		{
			Name = System.Environment.UserName,
			Platform = GamePlatformType.iOS
		};
	}
}
