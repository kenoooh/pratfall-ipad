namespace Epic.OnlineServices.Connect;

internal struct DeleteDeviceIdCallbackInfoInternal : ICallbackInfoInternal, IGettable<DeleteDeviceIdCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out DeleteDeviceIdCallbackInfo other)
	{
		other = default(DeleteDeviceIdCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
	}
}
