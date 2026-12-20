namespace Epic.OnlineServices.Ecom;

internal struct RedeemEntitlementsCallbackInfoInternal : ICallbackInfoInternal, IGettable<RedeemEntitlementsCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_LocalUserId;

	private uint m_RedeemedEntitlementIdsCount;

	private uint m_PreviouslyRedeemedEntitlementIdsCount;

	private uint m_InvalidEntitlementIdsCount;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out RedeemEntitlementsCallbackInfo other)
	{
		other = default(RedeemEntitlementsCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out EpicAccountId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		other.RedeemedEntitlementIdsCount = m_RedeemedEntitlementIdsCount;
		other.PreviouslyRedeemedEntitlementIdsCount = m_PreviouslyRedeemedEntitlementIdsCount;
		other.InvalidEntitlementIdsCount = m_InvalidEntitlementIdsCount;
	}
}
