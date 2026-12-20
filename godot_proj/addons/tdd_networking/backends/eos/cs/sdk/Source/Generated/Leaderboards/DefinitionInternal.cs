using System;

namespace Epic.OnlineServices.Leaderboards;

internal struct DefinitionInternal : IGettable<Definition>
{
	private int m_ApiVersion;

	private nint m_LeaderboardId;

	private nint m_StatName;

	private LeaderboardAggregation m_Aggregation;

	private long m_StartTime;

	private long m_EndTime;

	public void Get(out Definition other)
	{
		other = default(Definition);
		Helper.Get(m_LeaderboardId, out Utf8String LeaderboardIdPublic);
		other.LeaderboardId = LeaderboardIdPublic;
		Helper.Get(m_StatName, out Utf8String StatNamePublic);
		other.StatName = StatNamePublic;
		other.Aggregation = m_Aggregation;
		Helper.Get(m_StartTime, out DateTimeOffset? StartTimePublic);
		other.StartTime = StartTimePublic;
		Helper.Get(m_EndTime, out DateTimeOffset? EndTimePublic);
		other.EndTime = EndTimePublic;
	}
}
