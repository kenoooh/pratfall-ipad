namespace Epic.OnlineServices.Achievements;

internal struct OnAchievementsUnlockedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnAchievementsUnlockedCallbackInfo>
{
	private nint m_ClientData;

	private nint m_UserId;

	private uint m_AchievementsCount;

	private nint m_AchievementIds;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out OnAchievementsUnlockedCallbackInfo other)
	{
		other = default(OnAchievementsUnlockedCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_UserId, out ProductUserId UserIdPublic);
		other.UserId = UserIdPublic;
		Helper.Get(m_AchievementIds, out var AchievementIdsPublic, m_AchievementsCount, isArrayItemAllocated: true);
		other.AchievementIds = AchievementIdsPublic;
	}
}
