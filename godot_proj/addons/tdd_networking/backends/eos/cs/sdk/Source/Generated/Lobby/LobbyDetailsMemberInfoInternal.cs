namespace Epic.OnlineServices.Lobby;

internal struct LobbyDetailsMemberInfoInternal : IGettable<LobbyDetailsMemberInfo>
{
	private int m_ApiVersion;

	private nint m_UserId;

	private uint m_Platform;

	private int m_AllowsCrossplay;

	public void Get(out LobbyDetailsMemberInfo other)
	{
		other = default(LobbyDetailsMemberInfo);
		Helper.Get(m_UserId, out ProductUserId UserIdPublic);
		other.UserId = UserIdPublic;
		other.Platform = m_Platform;
		Helper.Get(m_AllowsCrossplay, out bool AllowsCrossplayPublic);
		other.AllowsCrossplay = AllowsCrossplayPublic;
	}
}
