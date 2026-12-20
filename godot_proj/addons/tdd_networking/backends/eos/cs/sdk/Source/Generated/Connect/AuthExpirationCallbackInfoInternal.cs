namespace Epic.OnlineServices.Connect;

internal struct AuthExpirationCallbackInfoInternal : ICallbackInfoInternal, IGettable<AuthExpirationCallbackInfo>
{
	private nint m_ClientData;

	private nint m_LocalUserId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out AuthExpirationCallbackInfo other)
	{
		other = default(AuthExpirationCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
	}
}
