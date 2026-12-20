using Godot;

public struct NetworkShovelPositionEvent(Vector3 pos, Vector3 normal, float radius, byte matId) : INetworkEvent, ISerializationCallbackReceiver
{
	public Vector3 Pos = pos;

	public Vector3 Normal = normal;

	public float Radius = radius;

	public byte MatId = matId;

	public override string ToString()
	{
		return $"NetworkShovelPositionEvent, Pos: {Pos}, Normal: {Normal}, Radius: {Radius}, MatId: {MatId}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(Pos);
		writer.Write(Normal);
		writer.Write(Radius);
		writer.Write(MatId);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Pos = reader.ReadVector3();
		Normal = reader.ReadVector3();
		Radius = reader.ReadSingle();
		MatId = reader.ReadByte();
	}
}
