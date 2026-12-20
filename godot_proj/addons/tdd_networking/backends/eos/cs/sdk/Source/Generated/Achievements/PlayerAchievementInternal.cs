using System;

namespace Epic.OnlineServices.Achievements;

internal struct PlayerAchievementInternal : IGettable<PlayerAchievement>
{
	private int m_ApiVersion;

	private nint m_AchievementId;

	private double m_Progress;

	private long m_UnlockTime;

	private int m_StatInfoCount;

	private nint m_StatInfo;

	private nint m_DisplayName;

	private nint m_Description;

	private nint m_IconURL;

	private nint m_FlavorText;

	public void Get(out PlayerAchievement other)
	{
		other = default(PlayerAchievement);
		Helper.Get(m_AchievementId, out Utf8String AchievementIdPublic);
		other.AchievementId = AchievementIdPublic;
		other.Progress = m_Progress;
		Helper.Get(m_UnlockTime, out DateTimeOffset? UnlockTimePublic);
		other.UnlockTime = UnlockTimePublic;
		Helper.Get<PlayerStatInfoInternal, PlayerStatInfo>(m_StatInfo, out var StatInfoPublic, m_StatInfoCount, isArrayItemAllocated: false);
		other.StatInfo = StatInfoPublic;
		Helper.Get(m_DisplayName, out Utf8String DisplayNamePublic);
		other.DisplayName = DisplayNamePublic;
		Helper.Get(m_Description, out Utf8String DescriptionPublic);
		other.Description = DescriptionPublic;
		Helper.Get(m_IconURL, out Utf8String IconURLPublic);
		other.IconURL = IconURLPublic;
		Helper.Get(m_FlavorText, out Utf8String FlavorTextPublic);
		other.FlavorText = FlavorTextPublic;
	}
}
