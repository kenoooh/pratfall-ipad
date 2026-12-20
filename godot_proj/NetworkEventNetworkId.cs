public struct NetworkEventNetworkId(NetworkId value) : INetworkEvent, ISerializationCallbackReceiver
{
	public NetworkId Value = value;

	public override string ToString()
	{
		return $"{"NetworkEventNetworkId"}, Value: {Value}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(Value);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Value = reader.ReadNetworkId();
	}
}
