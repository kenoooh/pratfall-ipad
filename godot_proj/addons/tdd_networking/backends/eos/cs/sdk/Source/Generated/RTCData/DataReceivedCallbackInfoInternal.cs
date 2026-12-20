using System;

namespace Epic.OnlineServices.RTCData;

internal struct DataReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<DataReceivedCallbackInfo>
{
	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_RoomName;

	private uint m_DataLengthBytes;

	private nint m_Data;

	private nint m_ParticipantId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out DataReceivedCallbackInfo other)
	{
		other = default(DataReceivedCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_RoomName, out Utf8String RoomNamePublic);
		other.RoomName = RoomNamePublic;
		Helper.Get(m_Data, out ArraySegment<byte> DataPublic, m_DataLengthBytes);
		other.Data = DataPublic;
		Helper.Get(m_ParticipantId, out ProductUserId ParticipantIdPublic);
		other.ParticipantId = ParticipantIdPublic;
	}
}
