public struct NetworkEventFloat(float value) : INetworkEvent, ISerializationCallbackReceiver
{
	public float Value = value;

	public override string ToString()
	{
		return $"{"NetworkEventFloat"}, Value: {Value}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(Value);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Value = reader.ReadSingle();
	}
}
