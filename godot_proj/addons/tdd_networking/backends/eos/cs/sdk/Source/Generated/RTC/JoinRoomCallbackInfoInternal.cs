namespace Epic.OnlineServices.RTC;

internal struct JoinRoomCallbackInfoInternal : ICallbackInfoInternal, IGettable<JoinRoomCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_RoomName;

	private uint m_RoomOptionsCount;

	private nint m_RoomOptions;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out JoinRoomCallbackInfo other)
	{
		other = default(JoinRoomCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_RoomName, out Utf8String RoomNamePublic);
		other.RoomName = RoomNamePublic;
		Helper.Get<OptionInternal, Option>(m_RoomOptions, out var RoomOptionsPublic, m_RoomOptionsCount, isArrayItemAllocated: false);
		other.RoomOptions = RoomOptionsPublic;
	}
}
