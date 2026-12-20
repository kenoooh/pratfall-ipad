namespace Epic.OnlineServices.Sessions;

internal struct SessionDetailsInfoInternal : IGettable<SessionDetailsInfo>
{
	private int m_ApiVersion;

	private nint m_SessionId;

	private nint m_HostAddress;

	private uint m_NumOpenPublicConnections;

	private nint m_Settings;

	private nint m_OwnerUserId;

	private nint m_OwnerServerClientId;

	public void Get(out SessionDetailsInfo other)
	{
		other = default(SessionDetailsInfo);
		Helper.Get(m_SessionId, out Utf8String SessionIdPublic);
		other.SessionId = SessionIdPublic;
		Helper.Get(m_HostAddress, out Utf8String HostAddressPublic);
		other.HostAddress = HostAddressPublic;
		other.NumOpenPublicConnections = m_NumOpenPublicConnections;
		Helper.Get<SessionDetailsSettingsInternal, SessionDetailsSettings>(m_Settings, out SessionDetailsSettings? SettingsPublic);
		other.Settings = SettingsPublic;
		Helper.Get(m_OwnerUserId, out ProductUserId OwnerUserIdPublic);
		other.OwnerUserId = OwnerUserIdPublic;
		Helper.Get(m_OwnerServerClientId, out Utf8String OwnerServerClientIdPublic);
		other.OwnerServerClientId = OwnerServerClientIdPublic;
	}
}
