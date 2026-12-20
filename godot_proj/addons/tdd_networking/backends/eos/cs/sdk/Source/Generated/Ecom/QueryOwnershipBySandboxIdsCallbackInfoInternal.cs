namespace Epic.OnlineServices.Ecom;

internal struct QueryOwnershipBySandboxIdsCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryOwnershipBySandboxIdsCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_SandboxIdItemOwnerships;

	private uint m_SandboxIdItemOwnershipsCount;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out QueryOwnershipBySandboxIdsCallbackInfo other)
	{
		other = default(QueryOwnershipBySandboxIdsCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out EpicAccountId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get<SandboxIdItemOwnershipInternal, SandboxIdItemOwnership>(m_SandboxIdItemOwnerships, out var SandboxIdItemOwnershipsPublic, m_SandboxIdItemOwnershipsCount, isArrayItemAllocated: false);
		other.SandboxIdItemOwnerships = SandboxIdItemOwnershipsPublic;
	}
}
