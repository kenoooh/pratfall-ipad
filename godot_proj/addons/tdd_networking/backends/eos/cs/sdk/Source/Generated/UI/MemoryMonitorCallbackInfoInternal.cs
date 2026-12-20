namespace Epic.OnlineServices.UI;

internal struct MemoryMonitorCallbackInfoInternal : ICallbackInfoInternal, IGettable<MemoryMonitorCallbackInfo>
{
	private nint m_ClientData;

	private nint m_SystemMemoryMonitorReport;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out MemoryMonitorCallbackInfo other)
	{
		other = default(MemoryMonitorCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		other.SystemMemoryMonitorReport = m_SystemMemoryMonitorReport;
	}
}
