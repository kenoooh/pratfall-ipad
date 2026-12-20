namespace Epic.OnlineServices.Lobby;

internal struct LeaveLobbyRequestedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LeaveLobbyRequestedCallbackInfo>
{
	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_LobbyId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out LeaveLobbyRequestedCallbackInfo other)
	{
		other = default(LeaveLobbyRequestedCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_LobbyId, out Utf8String LobbyIdPublic);
		other.LobbyId = LobbyIdPublic;
	}
}
