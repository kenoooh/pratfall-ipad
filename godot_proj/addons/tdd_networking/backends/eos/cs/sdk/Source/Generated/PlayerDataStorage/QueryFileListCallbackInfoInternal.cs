namespace Epic.OnlineServices.PlayerDataStorage;

internal struct QueryFileListCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryFileListCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_LocalUserId;

	private uint m_FileCount;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out QueryFileListCallbackInfo other)
	{
		other = default(QueryFileListCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		other.FileCount = m_FileCount;
	}
}
