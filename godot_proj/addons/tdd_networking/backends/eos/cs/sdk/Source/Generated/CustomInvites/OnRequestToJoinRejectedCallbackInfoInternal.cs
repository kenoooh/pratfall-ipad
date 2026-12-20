namespace Epic.OnlineServices.CustomInvites;

internal struct OnRequestToJoinRejectedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnRequestToJoinRejectedCallbackInfo>
{
	private nint m_ClientData;

	private nint m_TargetUserId;

	private nint m_LocalUserId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out OnRequestToJoinRejectedCallbackInfo other)
	{
		other = default(OnRequestToJoinRejectedCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_TargetUserId, out ProductUserId TargetUserIdPublic);
		other.TargetUserId = TargetUserIdPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
	}
}
