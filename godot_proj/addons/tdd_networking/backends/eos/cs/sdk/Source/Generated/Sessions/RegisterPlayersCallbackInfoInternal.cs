namespace Epic.OnlineServices.Sessions;

internal struct RegisterPlayersCallbackInfoInternal : ICallbackInfoInternal, IGettable<RegisterPlayersCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_RegisteredPlayers;

	private uint m_RegisteredPlayersCount;

	private nint m_SanctionedPlayers;

	private uint m_SanctionedPlayersCount;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out RegisterPlayersCallbackInfo other)
	{
		other = default(RegisterPlayersCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_RegisteredPlayers, out ProductUserId[] RegisteredPlayersPublic, m_RegisteredPlayersCount);
		other.RegisteredPlayers = RegisteredPlayersPublic;
		Helper.Get(m_SanctionedPlayers, out ProductUserId[] SanctionedPlayersPublic, m_SanctionedPlayersCount);
		other.SanctionedPlayers = SanctionedPlayersPublic;
	}
}
