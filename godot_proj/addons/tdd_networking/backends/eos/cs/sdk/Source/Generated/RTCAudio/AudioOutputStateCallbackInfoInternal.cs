namespace Epic.OnlineServices.RTCAudio;

internal struct AudioOutputStateCallbackInfoInternal : ICallbackInfoInternal, IGettable<AudioOutputStateCallbackInfo>
{
	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_RoomName;

	private RTCAudioOutputStatus m_Status;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out AudioOutputStateCallbackInfo other)
	{
		other = default(AudioOutputStateCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_RoomName, out Utf8String RoomNamePublic);
		other.RoomName = RoomNamePublic;
		other.Status = m_Status;
	}
}
