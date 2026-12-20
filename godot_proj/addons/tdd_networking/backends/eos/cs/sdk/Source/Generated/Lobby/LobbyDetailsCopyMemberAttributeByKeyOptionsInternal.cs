using System;

namespace Epic.OnlineServices.Lobby;

internal struct LobbyDetailsCopyMemberAttributeByKeyOptionsInternal : ISettable<LobbyDetailsCopyMemberAttributeByKeyOptions>, IDisposable
{
	private int m_ApiVersion;

	private nint m_TargetUserId;

	private nint m_AttrKey;

	public void Set(ref LobbyDetailsCopyMemberAttributeByKeyOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.TargetUserId, ref m_TargetUserId);
		Helper.Set(other.AttrKey, ref m_AttrKey);
	}

	public void Dispose()
	{
		Helper.Dispose(ref m_TargetUserId);
		Helper.Dispose(ref m_AttrKey);
	}
}
