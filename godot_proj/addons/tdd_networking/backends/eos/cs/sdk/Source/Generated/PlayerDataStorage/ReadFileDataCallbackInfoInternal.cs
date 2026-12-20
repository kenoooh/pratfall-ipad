using System;

namespace Epic.OnlineServices.PlayerDataStorage;

internal struct ReadFileDataCallbackInfoInternal : ICallbackInfoInternal, IGettable<ReadFileDataCallbackInfo>
{
	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_Filename;

	private uint m_TotalFileSizeBytes;

	private int m_IsLastChunk;

	private uint m_DataChunkLengthBytes;

	private nint m_DataChunk;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out ReadFileDataCallbackInfo other)
	{
		other = default(ReadFileDataCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_Filename, out Utf8String FilenamePublic);
		other.Filename = FilenamePublic;
		other.TotalFileSizeBytes = m_TotalFileSizeBytes;
		Helper.Get(m_IsLastChunk, out bool IsLastChunkPublic);
		other.IsLastChunk = IsLastChunkPublic;
		Helper.Get(m_DataChunk, out ArraySegment<byte> DataChunkPublic, m_DataChunkLengthBytes);
		other.DataChunk = DataChunkPublic;
	}
}
