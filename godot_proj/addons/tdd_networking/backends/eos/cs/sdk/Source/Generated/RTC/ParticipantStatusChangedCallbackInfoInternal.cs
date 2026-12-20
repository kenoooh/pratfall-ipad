namespace Epic.OnlineServices.RTC;

internal struct ParticipantStatusChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<ParticipantStatusChangedCallbackInfo>
{
	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_RoomName;

	private nint m_ParticipantId;

	private RTCParticipantStatus m_ParticipantStatus;

	private uint m_ParticipantMetadataCount;

	private nint m_ParticipantMetadata;

	private int m_ParticipantInBlocklist;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out ParticipantStatusChangedCallbackInfo other)
	{
		other = default(ParticipantStatusChangedCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_RoomName, out Utf8String RoomNamePublic);
		other.RoomName = RoomNamePublic;
		Helper.Get(m_ParticipantId, out ProductUserId ParticipantIdPublic);
		other.ParticipantId = ParticipantIdPublic;
		other.ParticipantStatus = m_ParticipantStatus;
		Helper.Get<ParticipantMetadataInternal, ParticipantMetadata>(m_ParticipantMetadata, out var ParticipantMetadataPublic, m_ParticipantMetadataCount, isArrayItemAllocated: false);
		other.ParticipantMetadata = ParticipantMetadataPublic;
		Helper.Get(m_ParticipantInBlocklist, out bool ParticipantInBlocklistPublic);
		other.ParticipantInBlocklist = ParticipantInBlocklistPublic;
	}
}
