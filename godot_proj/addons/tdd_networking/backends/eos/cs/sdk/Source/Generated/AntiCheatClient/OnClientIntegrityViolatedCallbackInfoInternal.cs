namespace Epic.OnlineServices.AntiCheatClient;

internal struct OnClientIntegrityViolatedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnClientIntegrityViolatedCallbackInfo>
{
	private nint m_ClientData;

	private AntiCheatClientViolationType m_ViolationType;

	private nint m_ViolationMessage;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out OnClientIntegrityViolatedCallbackInfo other)
	{
		other = default(OnClientIntegrityViolatedCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		other.ViolationType = m_ViolationType;
		Helper.Get(m_ViolationMessage, out Utf8String ViolationMessagePublic);
		other.ViolationMessage = ViolationMessagePublic;
	}
}
