namespace Epic.OnlineServices.Lobby;

internal struct LobbyUpdateReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LobbyUpdateReceivedCallbackInfo>
{
	private nint m_ClientData;

	private nint m_LobbyId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out LobbyUpdateReceivedCallbackInfo other)
	{
		other = default(LobbyUpdateReceivedCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LobbyId, out Utf8String LobbyIdPublic);
		other.LobbyId = LobbyIdPublic;
	}
}
