namespace Epic.OnlineServices.UserInfo;

internal struct QueryUserInfoByExternalAccountCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryUserInfoByExternalAccountCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_ExternalAccountId;

	private ExternalAccountType m_AccountType;

	private nint m_TargetUserId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out QueryUserInfoByExternalAccountCallbackInfo other)
	{
		other = default(QueryUserInfoByExternalAccountCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out EpicAccountId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_ExternalAccountId, out Utf8String ExternalAccountIdPublic);
		other.ExternalAccountId = ExternalAccountIdPublic;
		other.AccountType = m_AccountType;
		Helper.Get(m_TargetUserId, out EpicAccountId TargetUserIdPublic);
		other.TargetUserId = TargetUserIdPublic;
	}
}
