namespace Epic.OnlineServices.RTCAdmin;

internal struct UserTokenInternal : IGettable<UserToken>
{
	private int m_ApiVersion;

	private nint m_ProductUserId;

	private nint m_Token;

	public void Get(out UserToken other)
	{
		other = default(UserToken);
		Helper.Get(m_ProductUserId, out ProductUserId ProductUserIdPublic);
		other.ProductUserId = ProductUserIdPublic;
		Helper.Get(m_Token, out Utf8String TokenPublic);
		other.Token = TokenPublic;
	}
}
