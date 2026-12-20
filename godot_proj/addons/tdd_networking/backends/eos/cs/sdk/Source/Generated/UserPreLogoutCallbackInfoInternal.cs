namespace Epic.OnlineServices.IntegratedPlatform;

internal struct UserPreLogoutCallbackInfoInternal : ICallbackInfoInternal, IGettable<UserPreLogoutCallbackInfo>
{
	private nint m_ClientData;

	private nint m_PlatformType;

	private nint m_LocalPlatformUserId;

	private nint m_AccountId;

	private nint m_ProductUserId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out UserPreLogoutCallbackInfo other)
	{
		other = default(UserPreLogoutCallbackInfo);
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
	}
}
