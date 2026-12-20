public struct NetworkEventNetworkPath(NetworkPath value) : INetworkEvent, ISerializationCallbackReceiver
{
	public NetworkPath Value = value;

	public override string ToString()
	{
		return $"{"NetworkEventNetworkPath"}, Value: {Value}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(Value);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Value = reader.ReadNetworkPath();
	}
}
