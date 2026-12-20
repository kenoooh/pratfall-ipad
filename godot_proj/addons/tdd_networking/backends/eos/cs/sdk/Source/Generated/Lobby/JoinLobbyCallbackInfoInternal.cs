namespace Epic.OnlineServices.Lobby;

internal struct JoinLobbyCallbackInfoInternal : ICallbackInfoInternal, IGettable<JoinLobbyCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_LobbyId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out JoinLobbyCallbackInfo other)
	{
		other = default(JoinLobbyCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LobbyId, out Utf8String LobbyIdPublic);
		other.LobbyId = LobbyIdPublic;
	}
}
