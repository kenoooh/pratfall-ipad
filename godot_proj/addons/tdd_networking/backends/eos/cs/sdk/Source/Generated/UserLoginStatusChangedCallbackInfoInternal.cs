namespace Epic.OnlineServices.IntegratedPlatform;

internal struct UserLoginStatusChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<UserLoginStatusChangedCallbackInfo>
{
	private nint m_ClientData;

	private nint m_PlatformType;

	private nint m_LocalPlatformUserId;

	private nint m_AccountId;

	private nint m_ProductUserId;

	private LoginStatus m_PreviousLoginStatus;

	private LoginStatus m_CurrentLoginStatus;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out UserLoginStatusChangedCallbackInfo other)
	{
		other = default(UserLoginStatusChangedCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_PlatformType, out Utf8String PlatformTypePublic);
		other.PlatformType = PlatformTypePublic;
		Helper.Get(m_LocalPlatformUserId, out Utf8String LocalPlatformUserIdPublic);
		other.LocalPlatformUserId = LocalPlatformUserIdPublic;
		Helper.Get(m_AccountId, out EpicAccountId AccountIdPublic);
		other.AccountId = AccountIdPublic;
		Helper.Get(m_ProductUserId, out ProductUserId ProductUserIdPublic);
		other.ProductUserId = ProductUserIdPublic;
		other.PreviousLoginStatus = m_PreviousLoginStatus;
		other.CurrentLoginStatus = m_CurrentLoginStatus;
	}
}
