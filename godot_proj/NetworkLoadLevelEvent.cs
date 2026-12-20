public struct NetworkLoadLevelEvent(string localId, byte index) : INetworkEvent, ISerializationCallbackReceiver
{
	public string LocalId = localId;

	public byte Index = index;

	public override string ToString()
	{
		return $"NetworkLoadLevelEvent, LocalId: {LocalId}, Index: {Index}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(LocalId);
		writer.Write(Index);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		LocalId = reader.ReadString();
		Index = reader.ReadByte();
	}
}
