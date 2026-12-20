namespace Epic.OnlineServices.Auth;

internal struct PinGrantInfoInternal : IGettable<PinGrantInfo>
{
	private int m_ApiVersion;

	private nint m_UserCode;

	private nint m_VerificationURI;

	private int m_ExpiresIn;

	private nint m_VerificationURIComplete;

	public void Get(out PinGrantInfo other)
	{
		other = default(PinGrantInfo);
		Helper.Get(m_UserCode, out Utf8String UserCodePublic);
		other.UserCode = UserCodePublic;
		Helper.Get(m_VerificationURI, out Utf8String VerificationURIPublic);
		other.VerificationURI = VerificationURIPublic;
		other.ExpiresIn = m_ExpiresIn;
		Helper.Get(m_VerificationURIComplete, out Utf8String VerificationURICompletePublic);
		other.VerificationURIComplete = VerificationURICompletePublic;
	}
}
