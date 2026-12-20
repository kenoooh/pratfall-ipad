namespace Epic.OnlineServices.Sessions;

internal struct SessionInviteReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<SessionInviteReceivedCallbackInfo>
{
	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_TargetUserId;

	private nint m_InviteId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out SessionInviteReceivedCallbackInfo other)
	{
		other = default(SessionInviteReceivedCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_TargetUserId, out ProductUserId TargetUserIdPublic);
		other.TargetUserId = TargetUserIdPublic;
		Helper.Get(m_InviteId, out Utf8String InviteIdPublic);
		other.InviteId = InviteIdPublic;
	}
}
