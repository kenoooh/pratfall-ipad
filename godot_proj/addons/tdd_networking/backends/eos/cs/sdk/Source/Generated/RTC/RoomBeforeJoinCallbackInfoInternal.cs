namespace Epic.OnlineServices.RTC;

internal struct RoomBeforeJoinCallbackInfoInternal : ICallbackInfoInternal, IGettable<RoomBeforeJoinCallbackInfo>
{
	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_RoomName;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out RoomBeforeJoinCallbackInfo other)
	{
		other = default(RoomBeforeJoinCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_RoomName, out Utf8String RoomNamePublic);
		other.RoomName = RoomNamePublic;
	}
}
