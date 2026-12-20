using Godot;

public struct NetworkExplodePoopEvent(NetworkId netId, Vector3 pos, Vector3 velocity) : INetworkEvent, ISerializationCallbackReceiver
{
	public NetworkId NetId = netId;

	public Vector3 Pos = pos;

	public Vector3 Velocity = velocity;

	public override string ToString()
	{
		return $"NetworkExplodePoopEvent, NetId: {NetId}, Pos: {Pos}, Velocity: {Velocity}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(NetId);
		writer.Write(Pos);
		writer.Write(Velocity);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		NetId = reader.ReadNetworkId();
		Pos = reader.ReadVector3();
		Velocity = reader.ReadVector3();
	}
}
