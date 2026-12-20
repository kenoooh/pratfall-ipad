namespace Epic.OnlineServices.Mods;

internal struct UninstallModCallbackInfoInternal : ICallbackInfoInternal, IGettable<UninstallModCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_LocalUserId;

	private nint m_ClientData;

	private nint m_Mod;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out UninstallModCallbackInfo other)
	{
		other = default(UninstallModCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_LocalUserId, out EpicAccountId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get<ModIdentifierInternal, ModIdentifier>(m_Mod, out ModIdentifier? ModPublic);
		other.Mod = ModPublic;
	}
}
