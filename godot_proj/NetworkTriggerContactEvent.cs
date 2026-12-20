using Godot;

public struct NetworkTriggerContactEvent(Vector3 pos, Vector3 normal, Vector3 velocity) : INetworkEvent, ISerializationCallbackReceiver
{
	public Vector3 Pos = pos;

	public Vector3 Normal = normal;

	public Vector3 Velocity = velocity;

	public override string ToString()
	{
		return $"NetworkTriggerContactEvent, Pos: {Pos}, Normal: {Normal}, Velocity: {Velocity}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(Pos);
		writer.Write(Normal);
		writer.Write(Velocity);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Pos = reader.ReadVector3();
		Normal = reader.ReadVector3();
		Velocity = reader.ReadVector3();
	}
}
