public struct NetworkDamageEvent(ushort damage, NetworkId netId) : INetworkEvent, ISerializationCallbackReceiver
{
	public ushort Damage = damage;

	public NetworkId NetId = netId;

	public override string ToString()
	{
		return $"NetworkDamageEvent, Damage: {Damage}, NetId: {NetId}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(Damage);
		writer.Write(NetId);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Damage = reader.ReadUInt16();
		NetId = reader.ReadNetworkId();
	}
}
