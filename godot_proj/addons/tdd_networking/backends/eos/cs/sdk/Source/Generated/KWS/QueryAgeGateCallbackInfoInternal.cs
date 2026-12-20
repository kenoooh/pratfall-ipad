namespace Epic.OnlineServices.KWS;

internal struct QueryAgeGateCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryAgeGateCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_CountryCode;

	private uint m_AgeOfConsent;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out QueryAgeGateCallbackInfo other)
	{
		other = default(QueryAgeGateCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_CountryCode, out Utf8String CountryCodePublic);
		other.CountryCode = CountryCodePublic;
		other.AgeOfConsent = m_AgeOfConsent;
	}
}
