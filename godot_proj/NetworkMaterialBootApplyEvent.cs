using Godot;

public struct NetworkMaterialBootApplyEvent(byte id, Vector3 pos) : INetworkEvent, ISerializationCallbackReceiver
{
	public byte Id = id;

	public Vector3 Pos = pos;

	public override string ToString()
	{
		return $"NetworkMaterialBootApplyEvent, Id: {Id}, Pos: {Pos}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(Id);
		writer.Write(Pos);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Id = reader.ReadByte();
		Pos = reader.ReadVector3();
	}
}
