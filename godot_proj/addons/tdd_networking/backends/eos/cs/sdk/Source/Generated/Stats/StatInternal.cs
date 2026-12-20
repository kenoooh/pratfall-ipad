using System;

namespace Epic.OnlineServices.Stats;

internal struct StatInternal : IGettable<Stat>
{
	private int m_ApiVersion;

	private nint m_Name;

	private long m_StartTime;

	private long m_EndTime;

	private int m_Value;

	public void Get(out Stat other)
	{
		other = default(Stat);
		Helper.Get(m_Name, out Utf8String NamePublic);
		other.Name = NamePublic;
		Helper.Get(m_StartTime, out DateTimeOffset? StartTimePublic);
		other.StartTime = StartTimePublic;
		Helper.Get(m_EndTime, out DateTimeOffset? EndTimePublic);
		other.EndTime = EndTimePublic;
		other.Value = m_Value;
	}
}
