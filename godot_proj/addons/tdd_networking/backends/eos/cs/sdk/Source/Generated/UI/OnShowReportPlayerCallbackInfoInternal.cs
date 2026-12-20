namespace Epic.OnlineServices.UI;

internal struct OnShowReportPlayerCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnShowReportPlayerCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_TargetUserId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out OnShowReportPlayerCallbackInfo other)
	{
		other = default(OnShowReportPlayerCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out EpicAccountId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_TargetUserId, out EpicAccountId TargetUserIdPublic);
		other.TargetUserId = TargetUserIdPublic;
	}
}
