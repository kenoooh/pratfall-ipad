namespace Epic.OnlineServices.Ecom;

internal struct QueryOwnershipCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryOwnershipCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_ItemOwnership;

	private uint m_ItemOwnershipCount;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out QueryOwnershipCallbackInfo other)
	{
		other = default(QueryOwnershipCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out EpicAccountId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get<ItemOwnershipInternal, ItemOwnership>(m_ItemOwnership, out var ItemOwnershipPublic, m_ItemOwnershipCount, isArrayItemAllocated: false);
		other.ItemOwnership = ItemOwnershipPublic;
	}
}
