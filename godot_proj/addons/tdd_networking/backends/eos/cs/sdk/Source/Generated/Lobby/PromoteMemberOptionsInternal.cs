using System;

namespace Epic.OnlineServices.Lobby;

internal struct PromoteMemberOptionsInternal : ISettable<PromoteMemberOptions>, IDisposable
{
	private int m_ApiVersion;

	private nint m_LobbyId;

	private nint m_LocalUserId;

	private nint m_TargetUserId;

	public void Set(ref PromoteMemberOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.LobbyId, ref m_LobbyId);
		Helper.Set((Handle)other.LocalUserId, ref m_LocalUserId);
		Helper.Set((Handle)other.TargetUserId, ref m_TargetUserId);
	}

	public void Dispose()
	{
		Helper.Dispose(ref m_LobbyId);
		Helper.Dispose(ref m_LocalUserId);
		Helper.Dispose(ref m_TargetUserId);
	}
}
