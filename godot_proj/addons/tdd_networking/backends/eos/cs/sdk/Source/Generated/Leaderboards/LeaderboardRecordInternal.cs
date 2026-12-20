namespace Epic.OnlineServices.Leaderboards;

internal struct LeaderboardRecordInternal : IGettable<LeaderboardRecord>
{
	private int m_ApiVersion;

	private nint m_UserId;

	private uint m_Rank;

	private int m_Score;

	private nint m_UserDisplayName;

	public void Get(out LeaderboardRecord other)
	{
		other = default(LeaderboardRecord);
		Helper.Get(m_UserId, out ProductUserId UserIdPublic);
		other.UserId = UserIdPublic;
		other.Rank = m_Rank;
		other.Score = m_Score;
		Helper.Get(m_UserDisplayName, out Utf8String UserDisplayNamePublic);
		other.UserDisplayName = UserDisplayNamePublic;
	}
}
