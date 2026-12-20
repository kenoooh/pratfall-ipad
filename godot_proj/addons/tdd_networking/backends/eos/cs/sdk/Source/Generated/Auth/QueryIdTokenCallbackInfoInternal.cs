namespace Epic.OnlineServices.Auth;

internal struct QueryIdTokenCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryIdTokenCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_TargetAccountId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out QueryIdTokenCallbackInfo other)
	{
		other = default(QueryIdTokenCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out EpicAccountId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_TargetAccountId, out EpicAccountId TargetAccountIdPublic);
		other.TargetAccountId = TargetAccountIdPublic;
	}
}
