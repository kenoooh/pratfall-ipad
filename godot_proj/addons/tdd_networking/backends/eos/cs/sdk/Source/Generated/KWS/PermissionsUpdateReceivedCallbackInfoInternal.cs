namespace Epic.OnlineServices.KWS;

internal struct PermissionsUpdateReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<PermissionsUpdateReceivedCallbackInfo>
{
	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_KWSUserId;

	private nint m_DateOfBirth;

	private int m_IsMinor;

	private nint m_ParentEmail;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out PermissionsUpdateReceivedCallbackInfo other)
	{
		other = default(PermissionsUpdateReceivedCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_KWSUserId, out Utf8String KWSUserIdPublic);
		other.KWSUserId = KWSUserIdPublic;
		Helper.Get(m_DateOfBirth, out Utf8String DateOfBirthPublic);
		other.DateOfBirth = DateOfBirthPublic;
		Helper.Get(m_IsMinor, out bool IsMinorPublic);
		other.IsMinor = IsMinorPublic;
		Helper.Get(m_ParentEmail, out Utf8String ParentEmailPublic);
		other.ParentEmail = ParentEmailPublic;
	}
}
