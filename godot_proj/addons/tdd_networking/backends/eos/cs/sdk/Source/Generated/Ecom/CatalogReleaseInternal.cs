namespace Epic.OnlineServices.Ecom;

internal struct CatalogReleaseInternal : IGettable<CatalogRelease>
{
	private int m_ApiVersion;

	private uint m_CompatibleAppIdCount;

	private nint m_CompatibleAppIds;

	private uint m_CompatiblePlatformCount;

	private nint m_CompatiblePlatforms;

	private nint m_ReleaseNote;

	public void Get(out CatalogRelease other)
	{
		other = default(CatalogRelease);
		Helper.Get(m_CompatibleAppIds, out var CompatibleAppIdsPublic, m_CompatibleAppIdCount, isArrayItemAllocated: true);
		other.CompatibleAppIds = CompatibleAppIdsPublic;
		Helper.Get(m_CompatiblePlatforms, out var CompatiblePlatformsPublic, m_CompatiblePlatformCount, isArrayItemAllocated: true);
		other.CompatiblePlatforms = CompatiblePlatformsPublic;
		Helper.Get(m_ReleaseNote, out Utf8String ReleaseNotePublic);
		other.ReleaseNote = ReleaseNotePublic;
	}
}
