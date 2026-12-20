namespace Epic.OnlineServices.PlayerDataStorage;

internal struct FileTransferProgressCallbackInfoInternal : ICallbackInfoInternal, IGettable<FileTransferProgressCallbackInfo>
{
	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_Filename;

	private uint m_BytesTransferred;

	private uint m_TotalFileSizeBytes;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out FileTransferProgressCallbackInfo other)
	{
		other = default(FileTransferProgressCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_Filename, out Utf8String FilenamePublic);
		other.Filename = FilenamePublic;
		other.BytesTransferred = m_BytesTransferred;
		other.TotalFileSizeBytes = m_TotalFileSizeBytes;
	}
}
