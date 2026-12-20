namespace Epic.OnlineServices.Sessions;

internal struct UnregisterPlayersCallbackInfoInternal : ICallbackInfoInternal, IGettable<UnregisterPlayersCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_UnregisteredPlayers;

	private uint m_UnregisteredPlayersCount;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out UnregisterPlayersCallbackInfo other)
	{
		other = default(UnregisterPlayersCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_UnregisteredPlayers, out ProductUserId[] UnregisteredPlayersPublic, m_UnregisteredPlayersCount);
		other.UnregisteredPlayers = UnregisteredPlayersPublic;
	}
}
