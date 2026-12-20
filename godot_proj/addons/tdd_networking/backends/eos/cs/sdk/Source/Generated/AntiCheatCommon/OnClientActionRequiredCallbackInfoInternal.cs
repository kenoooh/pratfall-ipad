namespace Epic.OnlineServices.AntiCheatCommon;

internal struct OnClientActionRequiredCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnClientActionRequiredCallbackInfo>
{
	private nint m_ClientData;

	private nint m_ClientHandle;

	private AntiCheatCommonClientAction m_ClientAction;

	private AntiCheatCommonClientActionReason m_ActionReasonCode;

	private nint m_ActionReasonDetailsString;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out OnClientActionRequiredCallbackInfo other)
	{
		other = default(OnClientActionRequiredCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		other.ClientHandle = m_ClientHandle;
		other.ClientAction = m_ClientAction;
		other.ActionReasonCode = m_ActionReasonCode;
		Helper.Get(m_ActionReasonDetailsString, out Utf8String ActionReasonDetailsStringPublic);
		other.ActionReasonDetailsString = ActionReasonDetailsStringPublic;
	}
}
