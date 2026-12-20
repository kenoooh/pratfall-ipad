namespace Epic.OnlineServices.Sessions;

internal struct SessionDetailsSettingsInternal : IGettable<SessionDetailsSettings>
{
	private int m_ApiVersion;

	private nint m_BucketId;

	private uint m_NumPublicConnections;

	private int m_AllowJoinInProgress;

	private OnlineSessionPermissionLevel m_PermissionLevel;

	private int m_InvitesAllowed;

	private int m_SanctionsEnabled;

	private nint m_AllowedPlatformIds;

	private uint m_AllowedPlatformIdsCount;

	public void Get(out SessionDetailsSettings other)
	{
		other = default(SessionDetailsSettings);
		Helper.Get(m_BucketId, out Utf8String BucketIdPublic);
		other.BucketId = BucketIdPublic;
		other.NumPublicConnections = m_NumPublicConnections;
		Helper.Get(m_AllowJoinInProgress, out bool AllowJoinInProgressPublic);
		other.AllowJoinInProgress = AllowJoinInProgressPublic;
		other.PermissionLevel = m_PermissionLevel;
		Helper.Get(m_InvitesAllowed, out bool InvitesAllowedPublic);
		other.InvitesAllowed = InvitesAllowedPublic;
		Helper.Get(m_SanctionsEnabled, out bool SanctionsEnabledPublic);
		other.SanctionsEnabled = SanctionsEnabledPublic;
		Helper.Get(m_AllowedPlatformIds, out uint[] AllowedPlatformIdsPublic, m_AllowedPlatformIdsCount, false);
		other.AllowedPlatformIds = AllowedPlatformIdsPublic;
	}
}
