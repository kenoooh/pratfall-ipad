namespace Epic.OnlineServices.Sessions;

internal struct SessionInviteAcceptedCallbackInfoInternal : ICallbackInfoInternal, IGettable<SessionInviteAcceptedCallbackInfo>
{
	private nint m_ClientData;

	private nint m_SessionId;

	private nint m_LocalUserId;

	private nint m_TargetUserId;

	private nint m_InviteId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out SessionInviteAcceptedCallbackInfo other)
	{
		other = default(SessionInviteAcceptedCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_SessionId, out Utf8String SessionIdPublic);
		other.SessionId = SessionIdPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_TargetUserId, out ProductUserId TargetUserIdPublic);
		other.TargetUserId = TargetUserIdPublic;
		Helper.Get(m_InviteId, out Utf8String InviteIdPublic);
		other.InviteId = InviteIdPublic;
	}
}
