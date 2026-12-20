namespace Epic.OnlineServices.Lobby;

internal struct LobbyInviteReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LobbyInviteReceivedCallbackInfo>
{
	private nint m_ClientData;

	private nint m_InviteId;

	private nint m_LocalUserId;

	private nint m_TargetUserId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out LobbyInviteReceivedCallbackInfo other)
	{
		other = default(LobbyInviteReceivedCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_InviteId, out Utf8String InviteIdPublic);
		other.InviteId = InviteIdPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_TargetUserId, out ProductUserId TargetUserIdPublic);
		other.TargetUserId = TargetUserIdPublic;
	}
}
