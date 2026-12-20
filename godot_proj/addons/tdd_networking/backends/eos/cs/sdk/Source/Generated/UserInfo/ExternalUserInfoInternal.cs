namespace Epic.OnlineServices.UserInfo;

internal struct ExternalUserInfoInternal : IGettable<ExternalUserInfo>
{
	private int m_ApiVersion;

	private ExternalAccountType m_AccountType;

	private nint m_AccountId;

	private nint m_DisplayName;

	private nint m_DisplayNameSanitized;

	public void Get(out ExternalUserInfo other)
	{
		other = default(ExternalUserInfo);
		other.AccountType = m_AccountType;
		Helper.Get(m_AccountId, out Utf8String AccountIdPublic);
		other.AccountId = AccountIdPublic;
		Helper.Get(m_DisplayName, out Utf8String DisplayNamePublic);
		other.DisplayName = DisplayNamePublic;
		Helper.Get(m_DisplayNameSanitized, out Utf8String DisplayNameSanitizedPublic);
		other.DisplayNameSanitized = DisplayNameSanitizedPublic;
	}
}
