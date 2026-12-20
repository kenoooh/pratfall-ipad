namespace Epic.OnlineServices.Sessions;

internal struct LeaveSessionRequestedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LeaveSessionRequestedCallbackInfo>
{
	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_SessionName;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out LeaveSessionRequestedCallbackInfo other)
	{
		other = default(LeaveSessionRequestedCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_SessionName, out Utf8String SessionNamePublic);
		other.SessionName = SessionNamePublic;
	}
}
