using Godot;

public struct NetworkHitscanImpulseEvent(NetworkId netId, Vector3 impulse) : INetworkEvent, ISerializationCallbackReceiver
{
	public NetworkId NetId = netId;

	public Vector3 Impulse = impulse;

	public override string ToString()
	{
		return $"NetworkHitscanImpulseEvent, NetId: {NetId}, Impulse: {Impulse}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(NetId);
		writer.Write(Impulse);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		NetId = reader.ReadNetworkId();
		Impulse = reader.ReadVector3();
	}
}
