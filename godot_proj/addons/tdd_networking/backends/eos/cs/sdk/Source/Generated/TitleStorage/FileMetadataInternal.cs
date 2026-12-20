namespace Epic.OnlineServices.TitleStorage;

internal struct FileMetadataInternal : IGettable<FileMetadata>
{
	private int m_ApiVersion;

	private uint m_FileSizeBytes;

	private nint m_MD5Hash;

	private nint m_Filename;

	private uint m_UnencryptedDataSizeBytes;

	public void Get(out FileMetadata other)
	{
		other = default(FileMetadata);
		other.FileSizeBytes = m_FileSizeBytes;
		Helper.Get(m_MD5Hash, out Utf8String MD5HashPublic);
		other.MD5Hash = MD5HashPublic;
		Helper.Get(m_Filename, out Utf8String FilenamePublic);
		other.Filename = FilenamePublic;
		other.UnencryptedDataSizeBytes = m_UnencryptedDataSizeBytes;
	}
}
