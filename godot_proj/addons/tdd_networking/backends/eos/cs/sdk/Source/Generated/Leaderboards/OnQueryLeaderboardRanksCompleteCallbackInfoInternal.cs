namespace Epic.OnlineServices.Leaderboards;

internal struct OnQueryLeaderboardRanksCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnQueryLeaderboardRanksCompleteCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_LeaderboardId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out OnQueryLeaderboardRanksCompleteCallbackInfo other)
	{
		other = default(OnQueryLeaderboardRanksCompleteCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LeaderboardId, out Utf8String LeaderboardIdPublic);
		other.LeaderboardId = LeaderboardIdPublic;
	}
}
