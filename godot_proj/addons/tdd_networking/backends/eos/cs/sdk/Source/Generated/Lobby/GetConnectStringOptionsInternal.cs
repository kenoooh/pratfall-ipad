using System;

namespace Epic.OnlineServices.Lobby;

internal struct GetConnectStringOptionsInternal : ISettable<GetConnectStringOptions>, IDisposable
{
	private int m_ApiVersion;

	private nint m_LocalUserId;

	private nint m_LobbyId;

	public void Set(ref GetConnectStringOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId, ref m_LocalUserId);
		Helper.Set(other.LobbyId, ref m_LobbyId);
	}

	public void Dispose()
	{
		Helper.Dispose(ref m_LocalUserId);
		Helper.Dispose(ref m_LobbyId);
	}
}
