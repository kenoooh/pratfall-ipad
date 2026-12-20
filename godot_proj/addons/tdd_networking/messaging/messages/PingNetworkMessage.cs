public struct PingNetworkMessage : INetworkMessage, ISerializationCallbackReceiver
{
	public byte SenderIndex;

	public byte TargetIndex;

	public double Time;

	public NetworkMessageId GetMessageId()
	{
		return NetworkMessageId.Ping;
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
		return $"SenderIndex: {SenderIndex}, TargetIndex: {TargetIndex}, Time: {Time}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(SenderIndex);
		writer.Write(TargetIndex);
		writer.Write(Time);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		SenderIndex = reader.ReadByte();
		TargetIndex = reader.ReadByte();
		Time = reader.ReadDouble();
	}
}
