public struct NetworkInteractionEvent(NetworkPath netPath, int type, byte playerId) : INetworkEvent, ISerializationCallbackReceiver
{
	public NetworkPath NetPath = netPath;

	public int Type = type;

	public byte PlayerId = playerId;

	public override string ToString()
	{
		return $"NetworkInteractionEvent, NetPath: {NetPath}, Type: {Type}, PlayerId: {PlayerId}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(NetPath);
		writer.Write(Type);
		writer.Write(PlayerId);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		NetPath = reader.ReadNetworkPath();
		Type = reader.ReadInt32();
		PlayerId = reader.ReadByte();
	}
}
