namespace Epic.OnlineServices.Auth;

internal struct VerifyIdTokenCallbackInfoInternal : ICallbackInfoInternal, IGettable<VerifyIdTokenCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_ApplicationId;

	private nint m_ClientId;

	private nint m_ProductId;

	private nint m_SandboxId;

	private nint m_DeploymentId;

	private nint m_DisplayName;

	private int m_IsExternalAccountInfoPresent;

	private ExternalAccountType m_ExternalAccountIdType;

	private nint m_ExternalAccountId;

	private nint m_ExternalAccountDisplayName;

	private nint m_Platform;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out VerifyIdTokenCallbackInfo other)
	{
		other = default(VerifyIdTokenCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_ApplicationId, out Utf8String ApplicationIdPublic);
		other.ApplicationId = ApplicationIdPublic;
		Helper.Get(m_ClientId, out Utf8String ClientIdPublic);
		other.ClientId = ClientIdPublic;
		Helper.Get(m_ProductId, out Utf8String ProductIdPublic);
		other.ProductId = ProductIdPublic;
		Helper.Get(m_SandboxId, out Utf8String SandboxIdPublic);
		other.SandboxId = SandboxIdPublic;
		Helper.Get(m_DeploymentId, out Utf8String DeploymentIdPublic);
		other.DeploymentId = DeploymentIdPublic;
		Helper.Get(m_DisplayName, out Utf8String DisplayNamePublic);
		other.DisplayName = DisplayNamePublic;
		Helper.Get(m_IsExternalAccountInfoPresent, out bool IsExternalAccountInfoPresentPublic);
		other.IsExternalAccountInfoPresent = IsExternalAccountInfoPresentPublic;
		other.ExternalAccountIdType = m_ExternalAccountIdType;
		Helper.Get(m_ExternalAccountId, out Utf8String ExternalAccountIdPublic);
		other.ExternalAccountId = ExternalAccountIdPublic;
		Helper.Get(m_ExternalAccountDisplayName, out Utf8String ExternalAccountDisplayNamePublic);
		other.ExternalAccountDisplayName = ExternalAccountDisplayNamePublic;
		Helper.Get(m_Platform, out Utf8String PlatformPublic);
		other.Platform = PlatformPublic;
	}
}
