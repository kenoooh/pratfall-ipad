#if !IOS && !DISABLE_STEAMWORKS
using System;
using System.Collections.Generic;
using Godot;
using Steamworks;

public class SteamGamePlatform : DesktopGamePlatform
{
	private SteamUpdater _updater;

	private SteamAchievementsManager _achievementsManager;

	private bool _hasUser;

	private GamePlatformUser _user;

	private Dictionary<uint, bool> _dlcCache;

	public override bool Init()
	{
		base.Init();
		if (SteamClient.RestartAppIfNecessary(Game.Config.Steam.AppId))
		{
			return false;
		}
		_achievementsManager = new SteamAchievementsManager();
		try
		{
			SteamClient.Init(Game.Config.Steam.AppId, asyncCallbacks: false);
		}
		catch
		{
		}
		if (!SteamClient.IsValid)
		{
			Game.QuitImmediately(1);
			return false;
		}
		Steam.Setup();
		_updater = new SteamUpdater();
		_updater.Name = new StringName("SteamUpdater");
		Game.RootNode.AddChild(_updater, forceReadableName: false, Node.InternalMode.Disabled);
		Log.Always($"Steam initialized with AppId: {SteamClient.AppId}", Log.LogLevel.Info, "[color=brown]Steam[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\platform\\steam\\SteamGamePlatform.cs", 81);
		return true;
	}

	public override void Shutdown()
	{
		base.Shutdown();
		Steam.Shutdown();
		if (SteamClient.IsValid)
		{
			SteamClient.Shutdown();
		}
		if (_updater.IsValid())
		{
			_updater.QueueFree();
		}
	}

	public override GamePlatformType GetPlatform()
	{
		return GamePlatformType.Steam;
	}

	public override string GetPlatformName()
	{
		return "Steam";
	}

	public override bool IsHandheld()
	{
		return Steam.IsRunningOnSteamDeck();
	}

	public override bool IsSupportingAchievements()
	{
		return true;
	}

	public override void UnlockAchievement(Achievement achievement, Action<bool> onComplete = null)
	{
		bool result = _achievementsManager.UnlockAchievement(achievement);
		onComplete?.Invoke(result);
	}

	public override void UpdateAchievementProgress(Achievement achievement, int current, int max, Action<bool> onComplete = null)
	{
		bool result = _achievementsManager.UpdateAchievementProgress(achievement, current, max);
		onComplete?.Invoke(result);
	}

	public override void IsAchievementUnlocked(Achievement achievement, Action<bool> onComplete)
	{
		_achievementsManager.IsAchievementUnlocked(achievement, onComplete);
	}

	public override void GetAchievement(Achievement achievement, Action<bool, AchievementStatus> onComplete)
	{
		_achievementsManager.GetAchievement(achievement, onComplete);
	}

	public override void GetAchievements(Action<IReadOnlyList<AchievementStatus>> onComplete)
	{
		_achievementsManager.GetAchievements(onComplete);
	}

	public override void ResetAchievements()
	{
		_achievementsManager.ResetAchievements();
	}

	public override bool IsSupportingRichPresence()
	{
		return true;
	}

	public override void SetRichPresence(string key, string value)
	{
		if (SteamClient.IsValid)
		{
			SteamFriends.SetRichPresence(key, value);
		}
	}

	public override void ClearRichPresence()
	{
		if (SteamClient.IsValid)
		{
			SteamFriends.ClearRichPresence();
		}
	}

	public override bool IsSupportingVirtualKeyboard()
	{
		return Steam.IsRunningOnSteamDeck();
	}

	public override void ShowVirtualKeyboard(string title, string initialText, int maxLength, Action<string> onComplete)
	{
		if (!Steam.IsRunningOnSteamDeck())
		{
			onComplete?.Invoke(null);
			return;
		}
		SteamUtils.OnGamepadTextInputDismissed += Dismissed;
		if (!SteamUtils.ShowGamepadTextInput(GamepadTextInputMode.Normal, GamepadTextInputLineMode.SingleLine, title, maxLength, initialText))
		{
			SteamUtils.OnGamepadTextInputDismissed -= Dismissed;
			onComplete?.Invoke(null);
		}
		void Dismissed(bool submitted)
		{
			SteamUtils.OnGamepadTextInputDismissed -= Dismissed;
			onComplete?.Invoke(submitted ? SteamUtils.GetEnteredGamepadText() : null);
		}
	}

	public override bool IsUserLoggedIn()
	{
		if (SteamClient.IsValid)
		{
			return SteamClient.IsLoggedOn;
		}
		return false;
	}

	public override bool IsSupportingUserOverlay()
	{
		return true;
	}

	public override bool IsSupportingFriendsList()
	{
		return true;
	}

	public override GamePlatformUser GetUser()
	{
		if (_hasUser)
		{
			return _user;
		}
		_hasUser = true;
		_user = new GamePlatformUser
		{
			Name = Steam.UserName,
			SteamId = Steam.UserId.Value,
			Platform = GamePlatformType.Steam
		};
		return _user;
	}

	public override void ShowUserOverlay(GamePlatformUser user, Action<bool> onComplete = null)
	{
		if (!SteamClient.IsValid || user.SteamId == 0L)
		{
			onComplete?.Invoke(obj: false);
			return;
		}
		SteamFriends.OpenUserOverlay(user.SteamId, "steamid");
		onComplete?.Invoke(obj: true);
	}

	public override void IsDlcAvailable(DlcConfig dlc, Action<bool> onComplete)
	{
		if (!SteamClient.IsValid)
		{
			onComplete?.Invoke(obj: false);
			return;
		}
		if (_dlcCache == null)
		{
			_dlcCache = new Dictionary<uint, bool>();
		}
		if (!_dlcCache.TryGetValue(dlc.SteamId, out var isInstalled) || !isInstalled)
		{
			isInstalled = SteamApps.IsDlcInstalled(dlc.SteamId);
			_dlcCache[dlc.SteamId] = isInstalled;
		}
		onComplete?.Invoke(isInstalled);
	}
}

#endif
