namespace Epic.OnlineServices.RTC;

internal struct ParticipantMetadataInternal : IGettable<ParticipantMetadata>
{
	private int m_ApiVersion;

	private nint m_Key;

	private nint m_Value;

	public void Get(out ParticipantMetadata other)
	{
		other = default(ParticipantMetadata);
		Helper.Get(m_Key, out Utf8String KeyPublic);
		other.Key = KeyPublic;
		Helper.Get(m_Value, out Utf8String ValuePublic);
		other.Value = ValuePublic;
	}
}
