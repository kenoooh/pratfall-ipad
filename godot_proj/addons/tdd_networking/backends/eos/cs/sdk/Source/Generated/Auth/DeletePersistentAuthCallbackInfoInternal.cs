namespace Epic.OnlineServices.Auth;

internal struct DeletePersistentAuthCallbackInfoInternal : ICallbackInfoInternal, IGettable<DeletePersistentAuthCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out DeletePersistentAuthCallbackInfo other)
	{
		other = default(DeletePersistentAuthCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
	}
}
