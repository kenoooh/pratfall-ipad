namespace Epic.OnlineServices.RTCAudio;

internal struct UpdateParticipantVolumeCallbackInfoInternal : ICallbackInfoInternal, IGettable<UpdateParticipantVolumeCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_RoomName;

	private nint m_ParticipantId;

	private float m_Volume;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out UpdateParticipantVolumeCallbackInfo other)
	{
		other = default(UpdateParticipantVolumeCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_RoomName, out Utf8String RoomNamePublic);
		other.RoomName = RoomNamePublic;
		Helper.Get(m_ParticipantId, out ProductUserId ParticipantIdPublic);
		other.ParticipantId = ParticipantIdPublic;
		other.Volume = m_Volume;
	}
}
