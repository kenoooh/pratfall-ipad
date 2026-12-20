using Godot;

public struct NetworkEventVector3I(Vector3I value) : INetworkEvent, ISerializationCallbackReceiver
{
	public Vector3I Value = value;

	public override string ToString()
	{
		return $"{"NetworkEventVector3I"}, Value: {Value}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(Value);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Value = reader.ReadVector3I();
	}
}
