namespace Epic.OnlineServices.Sessions;

internal struct ActiveSessionInfoInternal : IGettable<ActiveSessionInfo>
{
	private int m_ApiVersion;

	private nint m_SessionName;

	private nint m_LocalUserId;

	private OnlineSessionState m_State;

	private nint m_SessionDetails;

	public void Get(out ActiveSessionInfo other)
	{
		other = default(ActiveSessionInfo);
		Helper.Get(m_SessionName, out Utf8String SessionNamePublic);
		other.SessionName = SessionNamePublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		other.State = m_State;
		Helper.Get<SessionDetailsInfoInternal, SessionDetailsInfo>(m_SessionDetails, out SessionDetailsInfo? SessionDetailsPublic);
		other.SessionDetails = SessionDetailsPublic;
	}
}
