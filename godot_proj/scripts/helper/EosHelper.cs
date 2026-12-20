#define QH_CRASH_REPORTER_ENABLED
using System;

public static class EosHelper
{
	public static void Initialize(string productId, string sandboxId, string deploymentId, string clientId, string clientSecret)
	{
		try
		{
			if (!IsLoginDisabledByArgument() && BuildHelper.IsValid())
			{
				bool login = !Game.IsRunningInEditor;
				EosManager.OnLoginComplete = (Action<bool>)Delegate.Combine(EosManager.OnLoginComplete, (Action<bool>)delegate(bool success)
				{
					Analytics.Track("EosLoginV2", new AnalyticsEosLoginResult(success, GameEntry.IsFirstLaunch, (int)NetworkCheck.Status));
				});
				EosManager.OnSteamLoginComplete = (Action<bool>)Delegate.Combine(EosManager.OnSteamLoginComplete, (Action<bool>)delegate(bool success)
				{
					Analytics.Track("EosSteamLogin", new AnalyticsEosSteamLoginResult(success, GameEntry.IsFirstLaunch, (int)NetworkCheck.Status));
				});
				EosManager.Initialize(new EosConfig
				{
					ProductId = productId,
					SandboxId = sandboxId,
					DeploymentId = deploymentId,
					ClientId = clientId,
					ClientSecret = clientSecret,
					ForceRelay = false,
					IsLobbyEnabled = true,
					TryNativeLogin = true,
					ResetDeviceId = false
				}, login);
			}
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
	}

	public static void UpdateForceRelaySetting()
	{
		EosP2PManager.SetRelayServerControl(SettingsManager.Current.General.EosForceRelay);
	}

	private static bool IsLoginDisabledByArgument()
	{
		return false;
	}
}
