namespace Epic.OnlineServices.Ecom;

internal struct ItemOwnershipInternal : IGettable<ItemOwnership>
{
	private int m_ApiVersion;

	private nint m_Id;

	private OwnershipStatus m_OwnershipStatus;

	public void Get(out ItemOwnership other)
	{
		other = default(ItemOwnership);
		Helper.Get(m_Id, out Utf8String IdPublic);
		other.Id = IdPublic;
		other.OwnershipStatus = m_OwnershipStatus;
	}
}
