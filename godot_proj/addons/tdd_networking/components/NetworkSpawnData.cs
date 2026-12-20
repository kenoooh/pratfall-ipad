public struct NetworkSpawnData : ISerializationCallbackReceiver
{
	public NetworkId NetworkId;

	public byte PrefabIndex;

	public byte OwnerIndex;

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(NetworkId);
		writer.Write(PrefabIndex);
		writer.Write(OwnerIndex);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		NetworkId = reader.ReadNetworkId();
		PrefabIndex = reader.ReadByte();
		OwnerIndex = reader.ReadByte();
	}
}
