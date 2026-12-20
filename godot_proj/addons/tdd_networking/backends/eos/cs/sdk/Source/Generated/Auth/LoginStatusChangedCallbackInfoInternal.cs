namespace Epic.OnlineServices.Auth;

internal struct LoginStatusChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LoginStatusChangedCallbackInfo>
{
	private nint m_ClientData;

	private nint m_LocalUserId;

	private LoginStatus m_PrevStatus;

	private LoginStatus m_CurrentStatus;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out LoginStatusChangedCallbackInfo other)
	{
		other = default(LoginStatusChangedCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out EpicAccountId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		other.PrevStatus = m_PrevStatus;
		other.CurrentStatus = m_CurrentStatus;
	}
}
