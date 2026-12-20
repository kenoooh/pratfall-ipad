namespace Epic.OnlineServices.RTCAudio;

internal struct AudioDevicesChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<AudioDevicesChangedCallbackInfo>
{
	private nint m_ClientData;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out AudioDevicesChangedCallbackInfo other)
	{
		other = default(AudioDevicesChangedCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
	}
}
