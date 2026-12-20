namespace Epic.OnlineServices.Achievements;

internal struct OnUnlockAchievementsCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnUnlockAchievementsCompleteCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_UserId;

	private uint m_AchievementsCount;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out OnUnlockAchievementsCompleteCallbackInfo other)
	{
		other = default(OnUnlockAchievementsCompleteCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_UserId, out ProductUserId UserIdPublic);
		other.UserId = UserIdPublic;
		other.AchievementsCount = m_AchievementsCount;
	}
}
