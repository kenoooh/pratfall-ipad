using System;

namespace Epic.OnlineServices.Presence;

internal struct DataRecordInternal : IGettable<DataRecord>, ISettable<DataRecord>, IDisposable
{
	private int m_ApiVersion;

	private nint m_Key;

	private nint m_Value;

	public void Get(out DataRecord other)
	{
		other = default(DataRecord);
		Helper.Get(m_Key, out Utf8String KeyPublic);
		other.Key = KeyPublic;
		Helper.Get(m_Value, out Utf8String ValuePublic);
		other.Value = ValuePublic;
	}

	public void Set(ref DataRecord other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.Key, ref m_Key);
		Helper.Set(other.Value, ref m_Value);
	}

	public void Dispose()
	{
		Helper.Dispose(ref m_Key);
		Helper.Dispose(ref m_Value);
	}
}
