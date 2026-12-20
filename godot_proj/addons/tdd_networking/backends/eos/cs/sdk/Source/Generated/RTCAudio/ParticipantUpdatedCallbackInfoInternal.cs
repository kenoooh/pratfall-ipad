namespace Epic.OnlineServices.RTCAudio;

internal struct ParticipantUpdatedCallbackInfoInternal : ICallbackInfoInternal, IGettable<ParticipantUpdatedCallbackInfo>
{
	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_RoomName;

	private nint m_ParticipantId;

	private int m_Speaking;

	private RTCAudioStatus m_AudioStatus;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out ParticipantUpdatedCallbackInfo other)
	{
		other = default(ParticipantUpdatedCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_RoomName, out Utf8String RoomNamePublic);
		other.RoomName = RoomNamePublic;
		Helper.Get(m_ParticipantId, out ProductUserId ParticipantIdPublic);
		other.ParticipantId = ParticipantIdPublic;
		Helper.Get(m_Speaking, out bool SpeakingPublic);
		other.Speaking = SpeakingPublic;
		other.AudioStatus = m_AudioStatus;
	}
}
