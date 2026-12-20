using System;

namespace Epic.OnlineServices.AntiCheatCommon;

internal struct OnMessageToClientCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnMessageToClientCallbackInfo>
{
	private nint m_ClientData;

	private nint m_ClientHandle;

	private nint m_MessageData;

	private uint m_MessageDataSizeBytes;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out OnMessageToClientCallbackInfo other)
	{
		other = default(OnMessageToClientCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		other.ClientHandle = m_ClientHandle;
		Helper.Get(m_MessageData, out ArraySegment<byte> MessageDataPublic, m_MessageDataSizeBytes);
		other.MessageData = MessageDataPublic;
	}
}
