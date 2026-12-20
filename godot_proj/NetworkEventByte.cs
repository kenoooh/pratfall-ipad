public struct NetworkEventByte(byte value) : INetworkEvent, ISerializationCallbackReceiver
{
	public byte Value = value;

	public override string ToString()
	{
		return $"{"NetworkEventByte"}, Value: {Value}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(Value);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Value = reader.ReadByte();
	}
}
