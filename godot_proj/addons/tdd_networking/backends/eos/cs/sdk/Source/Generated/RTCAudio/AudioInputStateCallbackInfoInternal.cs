namespace Epic.OnlineServices.RTCAudio;

internal struct AudioInputStateCallbackInfoInternal : ICallbackInfoInternal, IGettable<AudioInputStateCallbackInfo>
{
	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_RoomName;

	private RTCAudioInputStatus m_Status;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out AudioInputStateCallbackInfo other)
	{
		other = default(AudioInputStateCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_RoomName, out Utf8String RoomNamePublic);
		other.RoomName = RoomNamePublic;
		other.Status = m_Status;
	}
}
