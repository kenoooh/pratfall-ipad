namespace Epic.OnlineServices.AntiCheatCommon;

internal struct OnClientAuthStatusChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnClientAuthStatusChangedCallbackInfo>
{
	private nint m_ClientData;

	private nint m_ClientHandle;

	private AntiCheatCommonClientAuthStatus m_ClientAuthStatus;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out OnClientAuthStatusChangedCallbackInfo other)
	{
		other = default(OnClientAuthStatusChangedCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		other.ClientHandle = m_ClientHandle;
		other.ClientAuthStatus = m_ClientAuthStatus;
	}
}
