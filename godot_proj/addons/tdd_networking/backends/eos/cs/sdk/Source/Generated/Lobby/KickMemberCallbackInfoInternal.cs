namespace Epic.OnlineServices.Lobby;

internal struct KickMemberCallbackInfoInternal : ICallbackInfoInternal, IGettable<KickMemberCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_LobbyId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out KickMemberCallbackInfo other)
	{
		other = default(KickMemberCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LobbyId, out Utf8String LobbyIdPublic);
		other.LobbyId = LobbyIdPublic;
	}
}
