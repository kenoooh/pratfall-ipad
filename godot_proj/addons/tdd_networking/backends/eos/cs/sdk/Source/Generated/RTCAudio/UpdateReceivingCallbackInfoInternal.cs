namespace Epic.OnlineServices.RTCAudio;

internal struct UpdateReceivingCallbackInfoInternal : ICallbackInfoInternal, IGettable<UpdateReceivingCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_RoomName;

	private nint m_ParticipantId;

	private int m_AudioEnabled;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out UpdateReceivingCallbackInfo other)
	{
		other = default(UpdateReceivingCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_RoomName, out Utf8String RoomNamePublic);
		other.RoomName = RoomNamePublic;
		Helper.Get(m_ParticipantId, out ProductUserId ParticipantIdPublic);
		other.ParticipantId = ParticipantIdPublic;
		Helper.Get(m_AudioEnabled, out bool AudioEnabledPublic);
		other.AudioEnabled = AudioEnabledPublic;
	}
}
