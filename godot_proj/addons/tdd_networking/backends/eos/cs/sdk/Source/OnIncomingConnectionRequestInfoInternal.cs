namespace Epic.OnlineServices.P2P;

internal struct OnIncomingConnectionRequestInfoInternal : ICallbackInfoInternal, IGettable<OnIncomingConnectionRequestInfo>
{
	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_RemoteUserId;

	private nint m_SocketId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out OnIncomingConnectionRequestInfo other)
	{
		other = default(OnIncomingConnectionRequestInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_RemoteUserId, out ProductUserId RemoteUserIdPublic);
		other.RemoteUserId = RemoteUserIdPublic;
		Helper.Get<SocketIdInternal, SocketId>(m_SocketId, out SocketId? SocketIdPublic);
		other.SocketId = SocketIdPublic;
	}
}
