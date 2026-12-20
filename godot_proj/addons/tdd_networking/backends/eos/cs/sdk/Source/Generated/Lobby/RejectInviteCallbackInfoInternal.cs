namespace Epic.OnlineServices.Lobby;

internal struct RejectInviteCallbackInfoInternal : ICallbackInfoInternal, IGettable<RejectInviteCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_InviteId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out RejectInviteCallbackInfo other)
	{
		other = default(RejectInviteCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_InviteId, out Utf8String InviteIdPublic);
		other.InviteId = InviteIdPublic;
	}
}
