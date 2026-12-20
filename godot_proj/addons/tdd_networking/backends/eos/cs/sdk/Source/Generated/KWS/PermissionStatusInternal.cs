namespace Epic.OnlineServices.KWS;

internal struct PermissionStatusInternal : IGettable<PermissionStatus>
{
	private int m_ApiVersion;

	private nint m_Name;

	private KWSPermissionStatus m_Status;

	public void Get(out PermissionStatus other)
	{
		other = default(PermissionStatus);
		Helper.Get(m_Name, out Utf8String NamePublic);
		other.Name = NamePublic;
		other.Status = m_Status;
	}
}
