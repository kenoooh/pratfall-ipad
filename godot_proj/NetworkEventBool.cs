public struct NetworkEventBool(bool value) : INetworkEvent, ISerializationCallbackReceiver
{
	public bool Value = value;

	public override string ToString()
	{
		return $"{"NetworkEventBool"}, Value: {Value}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(Value);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Value = reader.ReadBoolean();
	}
}
