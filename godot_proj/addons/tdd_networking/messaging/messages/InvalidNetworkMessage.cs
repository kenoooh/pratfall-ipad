using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct InvalidNetworkMessage : INetworkMessage, ISerializationCallbackReceiver
{
	public NetworkMessageId GetMessageId()
	{
		return NetworkMessageId.Invalid;
	}

	public NetworkTrafficType GetTrafficType()
	{
		return NetworkTrafficType.GameData;
	}

	public bool AllowSendToNotConnectedConnections()
	{
		return false;
	}

	public bool SendDirectlyToClient()
	{
		return false;
	}

	public string GetDebugString()
	{
		return "Invalid message";
	}

	public void Serialize(ByteBufferWriter writer)
	{
	}

	public void Deserialize(ByteBufferReader reader)
	{
	}
}
