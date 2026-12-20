namespace Epic.OnlineServices.KWS;

internal struct CreateUserCallbackInfoInternal : ICallbackInfoInternal, IGettable<CreateUserCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_KWSUserId;

	private int m_IsMinor;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out CreateUserCallbackInfo other)
	{
		other = default(CreateUserCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_KWSUserId, out Utf8String KWSUserIdPublic);
		other.KWSUserId = KWSUserIdPublic;
		Helper.Get(m_IsMinor, out bool IsMinorPublic);
		other.IsMinor = IsMinorPublic;
	}
}
