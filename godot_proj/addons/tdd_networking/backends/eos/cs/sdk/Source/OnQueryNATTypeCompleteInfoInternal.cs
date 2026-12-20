namespace Epic.OnlineServices.P2P;

internal struct OnQueryNATTypeCompleteInfoInternal : ICallbackInfoInternal, IGettable<OnQueryNATTypeCompleteInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private NATType m_NATType;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out OnQueryNATTypeCompleteInfo other)
	{
		other = default(OnQueryNATTypeCompleteInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		other.NATType = m_NATType;
	}
}
