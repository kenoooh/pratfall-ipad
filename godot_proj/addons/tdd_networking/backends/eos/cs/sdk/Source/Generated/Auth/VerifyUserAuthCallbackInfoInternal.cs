namespace Epic.OnlineServices.Auth;

internal struct VerifyUserAuthCallbackInfoInternal : ICallbackInfoInternal, IGettable<VerifyUserAuthCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out VerifyUserAuthCallbackInfo other)
	{
		other = default(VerifyUserAuthCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
	}
}
