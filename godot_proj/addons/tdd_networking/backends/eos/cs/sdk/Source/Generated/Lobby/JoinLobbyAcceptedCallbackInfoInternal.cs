namespace Epic.OnlineServices.Lobby;

internal struct JoinLobbyAcceptedCallbackInfoInternal : ICallbackInfoInternal, IGettable<JoinLobbyAcceptedCallbackInfo>
{
	private nint m_ClientData;

	private nint m_LocalUserId;

	private ulong m_UiEventId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out JoinLobbyAcceptedCallbackInfo other)
	{
		other = default(JoinLobbyAcceptedCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		other.UiEventId = m_UiEventId;
	}
}
