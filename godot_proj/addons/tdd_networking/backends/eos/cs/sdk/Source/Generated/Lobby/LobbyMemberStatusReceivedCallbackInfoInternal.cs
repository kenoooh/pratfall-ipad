namespace Epic.OnlineServices.Lobby;

internal struct LobbyMemberStatusReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LobbyMemberStatusReceivedCallbackInfo>
{
	private nint m_ClientData;

	private nint m_LobbyId;

	private nint m_TargetUserId;

	private LobbyMemberStatus m_CurrentStatus;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out LobbyMemberStatusReceivedCallbackInfo other)
	{
		other = default(LobbyMemberStatusReceivedCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LobbyId, out Utf8String LobbyIdPublic);
		other.LobbyId = LobbyIdPublic;
		Helper.Get(m_TargetUserId, out ProductUserId TargetUserIdPublic);
		other.TargetUserId = TargetUserIdPublic;
		other.CurrentStatus = m_CurrentStatus;
	}
}
