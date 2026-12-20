namespace Epic.OnlineServices.Sanctions;

internal struct CreatePlayerSanctionAppealCallbackInfoInternal : ICallbackInfoInternal, IGettable<CreatePlayerSanctionAppealCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_ReferenceId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out CreatePlayerSanctionAppealCallbackInfo other)
	{
		other = default(CreatePlayerSanctionAppealCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_ReferenceId, out Utf8String ReferenceIdPublic);
		other.ReferenceId = ReferenceIdPublic;
	}
}
