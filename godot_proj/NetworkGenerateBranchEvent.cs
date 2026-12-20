using Godot;

public struct NetworkGenerateBranchEvent(Vector3 pos, Vector3 normal, byte matId) : INetworkEvent, ISerializationCallbackReceiver
{
	public Vector3 Pos = pos;

	public Vector3 Normal = normal;

	public byte MatId = matId;

	public override string ToString()
	{
		return $"NetworkGenerateBranchEvent, Pos: {Pos}, Normal: {Normal}, MatId: {MatId}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(Pos);
		writer.Write(Normal);
		writer.Write(MatId);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Pos = reader.ReadVector3();
		Normal = reader.ReadVector3();
		MatId = reader.ReadByte();
	}
}
