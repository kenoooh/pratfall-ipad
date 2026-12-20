namespace Epic.OnlineServices.Friends;

internal struct OnFriendsUpdateInfoInternal : ICallbackInfoInternal, IGettable<OnFriendsUpdateInfo>
{
	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_TargetUserId;

	private FriendsStatus m_PreviousStatus;

	private FriendsStatus m_CurrentStatus;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out OnFriendsUpdateInfo other)
	{
		other = default(OnFriendsUpdateInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out EpicAccountId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_TargetUserId, out EpicAccountId TargetUserIdPublic);
		other.TargetUserId = TargetUserIdPublic;
		other.PreviousStatus = m_PreviousStatus;
		other.CurrentStatus = m_CurrentStatus;
	}
}
