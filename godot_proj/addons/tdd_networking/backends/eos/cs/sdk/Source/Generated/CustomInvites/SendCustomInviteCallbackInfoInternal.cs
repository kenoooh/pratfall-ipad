namespace Epic.OnlineServices.CustomInvites;

internal struct SendCustomInviteCallbackInfoInternal : ICallbackInfoInternal, IGettable<SendCustomInviteCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_TargetUserIds;

	private uint m_TargetUserIdsCount;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out SendCustomInviteCallbackInfo other)
	{
		other = default(SendCustomInviteCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_TargetUserIds, out ProductUserId[] TargetUserIdsPublic, m_TargetUserIdsCount);
		other.TargetUserIds = TargetUserIdsPublic;
	}
}
