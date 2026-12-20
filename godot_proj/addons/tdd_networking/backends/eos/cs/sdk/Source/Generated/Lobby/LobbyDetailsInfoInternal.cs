namespace Epic.OnlineServices.Lobby;

internal struct LobbyDetailsInfoInternal : IGettable<LobbyDetailsInfo>
{
	private int m_ApiVersion;

	private nint m_LobbyId;

	private nint m_LobbyOwnerUserId;

	private LobbyPermissionLevel m_PermissionLevel;

	private uint m_AvailableSlots;

	private uint m_MaxMembers;

	private int m_AllowInvites;

	private nint m_BucketId;

	private int m_AllowHostMigration;

	private int m_RTCRoomEnabled;

	private int m_AllowJoinById;

	private int m_RejoinAfterKickRequiresInvite;

	private int m_PresenceEnabled;

	private nint m_AllowedPlatformIds;

	private uint m_AllowedPlatformIdsCount;

	public void Get(out LobbyDetailsInfo other)
	{
		other = default(LobbyDetailsInfo);
		Helper.Get(m_LobbyId, out Utf8String LobbyIdPublic);
		other.LobbyId = LobbyIdPublic;
		Helper.Get(m_LobbyOwnerUserId, out ProductUserId LobbyOwnerUserIdPublic);
		other.LobbyOwnerUserId = LobbyOwnerUserIdPublic;
		other.PermissionLevel = m_PermissionLevel;
		other.AvailableSlots = m_AvailableSlots;
		other.MaxMembers = m_MaxMembers;
		Helper.Get(m_AllowInvites, out bool AllowInvitesPublic);
		other.AllowInvites = AllowInvitesPublic;
		Helper.Get(m_BucketId, out Utf8String BucketIdPublic);
		other.BucketId = BucketIdPublic;
		Helper.Get(m_AllowHostMigration, out bool AllowHostMigrationPublic);
		other.AllowHostMigration = AllowHostMigrationPublic;
		Helper.Get(m_RTCRoomEnabled, out bool RTCRoomEnabledPublic);
		other.RTCRoomEnabled = RTCRoomEnabledPublic;
		Helper.Get(m_AllowJoinById, out bool AllowJoinByIdPublic);
		other.AllowJoinById = AllowJoinByIdPublic;
		Helper.Get(m_RejoinAfterKickRequiresInvite, out bool RejoinAfterKickRequiresInvitePublic);
		other.RejoinAfterKickRequiresInvite = RejoinAfterKickRequiresInvitePublic;
		Helper.Get(m_PresenceEnabled, out bool PresenceEnabledPublic);
		other.PresenceEnabled = PresenceEnabledPublic;
		Helper.Get(m_AllowedPlatformIds, out uint[] AllowedPlatformIdsPublic, m_AllowedPlatformIdsCount, false);
		other.AllowedPlatformIds = AllowedPlatformIdsPublic;
	}
}
