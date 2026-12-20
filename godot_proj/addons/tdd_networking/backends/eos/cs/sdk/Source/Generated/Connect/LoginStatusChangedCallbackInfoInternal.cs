namespace Epic.OnlineServices.Connect;

internal struct LoginStatusChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<LoginStatusChangedCallbackInfo>
{
	private nint m_ClientData;

	private nint m_LocalUserId;

	private LoginStatus m_PreviousStatus;

	private LoginStatus m_CurrentStatus;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out LoginStatusChangedCallbackInfo other)
	{
		other = default(LoginStatusChangedCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		other.PreviousStatus = m_PreviousStatus;
		other.CurrentStatus = m_CurrentStatus;
	}
}
