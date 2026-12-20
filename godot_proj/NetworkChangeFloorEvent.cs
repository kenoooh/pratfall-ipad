using Godot;

public struct NetworkChangeFloorEvent(Vector3 pos, float radius, byte matId) : INetworkEvent, ISerializationCallbackReceiver
{
	public Vector3 Pos = pos;

	public float Radius = radius;

	public byte MatId = matId;

	public override string ToString()
	{
		return $"NetworkChangeFloorEvent, Pos: {Pos}, Radius: {Radius}, MatId: {MatId}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(Pos);
		writer.Write(Radius);
		writer.Write(MatId);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Pos = reader.ReadVector3();
		Radius = reader.ReadSingle();
		MatId = reader.ReadByte();
	}
}
