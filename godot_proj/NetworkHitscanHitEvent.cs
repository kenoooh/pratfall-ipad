using Godot;

public struct NetworkHitscanHitEvent(bool hit, Vector3 pos, Vector3 normal) : INetworkEvent, ISerializationCallbackReceiver
{
	public bool Hit = hit;

	public Vector3 Pos = pos;

	public Vector3 Normal = normal;

	public override string ToString()
	{
		return $"NetworkHitscanHitEvent, Hit {Hit}, Pos: {Pos}, Normal: {Normal}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(Hit);
		writer.Write(Pos);
		writer.Write(Normal);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Hit = reader.ReadBoolean();
		Pos = reader.ReadVector3();
		Normal = reader.ReadVector3();
	}
}
