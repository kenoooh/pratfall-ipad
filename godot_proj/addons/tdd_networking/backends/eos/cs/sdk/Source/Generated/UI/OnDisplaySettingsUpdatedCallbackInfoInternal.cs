namespace Epic.OnlineServices.UI;

internal struct OnDisplaySettingsUpdatedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnDisplaySettingsUpdatedCallbackInfo>
{
	private nint m_ClientData;

	private int m_IsVisible;

	private int m_IsExclusiveInput;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out OnDisplaySettingsUpdatedCallbackInfo other)
	{
		other = default(OnDisplaySettingsUpdatedCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_IsVisible, out bool IsVisiblePublic);
		other.IsVisible = IsVisiblePublic;
		Helper.Get(m_IsExclusiveInput, out bool IsExclusiveInputPublic);
		other.IsExclusiveInput = IsExclusiveInputPublic;
	}
}
