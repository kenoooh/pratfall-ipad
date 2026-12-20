namespace Epic.OnlineServices.Ecom;

internal struct SandboxIdItemOwnershipInternal : IGettable<SandboxIdItemOwnership>
{
	private nint m_SandboxId;

	private nint m_OwnedCatalogItemIds;

	private uint m_OwnedCatalogItemIdsCount;

	public void Get(out SandboxIdItemOwnership other)
	{
		other = default(SandboxIdItemOwnership);
		Helper.Get(m_SandboxId, out Utf8String SandboxIdPublic);
		other.SandboxId = SandboxIdPublic;
		Helper.Get(m_OwnedCatalogItemIds, out var OwnedCatalogItemIdsPublic, m_OwnedCatalogItemIdsCount, isArrayItemAllocated: true);
		other.OwnedCatalogItemIds = OwnedCatalogItemIdsPublic;
	}
}
