namespace Epic.OnlineServices.Friends;

internal struct AcceptInviteCallbackInfoInternal : ICallbackInfoInternal, IGettable<AcceptInviteCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_TargetUserId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out AcceptInviteCallbackInfo other)
	{
		other = default(AcceptInviteCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out EpicAccountId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_TargetUserId, out EpicAccountId TargetUserIdPublic);
		other.TargetUserId = TargetUserIdPublic;
	}
}
