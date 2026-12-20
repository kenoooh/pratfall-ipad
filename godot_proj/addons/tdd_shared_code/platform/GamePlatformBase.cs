using System;
using System.Collections.Generic;
using System.Globalization;
using Godot;

public abstract class GamePlatformBase
{
	public delegate void DataSaved(SaveDataSaveResult saveResult);

	public delegate void DataLoaded(SaveDataLoadResult result, byte[] data);

	public delegate void DataDeleted(SaveDataDeleteResult result);

	public delegate void DataRenamed(SaveDataRenameResult result);

	public delegate void DataFound(SaveDataGetResult result, List<StringName> saveDataNames);

	public const string InvariantRegion = "IV";

	private GamePlatformHardwareModel? _hardwareModelOverride;

	public event Action<GamePlatformHardwareModel> OnHardwareModelChanged;

	public virtual bool Init()
	{
		return true;
	}

	public virtual void Shutdown()
	{
	}

	public virtual void PreSetup(Action<bool> onComplete)
	{
		onComplete?.Invoke(obj: true);
	}

	public virtual void Setup(Action<bool> onComplete)
	{
		onComplete?.Invoke(obj: true);
	}

	public abstract GamePlatformType GetPlatform();

	public abstract string GetPlatformName();

	public virtual bool IsConsole()
	{
		return false;
	}

	public virtual bool IsMobile()
	{
		return false;
	}

	public virtual bool IsHandheld()
	{
		return false;
	}

	public virtual int GetPhysicsFramesPerSecond()
	{
		return 60;
	}

	public virtual string GetSystemLocale()
	{
		return OS.GetLocale();
	}

	public virtual string GetCurrentRegionISOCode()
	{
		string region = RegionInfo.CurrentRegion.TwoLetterISORegionName.ToUpperInvariant();
		if (!(region == "IV"))
		{
			return region;
		}
		return GetRegionFromLocale("EN");
	}

	public static string GetRegionFromLocale(string fallback)
	{
		string[] parts = OS.GetLocale().Split('_', '-');
		for (int i = parts.Length - 1; i > 0; i--)
		{
			if (parts[i].Length == 2 && char.IsLetter(parts[i][0]) && char.IsLetter(parts[i][1]))
			{
				return parts[i].ToUpperInvariant();
			}
		}
		return fallback;
	}

	public GamePlatformHardwareModel GetHardwareModel()
	{
		return _hardwareModelOverride ?? GetPlatformHardwareModel();
	}

	public GamePlatformHardwareTier GetHardwareTier()
	{
		switch (GetHardwareModel())
		{
		case GamePlatformHardwareModel.XboxSeriesS:
		case GamePlatformHardwareModel.Switch2Handheld:
			return GamePlatformHardwareTier.Low;
		case GamePlatformHardwareModel.PS5Pro:
			return GamePlatformHardwareTier.High;
		default:
			return GamePlatformHardwareTier.Default;
		}
	}

	public HardwarePerformanceClass GetPerformanceClass()
	{
		string unusedReason;
		return GetPerformanceClass(out unusedReason);
	}

	public HardwarePerformanceClass GetPerformanceClass(out string reason)
	{
		switch (GetHardwareModel())
		{
		case GamePlatformHardwareModel.Switch2Handheld:
			reason = "Switch 2 handheld";
			return HardwarePerformanceClass.Low;
		case GamePlatformHardwareModel.Switch2Docked:
			reason = "Switch 2 docked";
			return HardwarePerformanceClass.Medium;
		case GamePlatformHardwareModel.XboxSeriesS:
			reason = "Xbox Series S";
			return HardwarePerformanceClass.Medium;
		case GamePlatformHardwareModel.XboxSeriesX:
			reason = "Xbox Series X";
			return HardwarePerformanceClass.High;
		case GamePlatformHardwareModel.PS5:
			reason = "PS5";
			return HardwarePerformanceClass.High;
		case GamePlatformHardwareModel.PS5Pro:
			reason = "PS5 Pro";
			return HardwarePerformanceClass.High;
		default:
		{
			PcHardwareInfo info = PcHardwareDetection.Current;
			reason = info.Reason;
			return info.Class;
		}
		}
	}

	public void ApplyHardwareModelOverrideFromCommandLine()
	{
	}

	protected virtual GamePlatformHardwareModel GetPlatformHardwareModel()
	{
		return GamePlatformHardwareModel.Unknown;
	}

	protected void RaiseHardwareModelChanged()
	{
		if (!_hardwareModelOverride.HasValue)
		{
			OnHardwareModelChanged?.Invoke(GetHardwareModel());
		}
	}

	public virtual void SaveData(byte[] data, byte[] meta, StringName name, DataSaved onComplete)
	{
		onComplete?.Invoke(SaveDataSaveResult.GenericError);
	}

