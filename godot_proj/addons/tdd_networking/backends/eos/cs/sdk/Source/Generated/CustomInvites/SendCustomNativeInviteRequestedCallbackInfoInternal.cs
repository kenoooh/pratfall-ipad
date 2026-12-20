namespace Epic.OnlineServices.CustomInvites;

internal struct SendCustomNativeInviteRequestedCallbackInfoInternal : ICallbackInfoInternal, IGettable<SendCustomNativeInviteRequestedCallbackInfo>
{
	private nint m_ClientData;

	private ulong m_UiEventId;

	private nint m_LocalUserId;

	private nint m_TargetNativeAccountType;

	private nint m_TargetUserNativeAccountId;

	private nint m_InviteId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out SendCustomNativeInviteRequestedCallbackInfo other)
	{
		other = default(SendCustomNativeInviteRequestedCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		other.UiEventId = m_UiEventId;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_TargetNativeAccountType, out Utf8String TargetNativeAccountTypePublic);
		other.TargetNativeAccountType = TargetNativeAccountTypePublic;
		Helper.Get(m_TargetUserNativeAccountId, out Utf8String TargetUserNativeAccountIdPublic);
		other.TargetUserNativeAccountId = TargetUserNativeAccountIdPublic;
		Helper.Get(m_InviteId, out Utf8String InviteIdPublic);
		other.InviteId = InviteIdPublic;
	}
}
