using Godot;

public struct NetworkBranchGenerationEvent(Vector3 pos, Vector3 normal) : INetworkEvent, ISerializationCallbackReceiver
{
	public Vector3 Pos = pos;

	public Vector3 Normal = normal;

	public override string ToString()
	{
		return $"NetworkBranchGenerationEvent, Pos: {Pos}, Normal: {Normal}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(Pos);
		writer.Write(Normal);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Pos = reader.ReadVector3();
		Normal = reader.ReadVector3();
	}
}
