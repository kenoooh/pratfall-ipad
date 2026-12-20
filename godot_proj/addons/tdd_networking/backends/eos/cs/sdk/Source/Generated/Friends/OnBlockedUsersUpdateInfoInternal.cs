namespace Epic.OnlineServices.Friends;

internal struct OnBlockedUsersUpdateInfoInternal : ICallbackInfoInternal, IGettable<OnBlockedUsersUpdateInfo>
{
	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_TargetUserId;

	private int m_Blocked;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out OnBlockedUsersUpdateInfo other)
	{
		other = default(OnBlockedUsersUpdateInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out EpicAccountId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_TargetUserId, out EpicAccountId TargetUserIdPublic);
		other.TargetUserId = TargetUserIdPublic;
		Helper.Get(m_Blocked, out bool BlockedPublic);
		other.Blocked = BlockedPublic;
	}
}
