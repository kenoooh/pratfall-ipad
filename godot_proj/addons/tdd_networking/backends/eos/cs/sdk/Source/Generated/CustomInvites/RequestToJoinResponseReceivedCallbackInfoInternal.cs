namespace Epic.OnlineServices.CustomInvites;

internal struct RequestToJoinResponseReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<RequestToJoinResponseReceivedCallbackInfo>
{
	private nint m_ClientData;

	private nint m_FromUserId;

	private nint m_ToUserId;

	private RequestToJoinResponse m_Response;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out RequestToJoinResponseReceivedCallbackInfo other)
	{
		other = default(RequestToJoinResponseReceivedCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_FromUserId, out ProductUserId FromUserIdPublic);
		other.FromUserId = FromUserIdPublic;
		Helper.Get(m_ToUserId, out ProductUserId ToUserIdPublic);
		other.ToUserId = ToUserIdPublic;
		other.Response = m_Response;
	}
}
