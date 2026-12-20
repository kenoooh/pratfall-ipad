namespace Epic.OnlineServices.Ecom;

internal struct CatalogItemInternal : IGettable<CatalogItem>
{
	private int m_ApiVersion;

	private nint m_CatalogNamespace;

	private nint m_Id;

	private nint m_EntitlementName;

	private nint m_TitleText;

	private nint m_DescriptionText;

	private nint m_LongDescriptionText;

	private nint m_TechnicalDetailsText;

	private nint m_DeveloperText;

	private EcomItemType m_ItemType;

	private long m_EntitlementEndTimestamp;

	public void Get(out CatalogItem other)
	{
		other = default(CatalogItem);
		Helper.Get(m_CatalogNamespace, out Utf8String CatalogNamespacePublic);
		other.CatalogNamespace = CatalogNamespacePublic;
		Helper.Get(m_Id, out Utf8String IdPublic);
		other.Id = IdPublic;
		Helper.Get(m_EntitlementName, out Utf8String EntitlementNamePublic);
		other.EntitlementName = EntitlementNamePublic;
		Helper.Get(m_TitleText, out Utf8String TitleTextPublic);
		other.TitleText = TitleTextPublic;
		Helper.Get(m_DescriptionText, out Utf8String DescriptionTextPublic);
		other.DescriptionText = DescriptionTextPublic;
		Helper.Get(m_LongDescriptionText, out Utf8String LongDescriptionTextPublic);
		other.LongDescriptionText = LongDescriptionTextPublic;
		Helper.Get(m_TechnicalDetailsText, out Utf8String TechnicalDetailsTextPublic);
		other.TechnicalDetailsText = TechnicalDetailsTextPublic;
		Helper.Get(m_DeveloperText, out Utf8String DeveloperTextPublic);
		other.DeveloperText = DeveloperTextPublic;
		other.ItemType = m_ItemType;
		other.EntitlementEndTimestamp = m_EntitlementEndTimestamp;
	}
}
