using System;

namespace Epic.OnlineServices.AntiCheatClient;

internal struct OnMessageToServerCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnMessageToServerCallbackInfo>
{
	private nint m_ClientData;

	private nint m_MessageData;

	private uint m_MessageDataSizeBytes;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out OnMessageToServerCallbackInfo other)
	{
		other = default(OnMessageToServerCallbackInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_MessageData, out ArraySegment<byte> MessageDataPublic, m_MessageDataSizeBytes);
		other.MessageData = MessageDataPublic;
	}
}
