using System;

namespace Epic.OnlineServices.AntiCheatServer;

internal struct UnprotectMessageOptionsInternal : ISettable<UnprotectMessageOptions>, IDisposable
{
	private int m_ApiVersion;

	private nint m_ClientHandle;

	private uint m_DataLengthBytes;

	private nint m_Data;

	private uint m_OutBufferSizeBytes;

	public void Set(ref UnprotectMessageOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		m_ClientHandle = other.ClientHandle;
		Helper.Set(other.Data, ref m_Data, out m_DataLengthBytes);
		m_OutBufferSizeBytes = other.OutBufferSizeBytes;
	}

	public void Dispose()
	{
		Helper.Dispose(ref m_Data);
	}
}
