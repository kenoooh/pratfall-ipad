using System;

namespace Epic.OnlineServices.RTCAudio;

internal struct SetAudioInputSettingsOptionsInternal : ISettable<SetAudioInputSettingsOptions>, IDisposable
{
	private int m_ApiVersion;

	private nint m_LocalUserId;

	private nint m_DeviceId;

	private float m_Volume;

	private int m_PlatformAEC;

	public void Set(ref SetAudioInputSettingsOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set((Handle)other.LocalUserId, ref m_LocalUserId);
		Helper.Set(other.DeviceId, ref m_DeviceId);
		m_Volume = other.Volume;
		Helper.Set(other.PlatformAEC, ref m_PlatformAEC);
	}

	public void Dispose()
	{
		Helper.Dispose(ref m_LocalUserId);
		Helper.Dispose(ref m_DeviceId);
	}
}
