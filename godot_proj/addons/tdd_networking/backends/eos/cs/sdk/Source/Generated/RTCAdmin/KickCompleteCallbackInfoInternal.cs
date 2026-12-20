namespace Epic.OnlineServices.RTCAdmin;

internal struct KickCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<KickCompleteCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out KickCompleteCallbackInfo other)
	{
		other = default(KickCompleteCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
	}
}
