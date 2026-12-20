namespace Epic.OnlineServices.RTCAudio;

internal struct OnSetInputDeviceSettingsCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnSetInputDeviceSettingsCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_RealDeviceId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out OnSetInputDeviceSettingsCallbackInfo other)
	{
		other = default(OnSetInputDeviceSettingsCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_RealDeviceId, out Utf8String RealDeviceIdPublic);
		other.RealDeviceId = RealDeviceIdPublic;
	}
}
