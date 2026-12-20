namespace Epic.OnlineServices.RTCAudio;

internal struct UpdateReceivingVolumeCallbackInfoInternal : ICallbackInfoInternal, IGettable<UpdateReceivingVolumeCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_RoomName;

	private float m_Volume;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out UpdateReceivingVolumeCallbackInfo other)
	{
		other = default(UpdateReceivingVolumeCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_RoomName, out Utf8String RoomNamePublic);
		other.RoomName = RoomNamePublic;
		other.Volume = m_Volume;
	}
}
