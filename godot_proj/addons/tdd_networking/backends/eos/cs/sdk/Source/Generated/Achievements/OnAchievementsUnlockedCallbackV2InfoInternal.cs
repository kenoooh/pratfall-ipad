using System;

namespace Epic.OnlineServices.Achievements;

internal struct OnAchievementsUnlockedCallbackV2InfoInternal : ICallbackInfoInternal, IGettable<OnAchievementsUnlockedCallbackV2Info>
{
	private nint m_ClientData;

	private nint m_UserId;

	private nint m_AchievementId;

	private long m_UnlockTime;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out OnAchievementsUnlockedCallbackV2Info other)
	{
		other = default(OnAchievementsUnlockedCallbackV2Info);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_UserId, out ProductUserId UserIdPublic);
		other.UserId = UserIdPublic;
		Helper.Get(m_AchievementId, out Utf8String AchievementIdPublic);
		other.AchievementId = AchievementIdPublic;
		Helper.Get(m_UnlockTime, out DateTimeOffset? UnlockTimePublic);
		other.UnlockTime = UnlockTimePublic;
	}
}
