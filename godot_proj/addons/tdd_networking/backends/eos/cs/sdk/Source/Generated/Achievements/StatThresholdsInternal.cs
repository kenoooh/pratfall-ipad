namespace Epic.OnlineServices.Achievements;

internal struct StatThresholdsInternal : IGettable<StatThresholds>
{
	private int m_ApiVersion;

	private nint m_Name;

	private int m_Threshold;

	public void Get(out StatThresholds other)
	{
		other = default(StatThresholds);
		Helper.Get(m_Name, out Utf8String NamePublic);
		other.Name = NamePublic;
		other.Threshold = m_Threshold;
	}
}
