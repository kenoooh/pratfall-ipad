namespace Epic.OnlineServices.PlayerDataStorage;

internal struct WriteFileDataCallbackInfoInternal : ICallbackInfoInternal, IGettable<WriteFileDataCallbackInfo>
{
	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_Filename;

	private uint m_DataBufferLengthBytes;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out WriteFileDataCallbackInfo other)
	{
		other = default(WriteFileDataCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_Filename, out Utf8String FilenamePublic);
		other.Filename = FilenamePublic;
		other.DataBufferLengthBytes = m_DataBufferLengthBytes;
	}
}
