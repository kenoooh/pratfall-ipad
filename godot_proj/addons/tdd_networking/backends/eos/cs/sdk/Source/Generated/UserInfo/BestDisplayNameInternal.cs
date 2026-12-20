namespace Epic.OnlineServices.UserInfo;

internal struct BestDisplayNameInternal : IGettable<BestDisplayName>
{
	private int m_ApiVersion;

	private nint m_UserId;

	private nint m_DisplayName;

	private nint m_DisplayNameSanitized;

	private nint m_Nickname;

	private uint m_PlatformType;

	public void Get(out BestDisplayName other)
	{
		other = default(BestDisplayName);
		Helper.Get(m_UserId, out EpicAccountId UserIdPublic);
		other.UserId = UserIdPublic;
		Helper.Get(m_DisplayName, out Utf8String DisplayNamePublic);
		other.DisplayName = DisplayNamePublic;
		Helper.Get(m_DisplayNameSanitized, out Utf8String DisplayNameSanitizedPublic);
		other.DisplayNameSanitized = DisplayNameSanitizedPublic;
		Helper.Get(m_Nickname, out Utf8String NicknamePublic);
		other.Nickname = NicknamePublic;
		other.PlatformType = m_PlatformType;
	}
}
