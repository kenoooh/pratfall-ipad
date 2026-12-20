namespace Epic.OnlineServices.Lobby;

internal struct RTCRoomConnectionChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<RTCRoomConnectionChangedCallbackInfo>
{
	private nint m_ClientData;

	private nint m_LobbyId;

	private nint m_LocalUserId;

	private int m_IsConnected;

	private Result m_DisconnectReason;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out RTCRoomConnectionChangedCallbackInfo other)
	{
		other = default(RTCRoomConnectionChangedCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LobbyId, out Utf8String LobbyIdPublic);
		other.LobbyId = LobbyIdPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_IsConnected, out bool IsConnectedPublic);
		other.IsConnected = IsConnectedPublic;
		other.DisconnectReason = m_DisconnectReason;
	}
}
