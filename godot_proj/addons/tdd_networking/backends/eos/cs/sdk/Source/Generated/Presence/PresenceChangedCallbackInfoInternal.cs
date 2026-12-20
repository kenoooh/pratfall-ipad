namespace Epic.OnlineServices.Presence;

internal struct PresenceChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<PresenceChangedCallbackInfo>
{
	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_PresenceUserId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out PresenceChangedCallbackInfo other)
	{
		other = default(PresenceChangedCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out EpicAccountId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_PresenceUserId, out EpicAccountId PresenceUserIdPublic);
		other.PresenceUserId = PresenceUserIdPublic;
	}
}
