namespace Epic.OnlineServices.Sessions;

internal struct SendSessionNativeInviteRequestedCallbackInfoInternal : ICallbackInfoInternal, IGettable<SendSessionNativeInviteRequestedCallbackInfo>
{
	private nint m_ClientData;

	private ulong m_UiEventId;

	private nint m_LocalUserId;

	private nint m_TargetNativeAccountType;

	private nint m_TargetUserNativeAccountId;

	private nint m_SessionId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out SendSessionNativeInviteRequestedCallbackInfo other)
	{
		other = default(SendSessionNativeInviteRequestedCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		other.UiEventId = m_UiEventId;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_TargetNativeAccountType, out Utf8String TargetNativeAccountTypePublic);
		other.TargetNativeAccountType = TargetNativeAccountTypePublic;
		Helper.Get(m_TargetUserNativeAccountId, out Utf8String TargetUserNativeAccountIdPublic);
		other.TargetUserNativeAccountId = TargetUserNativeAccountIdPublic;
		Helper.Get(m_SessionId, out Utf8String SessionIdPublic);
		other.SessionId = SessionIdPublic;
	}
}