	public virtual void LoadData(StringName name, DataLoaded onComplete)
	{
		onComplete?.Invoke(SaveDataLoadResult.GenericError, null);
	}

	public virtual void LoadMetaData(StringName name, DataLoaded onComplete)
	{
		onComplete?.Invoke(SaveDataLoadResult.GenericError, null);
	}

	public virtual void DeleteData(StringName name, DataDeleted onComplete)
	{
		onComplete?.Invoke(SaveDataDeleteResult.GenericError);
	}

	public virtual void RenameData(StringName oldName, StringName newName, DataRenamed onComplete)
	{
		onComplete?.Invoke(SaveDataRenameResult.GenericError);
	}

	public virtual void BackupData(StringName name, StringName backupName, DataRenamed onComplete)
	{
		RenameData(name, backupName, onComplete);
	}

	public virtual void GetSavedData(List<StringName> names, DataFound onComplete)
	{
		onComplete?.Invoke(SaveDataGetResult.GenericError, null);
	}

	public virtual string GetUserDataPath()
	{
		return string.Empty;
	}

	public virtual bool IsSupportingDirectFileAccess()
	{
		return false;
	}

	public virtual bool IsSupportingStencilShaders()
	{
		return true;
	}

	public virtual bool IsSupportingAchievements()
	{
		return false;
	}

	public virtual void UnlockAchievement(Achievement achievement, Action<bool> onComplete = null)
	{
		onComplete?.Invoke(obj: false);
	}

	public virtual void UpdateAchievementProgress(Achievement achievement, int current, int max, Action<bool> onComplete = null)
	{
		onComplete?.Invoke(obj: false);
	}

	public virtual void GetAchievement(Achievement achievement, Action<bool, AchievementStatus> onComplete)
	{
		onComplete?.Invoke(arg1: false, default(AchievementStatus));
	}

	public virtual void GetAchievements(Action<IReadOnlyList<AchievementStatus>> onComplete)
	{
		onComplete?.Invoke(null);
	}

	public virtual void IsAchievementUnlocked(Achievement achievement, Action<bool> onComplete)
	{
		onComplete?.Invoke(obj: false);
	}

	public virtual void ResetAchievements()
	{
	}

	public virtual bool IsSupportingRichPresence()
	{
		return false;
	}

	public virtual void SetRichPresence(string key, string value)
	{
	}

	public virtual void ClearRichPresence()
	{
	}

	public virtual bool UseThreadedResourceLoading()
	{
		return false;
	}

	public virtual bool UseDynamicResolutionByDefault()
	{
		return false;
	}

	public virtual bool HasHighFrameRateOption()
	{
		return false;
	}

	public virtual bool IsHighFrameRateSupported()
	{
		return false;
	}

	public virtual bool SetHighFrameRate(bool enabled)
	{
		return false;
	}

	public virtual bool IsSupportingTouchInput()
	{
		return false;
	}

	public virtual bool IsSupportingVirtualKeyboard()
	{
		return false;
	}

	public virtual void ShowVirtualKeyboard(string title, string initialText, int maxLength, Action<string> onComplete)
	{
		onComplete?.Invoke(null);
	}

	public virtual bool IsUserLoggedIn()
	{
		return true;
	}

	public virtual GamePlatformUser GetUser()
	{
		return default(GamePlatformUser);
	}

	public virtual bool IsSupportingUserOverlay()
	{
		return false;
	}

	public virtual bool IsSupportingFriendsList()
	{
		return false;
	}

	public virtual void ShowUserOverlay(GamePlatformUser user, Action<bool> onComplete = null)
	{
		onComplete?.Invoke(obj: true);
	}

	public virtual void IsMultiplayerAllowed(Action<bool> onComplete)
	{
		onComplete?.Invoke(obj: true);
	}

	public virtual void IsCrossplayAllowed(Action<bool> onComplete, bool showResolveUi = true)
	{
		onComplete?.Invoke(obj: true);
	}

	public virtual void IsMultiplayerCommunicationAllowed(Action<bool> onComplete)
	{
		onComplete?.Invoke(obj: true);
	}

	public virtual void EndMultiplayerCommunication()
	{
	}

	public virtual void IsMultiplayerTextCommunicationAllowed(GamePlatformUser otherPlayer, Action<bool> onComplete)
	{
		onComplete?.Invoke(obj: true);
	}

	public virtual void IsMultiplayerVoiceCommunicationAllowed(GamePlatformUser otherPlayer, Action<bool> onComplete)
	{
		onComplete?.Invoke(obj: true);
	}

	public virtual void ProfanityFilterString(string text, Action<bool, string> onComplete)
	{
		onComplete?.Invoke(arg1: true, text);
	}

	public virtual void IsDlcAvailable(DlcConfig dlc, Action<bool> onComplete)
	{
		onComplete?.Invoke(obj: false);
	}
}
