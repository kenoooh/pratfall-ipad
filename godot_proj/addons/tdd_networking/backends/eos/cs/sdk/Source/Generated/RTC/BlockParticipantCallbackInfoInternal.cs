namespace Epic.OnlineServices.RTC;

internal struct BlockParticipantCallbackInfoInternal : ICallbackInfoInternal, IGettable<BlockParticipantCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_RoomName;

	private nint m_ParticipantId;

	private int m_Blocked;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out BlockParticipantCallbackInfo other)
	{
		other = default(BlockParticipantCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_RoomName, out Utf8String RoomNamePublic);
		other.RoomName = RoomNamePublic;
		Helper.Get(m_ParticipantId, out ProductUserId ParticipantIdPublic);
		other.ParticipantId = ParticipantIdPublic;
		Helper.Get(m_Blocked, out bool BlockedPublic);
		other.Blocked = BlockedPublic;
	}
}
