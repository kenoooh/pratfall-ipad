namespace Epic.OnlineServices.Connect;

internal struct VerifyIdTokenCallbackInfoInternal : ICallbackInfoInternal, IGettable<VerifyIdTokenCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_ProductUserId;

	private int m_IsAccountInfoPresent;

	private ExternalAccountType m_AccountIdType;

	private nint m_AccountId;

	private nint m_Platform;

	private nint m_DeviceType;

	private nint m_ClientId;

	private nint m_ProductId;

	private nint m_SandboxId;

	private nint m_DeploymentId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out VerifyIdTokenCallbackInfo other)
	{
		other = default(VerifyIdTokenCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_ProductUserId, out ProductUserId ProductUserIdPublic);
		other.ProductUserId = ProductUserIdPublic;
		Helper.Get(m_IsAccountInfoPresent, out bool IsAccountInfoPresentPublic);
		other.IsAccountInfoPresent = IsAccountInfoPresentPublic;
		other.AccountIdType = m_AccountIdType;
		Helper.Get(m_AccountId, out Utf8String AccountIdPublic);
		other.AccountId = AccountIdPublic;
		Helper.Get(m_Platform, out Utf8String PlatformPublic);
		other.Platform = PlatformPublic;
		Helper.Get(m_DeviceType, out Utf8String DeviceTypePublic);
		other.DeviceType = DeviceTypePublic;
		Helper.Get(m_ClientId, out Utf8String ClientIdPublic);
		other.ClientId = ClientIdPublic;
		Helper.Get(m_ProductId, out Utf8String ProductIdPublic);
		other.ProductId = ProductIdPublic;
		Helper.Get(m_SandboxId, out Utf8String SandboxIdPublic);
		other.SandboxId = SandboxIdPublic;
		Helper.Get(m_DeploymentId, out Utf8String DeploymentIdPublic);
		other.DeploymentId = DeploymentIdPublic;
	}
}
