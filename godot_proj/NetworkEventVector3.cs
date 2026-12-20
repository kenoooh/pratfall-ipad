using Godot;

public struct NetworkEventVector3(Vector3 value) : INetworkEvent, ISerializationCallbackReceiver
{
	public Vector3 Value = value;

	public override string ToString()
	{
		return $"{"NetworkEventVector3"}, Value: {Value}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(Value);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Value = reader.ReadVector3();
	}
}
