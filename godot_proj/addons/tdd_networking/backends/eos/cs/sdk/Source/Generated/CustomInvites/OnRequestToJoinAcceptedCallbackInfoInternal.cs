namespace Epic.OnlineServices.CustomInvites;

internal struct OnRequestToJoinAcceptedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnRequestToJoinAcceptedCallbackInfo>
{
	private nint m_ClientData;

	private nint m_TargetUserId;

	private nint m_LocalUserId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out OnRequestToJoinAcceptedCallbackInfo other)
	{
		other = default(OnRequestToJoinAcceptedCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_TargetUserId, out ProductUserId TargetUserIdPublic);
		other.TargetUserId = TargetUserIdPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
	}
}
