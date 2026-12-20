namespace Epic.OnlineServices.Ecom;

internal struct CheckoutCallbackInfoInternal : ICallbackInfoInternal, IGettable<CheckoutCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_TransactionId;

	private nint m_CTCToken;

	private nint m_CTCTokenType;

	private nint m_CatalogRegion;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out CheckoutCallbackInfo other)
	{
		other = default(CheckoutCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out EpicAccountId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_TransactionId, out Utf8String TransactionIdPublic);
		other.TransactionId = TransactionIdPublic;
		Helper.Get(m_CTCToken, out Utf8String CTCTokenPublic);
		other.CTCToken = CTCTokenPublic;
		Helper.Get(m_CTCTokenType, out Utf8String CTCTokenTypePublic);
		other.CTCTokenType = CTCTokenTypePublic;
		Helper.Get(m_CatalogRegion, out Utf8String CatalogRegionPublic);
		other.CatalogRegion = CatalogRegionPublic;
	}
}
