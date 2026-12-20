namespace Epic.OnlineServices.Ecom;

internal struct CatalogOfferInternal : IGettable<CatalogOffer>
{
	private int m_ApiVersion;

	private int m_ServerIndex;

	private nint m_CatalogNamespace;

	private nint m_Id;

	private nint m_TitleText;

	private nint m_DescriptionText;

	private nint m_LongDescriptionText;

	private nint m_TechnicalDetailsText_DEPRECATED;

	private nint m_CurrencyCode;

	private Result m_PriceResult;

	private uint m_OriginalPrice_DEPRECATED;

	private uint m_CurrentPrice_DEPRECATED;

	private byte m_DiscountPercentage;

	private long m_ExpirationTimestamp;

	private uint m_PurchasedCount_DEPRECATED;

	private int m_PurchaseLimit;

	private int m_AvailableForPurchase;

	private ulong m_OriginalPrice64;

	private ulong m_CurrentPrice64;

	private uint m_DecimalPoint;

	private long m_ReleaseDateTimestamp;

	private long m_EffectiveDateTimestamp;

	public void Get(out CatalogOffer other)
	{
		other = default(CatalogOffer);
		other.ServerIndex = m_ServerIndex;
		Helper.Get(m_CatalogNamespace, out Utf8String CatalogNamespacePublic);
		other.CatalogNamespace = CatalogNamespacePublic;
		Helper.Get(m_Id, out Utf8String IdPublic);
		other.Id = IdPublic;
		Helper.Get(m_TitleText, out Utf8String TitleTextPublic);
		other.TitleText = TitleTextPublic;
		Helper.Get(m_DescriptionText, out Utf8String DescriptionTextPublic);
		other.DescriptionText = DescriptionTextPublic;
		Helper.Get(m_LongDescriptionText, out Utf8String LongDescriptionTextPublic);
		other.LongDescriptionText = LongDescriptionTextPublic;
		Helper.Get(m_TechnicalDetailsText_DEPRECATED, out Utf8String TechnicalDetailsText_DEPRECATEDPublic);
		other.TechnicalDetailsText_DEPRECATED = TechnicalDetailsText_DEPRECATEDPublic;
		Helper.Get(m_CurrencyCode, out Utf8String CurrencyCodePublic);
		other.CurrencyCode = CurrencyCodePublic;
		other.PriceResult = m_PriceResult;
		other.OriginalPrice_DEPRECATED = m_OriginalPrice_DEPRECATED;
		other.CurrentPrice_DEPRECATED = m_CurrentPrice_DEPRECATED;
		other.DiscountPercentage = m_DiscountPercentage;
		other.ExpirationTimestamp = m_ExpirationTimestamp;
		other.PurchasedCount_DEPRECATED = m_PurchasedCount_DEPRECATED;
		other.PurchaseLimit = m_PurchaseLimit;
		Helper.Get(m_AvailableForPurchase, out bool AvailableForPurchasePublic);
		other.AvailableForPurchase = AvailableForPurchasePublic;
		other.OriginalPrice64 = m_OriginalPrice64;
		other.CurrentPrice64 = m_CurrentPrice64;
		other.DecimalPoint = m_DecimalPoint;
		other.ReleaseDateTimestamp = m_ReleaseDateTimestamp;
		other.EffectiveDateTimestamp = m_EffectiveDateTimestamp;
	}
}
