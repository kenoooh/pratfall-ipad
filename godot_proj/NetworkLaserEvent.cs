using Godot;

public struct NetworkLaserEvent(Vector3 from, Vector3 to) : INetworkEvent, ISerializationCallbackReceiver
{
	public Vector3 From = from;

	public Vector3 To = to;

	public override string ToString()
	{
		return $"NetworkLaserEvent, From: {From}, To: {To}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(From);
		writer.Write(To);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		From = reader.ReadVector3();
		To = reader.ReadVector3();
	}
}
