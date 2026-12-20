namespace Epic.OnlineServices.RTC;

internal struct OptionInternal : IGettable<Option>
{
	private int m_ApiVersion;

	private nint m_Key;

	private nint m_Value;

	public void Get(out Option other)
	{
		other = default(Option);
		Helper.Get(m_Key, out Utf8String KeyPublic);
		other.Key = KeyPublic;
		Helper.Get(m_Value, out Utf8String ValuePublic);
		other.Value = ValuePublic;
	}
}
