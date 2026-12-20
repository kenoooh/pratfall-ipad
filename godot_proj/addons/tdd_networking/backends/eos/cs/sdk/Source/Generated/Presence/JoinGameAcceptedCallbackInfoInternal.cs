namespace Epic.OnlineServices.Presence;

internal struct JoinGameAcceptedCallbackInfoInternal : ICallbackInfoInternal, IGettable<JoinGameAcceptedCallbackInfo>
{
	private nint m_ClientData;

	private nint m_JoinInfo;

	private nint m_LocalUserId;

	private nint m_TargetUserId;

	private ulong m_UiEventId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out JoinGameAcceptedCallbackInfo other)
	{
		other = default(JoinGameAcceptedCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_JoinInfo, out Utf8String JoinInfoPublic);
		other.JoinInfo = JoinInfoPublic;
		Helper.Get(m_LocalUserId, out EpicAccountId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_TargetUserId, out EpicAccountId TargetUserIdPublic);
		other.TargetUserId = TargetUserIdPublic;
		other.UiEventId = m_UiEventId;
	}
}
