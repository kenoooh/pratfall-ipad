namespace Epic.OnlineServices.ProgressionSnapshot;

internal struct DeleteSnapshotCallbackInfoInternal : ICallbackInfoInternal, IGettable<DeleteSnapshotCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_LocalUserId;

	private nint m_ClientData;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out DeleteSnapshotCallbackInfo other)
	{
		other = default(DeleteSnapshotCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
	}
}
