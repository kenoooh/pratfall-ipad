public struct NetworkEventUlong(ulong value) : INetworkEvent, ISerializationCallbackReceiver
{
	public ulong Value = value;

	public override string ToString()
	{
		return $"{"NetworkEventUlong"}, Value: {Value}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(Value);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Value = reader.ReadUInt64();
	}
}
