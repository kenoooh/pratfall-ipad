namespace Epic.OnlineServices.Presence;

internal struct SetPresenceCallbackInfoInternal : ICallbackInfoInternal, IGettable<SetPresenceCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_LocalUserId;

	private Result m_RichPresenceResultCode;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out SetPresenceCallbackInfo other)
	{
		other = default(SetPresenceCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out EpicAccountId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		other.RichPresenceResultCode = m_RichPresenceResultCode;
	}
}
