namespace Epic.OnlineServices.Connect;

internal struct TransferDeviceIdAccountCallbackInfoInternal : ICallbackInfoInternal, IGettable<TransferDeviceIdAccountCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_LocalUserId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out TransferDeviceIdAccountCallbackInfo other)
	{
		other = default(TransferDeviceIdAccountCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
	}
}
