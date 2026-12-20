namespace Epic.OnlineServices.Ecom;

internal struct EntitlementInternal : IGettable<Entitlement>
{
	private int m_ApiVersion;

	private nint m_EntitlementName;

	private nint m_EntitlementId;

	private nint m_CatalogItemId;

	private int m_ServerIndex;

	private int m_Redeemed;

	private long m_EndTimestamp;

	public void Get(out Entitlement other)
	{
		other = default(Entitlement);
		Helper.Get(m_EntitlementName, out Utf8String EntitlementNamePublic);
		other.EntitlementName = EntitlementNamePublic;
		Helper.Get(m_EntitlementId, out Utf8String EntitlementIdPublic);
		other.EntitlementId = EntitlementIdPublic;
		Helper.Get(m_CatalogItemId, out Utf8String CatalogItemIdPublic);
		other.CatalogItemId = CatalogItemIdPublic;
		other.ServerIndex = m_ServerIndex;
		Helper.Get(m_Redeemed, out bool RedeemedPublic);
		other.Redeemed = RedeemedPublic;
		other.EndTimestamp = m_EndTimestamp;
	}
}
