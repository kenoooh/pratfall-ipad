#define INCLUDE_LOGGING
using Godot;

public class GeneralSettings
{
	private static readonly GeneralSettings _defaults = new GeneralSettings();

	public static GeneralSettings Defaults => _defaults;

	[Export(PropertyHint.None, "")]
	public LobbyVisibilityMode LobbyVisibility { get; set; } = LobbyVisibilityMode.Friends;

	[Export(PropertyHint.None, "")]
	public bool AllowCrossplay { get; set; } = true;

	[Export(PropertyHint.None, "")]
	public bool EosForceRelay { get; set; }

	[Export(PropertyHint.None, "")]
	public string Locale { get; set; } = LocalizationManager.GetComputerLanguage();

	[Export(PropertyHint.None, "")]
	public bool UseMetricUnits { get; set; } = Helper.IsMetricRegion();

	[Export(PropertyHint.None, "")]
	public float CameraFov { get; set; } = 80f;

	[Export(PropertyHint.None, "")]
	public float ScreenshakeIntensity { get; set; } = 1f;

	[Export(PropertyHint.None, "")]
	public float VibrationIntensity { get; set; } = 1f;

	[Export(PropertyHint.None, "")]
	public NameTagSize NameTagSize { get; set; } = NameTagSize.Medium;

	[Export(PropertyHint.None, "")]
	public ButtonPromptStyle ButtonPromptStyle { get; set; }

	[Export(PropertyHint.None, "")]
	public bool IsAnalyticsEnabled { get; set; }

	public void Apply(bool isInitialApply = false)
	{
		ApplyAllowCrossplay();
		ApplyEosForceRelay();
		ApplyLanguage();
		ApplyDataCollection();
		ApplyLobbyVisibility();
		ApplyButtonPromptStyle();
	}

	public void ApplyAllowCrossplay()
	{
		Network.SetCrossplayAllowed(AllowCrossplay);
	}

	public void ApplyEosForceRelay()
	{
		EosHelper.UpdateForceRelaySetting();
	}

	public void ApplyDataCollection()
	{
		CrashReporter.SetEnabled(IsAnalyticsEnabled);
		if (IsAnalyticsEnabled)
		{
			CrashReporter.Initialize();
		}
		else
		{
			CrashReporter.Shutdown();
		}
		Analytics.SetEnabled(IsAnalyticsEnabled);
		if (IsAnalyticsEnabled)
		{
			CrashReporter.SetUserId(Analytics.UserId);
		}
		Log.Always($"Data collection is enabled: {IsAnalyticsEnabled}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\settings\\general\\GeneralSettings.cs", 102);
	}

	public void ApplyLanguage()
	{
		if (!LocalizationManager.Instance.IsLocaleAvailable(Locale))
		{
			Locale = "en";
		}
		TranslationServer.SetLocale(Locale);
	}

	public void ApplyLobbyVisibility()
	{
		if (Network.LobbyManager == null)
		{
			return;
		}
		Network.LobbyManager.UpdateLobbyVisibility(GetLobbyVisibility(), delegate(bool success)
		{
			if (!success && Network.LobbyManager.IsInLobby)
			{
				Log.Error("Failed to update lobby visibility", null, "C:\\Dev\\pratfall\\Project\\scripts\\settings\\general\\GeneralSettings.cs", 117);
			}
		});
	}

	public void ApplyButtonPromptStyle()
	{
		switch (ButtonPromptStyle)
		{
		case ButtonPromptStyle.Auto:
			InputManager.OverrideInputSource = InputSource.None;
			break;
		case ButtonPromptStyle.Style1:
			InputManager.OverrideInputSource = InputSource.Xbox;
			break;
		case ButtonPromptStyle.Style2:
			InputManager.OverrideInputSource = InputSource.DualSense;
			break;
		case ButtonPromptStyle.Style3:
			InputManager.OverrideInputSource = InputSource.DualShock;
			break;
		case ButtonPromptStyle.Style4:
			InputManager.OverrideInputSource = InputSource.Switch;
			break;
		case ButtonPromptStyle.Style5:
			InputManager.OverrideInputSource = InputSource.SteamDeck;
			break;
		case ButtonPromptStyle.KeyboardAndMouse:
			InputManager.OverrideInputSource = InputSource.Keyboard;
			break;
		}
	}

	public static NetworkLobbyVisibility GetLobbyVisibility()
	{
		return SettingsManager.Current.General.LobbyVisibility switch
		{
			LobbyVisibilityMode.InviteOnly => NetworkLobbyVisibility.Private, 
			LobbyVisibilityMode.Friends => NetworkLobbyVisibility.FriendsOnly, 
			LobbyVisibilityMode.Public => NetworkLobbyVisibility.Public, 
			_ => NetworkLobbyVisibility.FriendsOnly, 
		};
	}
}
