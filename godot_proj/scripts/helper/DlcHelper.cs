using System;

public static class DlcHelper
{
	private static readonly DlcConfig SupporterPackDlcConfig = new DlcConfig
	{
		SteamId = 4327880u,
		GdkId = "9MZBGVHZPR42",
		PsnEntitlementLabel = "0657604123914200",
		Switch2AocIndex = 1
	};

	private static readonly DlcConfig PreorderBonusDlcConfig = new DlcConfig
	{
		GdkId = "9P8RMH5K57SF",
		PsnEntitlementLabel = "PRATFALLPREORDER",
		Switch2AocIndex = 2
	};

	private static readonly PreorderPlatform CurrentPreorderPlatform = PreorderPlatform.None;

	private static int _checkVersion;

	public static bool IsSupporterPackInstalled { get; private set; }

	public static bool IsPreorderBonusInstalled { get; private set; }

	public static bool HasCheckedDlcs { get; private set; }

	public static PreorderPlatform CurrentPlatform => CurrentPreorderPlatform;

	public static bool IsPreorderBonusUnlocked(PreorderPlatform platform)
	{
		if (platform != PreorderPlatform.None && platform == CurrentPreorderPlatform)
		{
			return IsPreorderBonusInstalled;
		}
		return false;
	}

	public static void CheckInstalledDlcs()
	{
		int version = ++_checkVersion;
		bool isFinal = IsPlatformUserReady();
		int pending = ((CurrentPreorderPlatform == PreorderPlatform.None) ? 1 : 2);
		Action onAnswer = delegate
		{
			if (--pending <= 0 && isFinal && version == _checkVersion)
			{
				HasCheckedDlcs = true;
				if (Player.LocalPlayer.IsValid())
				{
					Player.LocalPlayer.PlayerCosmeticsComponent.CheckCosmeticsForUnlocked();
				}
			}
		};
		Game.Platform.IsDlcAvailable(SupporterPackDlcConfig, delegate(bool result)
		{
			IsSupporterPackInstalled = result;
			onAnswer();
		});
		if (CurrentPreorderPlatform != PreorderPlatform.None)
		{
			Game.Platform.IsDlcAvailable(PreorderBonusDlcConfig, delegate(bool result)
			{
				IsPreorderBonusInstalled = result;
				onAnswer();
			});
		}
	}

	private static bool IsPlatformUserReady()
	{
		return true;
	}
}
