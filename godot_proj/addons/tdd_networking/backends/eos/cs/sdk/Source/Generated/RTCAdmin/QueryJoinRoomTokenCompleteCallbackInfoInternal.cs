namespace Epic.OnlineServices.RTCAdmin;

internal struct QueryJoinRoomTokenCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryJoinRoomTokenCompleteCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_RoomName;

	private nint m_ClientBaseUrl;

	private uint m_QueryId;

	private uint m_TokenCount;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out QueryJoinRoomTokenCompleteCallbackInfo other)
	{
		other = default(QueryJoinRoomTokenCompleteCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_RoomName, out Utf8String RoomNamePublic);
		other.RoomName = RoomNamePublic;
		Helper.Get(m_ClientBaseUrl, out Utf8String ClientBaseUrlPublic);
		other.ClientBaseUrl = ClientBaseUrlPublic;
		other.QueryId = m_QueryId;
		other.TokenCount = m_TokenCount;
	}
}
