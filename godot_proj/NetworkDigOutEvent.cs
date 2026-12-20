using Godot;

public struct NetworkDigOutEvent(ulong entityId, Vector3 position, Quaternion rotation, int prefabIndex) : INetworkEvent, ISerializationCallbackReceiver
{
	public ulong EntityId = entityId;

	public Vector3 Position = position;

	public Quaternion Rotation = rotation;

	public short PrefabIndex = (short)prefabIndex;

	public override string ToString()
	{
		return $"NetworkDigOutEvent, EntityId: {EntityId}, Position: {Position}, Rotation: {Rotation}, PrefabIndex: {PrefabIndex}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(EntityId);
		writer.Write(Position);
		writer.Write(Rotation);
		writer.Write(PrefabIndex);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		EntityId = reader.ReadUInt64();
		Position = reader.ReadVector3();
		Rotation = reader.ReadQuaternion();
		PrefabIndex = reader.ReadInt16();
	}
}
