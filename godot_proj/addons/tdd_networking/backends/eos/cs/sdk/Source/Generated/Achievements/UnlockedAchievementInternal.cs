using System;

namespace Epic.OnlineServices.Achievements;

internal struct UnlockedAchievementInternal : IGettable<UnlockedAchievement>
{
	private int m_ApiVersion;

	private nint m_AchievementId;

	private long m_UnlockTime;

	public void Get(out UnlockedAchievement other)
	{
		other = default(UnlockedAchievement);
		Helper.Get(m_AchievementId, out Utf8String AchievementIdPublic);
		other.AchievementId = AchievementIdPublic;
		Helper.Get(m_UnlockTime, out DateTimeOffset? UnlockTimePublic);
		other.UnlockTime = UnlockTimePublic;
	}
}
