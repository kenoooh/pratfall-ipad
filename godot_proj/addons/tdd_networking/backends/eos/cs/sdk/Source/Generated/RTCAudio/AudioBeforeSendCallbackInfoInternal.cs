namespace Epic.OnlineServices.RTCAudio;

internal struct AudioBeforeSendCallbackInfoInternal : ICallbackInfoInternal, IGettable<AudioBeforeSendCallbackInfo>
{
	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_RoomName;

	private nint m_Buffer;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out AudioBeforeSendCallbackInfo other)
	{
		other = default(AudioBeforeSendCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_RoomName, out Utf8String RoomNamePublic);
		other.RoomName = RoomNamePublic;
		Helper.Get<AudioBufferInternal, AudioBuffer>(m_Buffer, out AudioBuffer? BufferPublic);
		other.Buffer = BufferPublic;
	}
}
