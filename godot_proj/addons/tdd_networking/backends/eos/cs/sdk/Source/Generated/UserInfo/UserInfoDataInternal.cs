namespace Epic.OnlineServices.UserInfo;

internal struct UserInfoDataInternal : IGettable<UserInfoData>
{
	private int m_ApiVersion;

	private nint m_UserId;

	private nint m_Country;

	private nint m_DisplayName;

	private nint m_PreferredLanguage;

	private nint m_Nickname;

	private nint m_DisplayNameSanitized;

	public void Get(out UserInfoData other)
	{
		other = default(UserInfoData);
		Helper.Get(m_UserId, out EpicAccountId UserIdPublic);
		other.UserId = UserIdPublic;
		Helper.Get(m_Country, out Utf8String CountryPublic);
		other.Country = CountryPublic;
		Helper.Get(m_DisplayName, out Utf8String DisplayNamePublic);
		other.DisplayName = DisplayNamePublic;
		Helper.Get(m_PreferredLanguage, out Utf8String PreferredLanguagePublic);
		other.PreferredLanguage = PreferredLanguagePublic;
		Helper.Get(m_Nickname, out Utf8String NicknamePublic);
		other.Nickname = NicknamePublic;
		Helper.Get(m_DisplayNameSanitized, out Utf8String DisplayNameSanitizedPublic);
		other.DisplayNameSanitized = DisplayNameSanitizedPublic;
	}
}
