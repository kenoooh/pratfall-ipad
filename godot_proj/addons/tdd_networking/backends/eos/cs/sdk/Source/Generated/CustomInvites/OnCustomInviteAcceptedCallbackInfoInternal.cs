namespace Epic.OnlineServices.CustomInvites;

internal struct OnCustomInviteAcceptedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnCustomInviteAcceptedCallbackInfo>
{
	private nint m_ClientData;

	private nint m_TargetUserId;

	private nint m_LocalUserId;

	private nint m_CustomInviteId;

	private nint m_Payload;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out OnCustomInviteAcceptedCallbackInfo other)
	{
		other = default(OnCustomInviteAcceptedCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_TargetUserId, out ProductUserId TargetUserIdPublic);
		other.TargetUserId = TargetUserIdPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_CustomInviteId, out Utf8String CustomInviteIdPublic);
		other.CustomInviteId = CustomInviteIdPublic;
		Helper.Get(m_Payload, out Utf8String PayloadPublic);
		other.Payload = PayloadPublic;
	}
}
