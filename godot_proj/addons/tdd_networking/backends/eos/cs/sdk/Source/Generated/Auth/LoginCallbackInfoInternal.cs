namespace Epic.OnlineServices.Auth;

internal struct LoginCallbackInfoInternal : ICallbackInfoInternal, IGettable<LoginCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_PinGrantInfo;

	private nint m_ContinuanceToken;

	private nint m_AccountFeatureRestrictedInfo_DEPRECATED;

	private nint m_SelectedAccountId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out LoginCallbackInfo other)
	{
		other = default(LoginCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out EpicAccountId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get<PinGrantInfoInternal, PinGrantInfo>(m_PinGrantInfo, out PinGrantInfo? PinGrantInfoPublic);
		other.PinGrantInfo = PinGrantInfoPublic;
		Helper.Get(m_ContinuanceToken, out ContinuanceToken ContinuanceTokenPublic);
		other.ContinuanceToken = ContinuanceTokenPublic;
		Helper.Get<AccountFeatureRestrictedInfoInternal, AccountFeatureRestrictedInfo>(m_AccountFeatureRestrictedInfo_DEPRECATED, out AccountFeatureRestrictedInfo? AccountFeatureRestrictedInfo_DEPRECATEDPublic);
		other.AccountFeatureRestrictedInfo_DEPRECATED = AccountFeatureRestrictedInfo_DEPRECATEDPublic;
		Helper.Get(m_SelectedAccountId, out EpicAccountId SelectedAccountIdPublic);
		other.SelectedAccountId = SelectedAccountIdPublic;
	}
}
