namespace Epic.OnlineServices.Mods;

internal struct EnumerateModsCallbackInfoInternal : ICallbackInfoInternal, IGettable<EnumerateModsCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_LocalUserId;

	private nint m_ClientData;

	private ModEnumerationType m_Type;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out EnumerateModsCallbackInfo other)
	{
		other = default(EnumerateModsCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_LocalUserId, out EpicAccountId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		other.Type = m_Type;
	}
}
