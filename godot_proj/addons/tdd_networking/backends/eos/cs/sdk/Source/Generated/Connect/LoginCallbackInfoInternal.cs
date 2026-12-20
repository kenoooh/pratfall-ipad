namespace Epic.OnlineServices.Connect;

internal struct LoginCallbackInfoInternal : ICallbackInfoInternal, IGettable<LoginCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_ContinuanceToken;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out LoginCallbackInfo other)
	{
		other = default(LoginCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_ContinuanceToken, out ContinuanceToken ContinuanceTokenPublic);
		other.ContinuanceToken = ContinuanceTokenPublic;
	}
}
