namespace Epic.OnlineServices.UI;

internal struct OnScreenKeyboardRequestedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnScreenKeyboardRequestedCallbackInfo>
{
	private nint m_ClientData;

	private OnScreenKeyboardType m_Type;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out OnScreenKeyboardRequestedCallbackInfo other)
	{
		other = default(OnScreenKeyboardRequestedCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		other.Type = m_Type;
	}
}
