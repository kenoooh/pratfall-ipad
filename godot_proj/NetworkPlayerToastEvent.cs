public struct NetworkPlayerToastEvent(string message, int playerId) : INetworkEvent, ISerializationCallbackReceiver
{
	public string Message = message;

	public int PlayerId = playerId;

	public override string ToString()
	{
		return $"NetworkPlayerToastEvent, Message: {Message}, PlayerId: {PlayerId}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(Message);
		writer.Write(PlayerId);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Message = reader.ReadString();
		PlayerId = reader.ReadInt32();
	}
}
