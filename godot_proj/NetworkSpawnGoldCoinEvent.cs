using Godot;

public struct NetworkSpawnGoldCoinEvent(ulong id, Vector3 pos, Vector3 velocity, Vector3 rotation, bool is5G, bool isExplosionSpawn) : INetworkEvent, ISerializationCallbackReceiver
{
	public ulong Id = id;

	public Vector3 Pos = pos;

	public Vector3 Velocity = velocity;

	public Vector3 Rotation = rotation;

	public bool Is5G = is5G;

	public bool IsExplosionSpawn = isExplosionSpawn;

	public override string ToString()
	{
		return $"NetworkSpawnGoldCoinEvent, Id: {Id}, Pos: {Pos}, Velocity: {Velocity}, Rotation: {Rotation}, Is5G: {Is5G}, IsExplosionSpawn: {IsExplosionSpawn}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(Id);
		writer.Write(Pos);
		writer.Write(Velocity);
		writer.Write(Rotation);
		writer.Write(Is5G);
		writer.Write(IsExplosionSpawn);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Id = reader.ReadUInt64();
		Pos = reader.ReadVector3();
		Velocity = reader.ReadVector3();
		Rotation = reader.ReadVector3();
		Is5G = reader.ReadBoolean();
		IsExplosionSpawn = reader.ReadBoolean();
	}
}
