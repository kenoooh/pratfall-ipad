namespace Epic.OnlineServices.Ecom;

internal struct QueryEntitlementTokenCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryEntitlementTokenCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_EntitlementToken;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out QueryEntitlementTokenCallbackInfo other)
	{
		other = default(QueryEntitlementTokenCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out EpicAccountId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_EntitlementToken, out Utf8String EntitlementTokenPublic);
		other.EntitlementToken = EntitlementTokenPublic;
	}
}
