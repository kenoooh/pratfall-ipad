namespace Epic.OnlineServices.Lobby;

internal struct LobbyInviteAcceptedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LobbyInviteAcceptedCallbackInfo>
{
	private nint m_ClientData;

	private nint m_InviteId;

	private nint m_LocalUserId;

	private nint m_TargetUserId;

	private nint m_LobbyId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out LobbyInviteAcceptedCallbackInfo other)
	{
		other = default(LobbyInviteAcceptedCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_InviteId, out Utf8String InviteIdPublic);
		other.InviteId = InviteIdPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_TargetUserId, out ProductUserId TargetUserIdPublic);
		other.TargetUserId = TargetUserIdPublic;
		Helper.Get(m_LobbyId, out Utf8String LobbyIdPublic);
		other.LobbyId = LobbyIdPublic;
	}
}
