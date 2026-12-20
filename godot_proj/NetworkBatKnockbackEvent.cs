using Godot;

public struct NetworkBatKnockbackEvent(Vector3 dir, NetworkId netId) : INetworkEvent, ISerializationCallbackReceiver
{
	public Vector3 Dir = dir;

	public NetworkId NetId = netId;

	public override string ToString()
	{
		return $"NetworkBatKnockbackEvent, Dir: {Dir},  NetId: {NetId}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(Dir);
		writer.Write(NetId);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Dir = reader.ReadVector3();
		NetId = reader.ReadNetworkId();
	}
}
