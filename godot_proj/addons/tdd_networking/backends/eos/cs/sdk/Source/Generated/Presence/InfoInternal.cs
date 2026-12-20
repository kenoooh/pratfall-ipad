namespace Epic.OnlineServices.Presence;

internal struct InfoInternal : IGettable<Info>
{
	private int m_ApiVersion;

	private Status m_Status;

	private nint m_UserId;

	private nint m_ProductId;

	private nint m_ProductVersion;

	private nint m_Platform;

	private nint m_RichText;

	private int m_RecordsCount;

	private nint m_Records;

	private nint m_ProductName;

	private nint m_IntegratedPlatform;

	public void Get(out Info other)
	{
		other = default(Info);
		other.Status = m_Status;
		Helper.Get(m_UserId, out EpicAccountId UserIdPublic);
		other.UserId = UserIdPublic;
		Helper.Get(m_ProductId, out Utf8String ProductIdPublic);
		other.ProductId = ProductIdPublic;
		Helper.Get(m_ProductVersion, out Utf8String ProductVersionPublic);
		other.ProductVersion = ProductVersionPublic;
		Helper.Get(m_Platform, out Utf8String PlatformPublic);
		other.Platform = PlatformPublic;
		Helper.Get(m_RichText, out Utf8String RichTextPublic);
		other.RichText = RichTextPublic;
		Helper.Get<DataRecordInternal, DataRecord>(m_Records, out var RecordsPublic, m_RecordsCount, isArrayItemAllocated: false);
		other.Records = RecordsPublic;
		Helper.Get(m_ProductName, out Utf8String ProductNamePublic);
		other.ProductName = ProductNamePublic;
		Helper.Get(m_IntegratedPlatform, out Utf8String IntegratedPlatformPublic);
		other.IntegratedPlatform = IntegratedPlatformPublic;
	}
}
