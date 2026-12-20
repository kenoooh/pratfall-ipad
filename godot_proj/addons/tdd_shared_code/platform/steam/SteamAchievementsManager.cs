#if !IOS && !DISABLE_STEAMWORKS
#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Collections.Generic;
using Steamworks;
using Steamworks.Data;

public class SteamAchievementsManager
{
	private List<Steamworks.Data.Achievement> _steamAchievements;

	private List<AchievementStatus> _achievements;

	public bool UnlockAchievement(Achievement achievement)
	{
		try
		{
			if (!IsValidAchievement(achievement))
			{
				return false;
			}
			bool result = new Steamworks.Data.Achievement(achievement.SteamAchievementId).Trigger();
			SteamUpdater.Instance.SetHasChangesFlag();
			return result;
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
			return false;
		}
	}

	public bool UpdateAchievementProgress(Achievement achievement, int current, int max)
	{
		try
		{
			if (!IsValidAchievement(achievement))
			{
				return false;
			}
			if (current > max)
			{
				current = max;
			}
			bool result = SteamUserStats.IndicateAchievementProgress(achievement.SteamAchievementId, current, max);
			if (current == max)
			{
				return UnlockAchievement(achievement);
			}
			SteamUpdater.Instance.SetHasChangesFlag();
			return result;
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
			return false;
		}
	}

	public void IsAchievementUnlocked(Achievement achievement, Action<bool> onComplete)
	{
		try
		{
			if (!IsValidAchievement(achievement))
			{
				onComplete?.Invoke(obj: false);
				return;
			}
			ReadAchievements();
			foreach (Steamworks.Data.Achievement steamAchievement in _steamAchievements)
			{
				if (steamAchievement.Identifier == achievement.SteamAchievementId)
				{
					onComplete?.Invoke(steamAchievement.State);
					break;
				}
			}
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
			onComplete?.Invoke(obj: false);
		}
	}

	public void GetAchievement(Achievement achievement, Action<bool, AchievementStatus> onComplete)
	{
		try
		{
			if (!IsValidAchievement(achievement))
			{
				onComplete?.Invoke(arg1: false, default(AchievementStatus));
				return;
			}
			ReadAchievements();
			foreach (Steamworks.Data.Achievement steamAchievement in _steamAchievements)
			{
				if (steamAchievement.Identifier == achievement.SteamAchievementId)
				{
					onComplete?.Invoke(arg1: true, new AchievementStatus
					{
						Achievement = new Achievement
						{
							SteamAchievementId = steamAchievement.Identifier
						},
						IsUnlocked = steamAchievement.State
					});
					return;
				}
			}
			onComplete?.Invoke(arg1: false, default(AchievementStatus));
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
			onComplete?.Invoke(arg1: false, default(AchievementStatus));
		}
	}

	public void GetAchievements(Action<IReadOnlyList<AchievementStatus>> onComplete)
	{
		try
		{
			if (!SteamClient.IsValid)
			{
				onComplete?.Invoke(null);
				return;
			}
			if (_achievements == null)
			{
				ReadAchievements();
				_achievements = new List<AchievementStatus>(_steamAchievements.Count);
				foreach (Steamworks.Data.Achievement steamAchievement in _steamAchievements)
				{
					_achievements.Add(new AchievementStatus
					{
						Achievement = new Achievement
						{
							SteamAchievementId = steamAchievement.Identifier
						},
						IsUnlocked = steamAchievement.State
					});
				}
			}
			onComplete?.Invoke(_achievements);
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
			onComplete?.Invoke(null);
		}
	}

	public void ResetAchievements()
	{
		try
		{
			if (SteamClient.IsValid)
			{
				SteamUserStats.ResetAll(includeAchievements: true);
				SteamUpdater.Instance.SetHasChangesFlag();
			}
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
	}

	private void ReadAchievements()
	{
		if (_steamAchievements != null)
		{
			return;
		}
		_steamAchievements = new List<Steamworks.Data.Achievement>(32);
		foreach (Steamworks.Data.Achievement steamAchievement in SteamUserStats.Achievements)
		{
			_steamAchievements.Add(steamAchievement);
		}
	}

	private static bool IsValidAchievement(Achievement achievement)
	{
		if (SteamClient.IsValid && achievement.IsValid())
		{
			return !string.IsNullOrEmpty(achievement.SteamAchievementId);
		}
		return false;
	}
}

#endif
