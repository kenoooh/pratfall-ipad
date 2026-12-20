using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.P2P;

[StructLayout(LayoutKind.Sequential, Pack = 8)]
internal struct ReceivePacketOptionsInternal : IDisposable
{
	private int m_ApiVersion = 2;

	private nint m_LocalUserId;

	private uint m_MaxDataSizeBytes;

	public nint m_RequestedChannel = IntPtr.Zero;

	public ReceivePacketOptionsInternal(ref ReceivePacketOptions other)
	{
		if (other.RequestedChannel.HasValue)
		{
			m_RequestedChannel = Helper.AddPinnedBuffer(other.m_RequestedChannel);
		}
		m_LocalUserId = other.LocalUserId.InnerHandle;
		m_MaxDataSizeBytes = other.MaxDataSizeBytes;
	}

	public void Dispose()
	{
		Helper.Dispose(ref m_LocalUserId);
		Helper.Dispose(ref m_RequestedChannel);
	}
}
