namespace Epic.OnlineServices.Auth;

internal struct LinkAccountCallbackInfoInternal : ICallbackInfoInternal, IGettable<LinkAccountCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_PinGrantInfo;

	private nint m_SelectedAccountId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out LinkAccountCallbackInfo other)
	{
		other = default(LinkAccountCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out EpicAccountId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get<PinGrantInfoInternal, PinGrantInfo>(m_PinGrantInfo, out PinGrantInfo? PinGrantInfoPublic);
		other.PinGrantInfo = PinGrantInfoPublic;
		Helper.Get(m_SelectedAccountId, out EpicAccountId SelectedAccountIdPublic);
		other.SelectedAccountId = SelectedAccountIdPublic;
	}
}
