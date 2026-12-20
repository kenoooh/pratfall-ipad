namespace Epic.OnlineServices.CustomInvites;

internal struct RequestToJoinReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<RequestToJoinReceivedCallbackInfo>
{
	private nint m_ClientData;

	private nint m_FromUserId;

	private nint m_ToUserId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out RequestToJoinReceivedCallbackInfo other)
	{
		other = default(RequestToJoinReceivedCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_FromUserId, out ProductUserId FromUserIdPublic);
		other.FromUserId = FromUserIdPublic;
		Helper.Get(m_ToUserId, out ProductUserId ToUserIdPublic);
		other.ToUserId = ToUserIdPublic;
	}
}
