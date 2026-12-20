namespace Epic.OnlineServices.RTCAudio;

internal struct UpdateSendingCallbackInfoInternal : ICallbackInfoInternal, IGettable<UpdateSendingCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_RoomName;

	private RTCAudioStatus m_AudioStatus;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out UpdateSendingCallbackInfo other)
	{
		other = default(UpdateSendingCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_RoomName, out Utf8String RoomNamePublic);
		other.RoomName = RoomNamePublic;
		other.AudioStatus = m_AudioStatus;
	}
}
