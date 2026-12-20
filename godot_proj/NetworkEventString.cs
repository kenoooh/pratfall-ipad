public struct NetworkEventString(string value) : INetworkEvent, ISerializationCallbackReceiver
{
	public string Value = value;

	public override string ToString()
	{
		return "NetworkEventString, Value: " + Value;
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(Value);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Value = reader.ReadString();
	}
}
