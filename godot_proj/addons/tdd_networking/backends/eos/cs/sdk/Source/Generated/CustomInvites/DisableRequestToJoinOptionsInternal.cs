using System;

namespace Epic.OnlineServices.CustomInvites;

internal struct DisableRequestToJoinOptionsInternal : ISettable<DisableRequestToJoinOptions>, IDisposable
{
	private int m_ApiVersion;

	public void Set(ref DisableRequestToJoinOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
	}

	public void Dispose()
	{
	}
}
