using Godot;

public struct NetworkDiggingMineExplodeEvent(Vector3 pos, Vector3 normal, int index) : INetworkEvent, ISerializationCallbackReceiver
{
	public Vector3 Pos = pos;

	public Vector3 Normal = normal;

	public int Index = index;

	public override string ToString()
	{
		return $"NetworkDiggingMineExplodeEvent, Pos: {Pos}, Normal: {Normal}, Index: {Index}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(Pos);
		writer.Write(Normal);
		writer.Write(Index);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Pos = reader.ReadVector3();
		Normal = reader.ReadVector3();
		Index = reader.ReadInt32();
	}
}
