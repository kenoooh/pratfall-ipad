namespace Epic.OnlineServices.RTCAudio;

internal struct OnUnregisterPlatformUserCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnUnregisterPlatformUserCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_PlatformUserId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out OnUnregisterPlatformUserCallbackInfo other)
	{
		other = default(OnUnregisterPlatformUserCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_PlatformUserId, out Utf8String PlatformUserIdPublic);
		other.PlatformUserId = PlatformUserIdPublic;
	}
}
