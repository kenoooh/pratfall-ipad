public struct RequestFullFrameNetworkMessage : INetworkMessage, ISerializationCallbackReceiver
{
	public byte SenderIndex;

	public NetworkMessageId GetMessageId()
	{
		return NetworkMessageId.RequestFullFrame;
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
		return $"SenderIndex: {SenderIndex}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(SenderIndex);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		SenderIndex = reader.ReadByte();
	}
}
