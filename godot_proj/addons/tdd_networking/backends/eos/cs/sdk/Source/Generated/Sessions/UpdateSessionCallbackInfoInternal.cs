namespace Epic.OnlineServices.Sessions;

internal struct UpdateSessionCallbackInfoInternal : ICallbackInfoInternal, IGettable<UpdateSessionCallbackInfo>
{
	private Result m_ResultCode;

	private nint m_ClientData;

	private nint m_SessionName;

	private nint m_SessionId;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out UpdateSessionCallbackInfo other)
	{
		other = default(UpdateSessionCallbackInfo);
		other.ResultCode = m_ResultCode;
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_SessionName, out Utf8String SessionNamePublic);
		other.SessionName = SessionNamePublic;
		Helper.Get(m_SessionId, out Utf8String SessionIdPublic);
		other.SessionId = SessionIdPublic;
	}
}
