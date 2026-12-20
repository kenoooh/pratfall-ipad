using System;

namespace Epic.OnlineServices.PlayerDataStorage;

internal struct FileMetadataInternal : IGettable<FileMetadata>
{
	private int m_ApiVersion;

	private uint m_FileSizeBytes;

	private nint m_MD5Hash;

	private nint m_Filename;

	private long m_LastModifiedTime;

	private uint m_UnencryptedDataSizeBytes;

	public void Get(out FileMetadata other)
	{
		other = default(FileMetadata);
		other.FileSizeBytes = m_FileSizeBytes;
		Helper.Get(m_MD5Hash, out Utf8String MD5HashPublic);
		other.MD5Hash = MD5HashPublic;
		Helper.Get(m_Filename, out Utf8String FilenamePublic);
		other.Filename = FilenamePublic;
		Helper.Get(m_LastModifiedTime, out DateTimeOffset? LastModifiedTimePublic);
		other.LastModifiedTime = LastModifiedTimePublic;
		other.UnencryptedDataSizeBytes = m_UnencryptedDataSizeBytes;
	}
}
