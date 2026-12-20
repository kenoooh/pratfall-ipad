public struct NetworkEventInt(int value) : INetworkEvent, ISerializationCallbackReceiver
{
	public int Value = value;

	public override string ToString()
	{
		return $"{"NetworkEventInt"}, Value: {Value}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(Value);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Value = reader.ReadInt32();
	}
}
