namespace Epic.OnlineServices.Ecom;

internal struct QueryOwnershipTokenCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryOwnershipTokenCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_OwnershipToken;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out QueryOwnershipTokenCallbackInfo other)
	{
		other = default(QueryOwnershipTokenCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out EpicAccountId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_OwnershipToken, out Utf8String OwnershipTokenPublic);
		other.OwnershipToken = OwnershipTokenPublic;
	}
}
