namespace Epic.OnlineServices.RTCAudio;

internal struct AudioOutputDeviceInfoInternal : IGettable<AudioOutputDeviceInfo>
{
	private int m_ApiVersion;

	private int m_DefaultDevice;

	private nint m_DeviceId;

	private nint m_DeviceName;

	public void Get(out AudioOutputDeviceInfo other)
	{
		other = default(AudioOutputDeviceInfo);
		Helper.Get(m_DefaultDevice, out bool DefaultDevicePublic);
		other.DefaultDevice = DefaultDevicePublic;
		Helper.Get(m_DeviceId, out Utf8String DeviceIdPublic);
		other.DeviceId = DeviceIdPublic;
		Helper.Get(m_DeviceName, out Utf8String DeviceNamePublic);
		other.DeviceName = DeviceNamePublic;
	}
}
