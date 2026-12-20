public struct NetworkComponentDestroyEvent(uint value) : INetworkEvent, ISerializationCallbackReceiver
{
	public uint Value = value;

	public override string ToString()
	{
		return $"{"NetworkComponentDestroyEvent"}, Value: {Value}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(Value);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Value = reader.ReadUInt32();
	}
}
