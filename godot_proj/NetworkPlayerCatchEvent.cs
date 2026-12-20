public struct NetworkPlayerCatchEvent(NetworkId catchingPlayerId, int targetPlayerId) : INetworkEvent, ISerializationCallbackReceiver
{
	public NetworkId CatchingPlayerId = catchingPlayerId;

	public int TargetPlayerId = targetPlayerId;

	public override string ToString()
	{
		return $"NetworkPlayerCatchEvent, CatchingPlayerId: {CatchingPlayerId}, TargetPlayerId: {TargetPlayerId}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(CatchingPlayerId);
		writer.Write(TargetPlayerId);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		CatchingPlayerId = reader.ReadNetworkId();
		TargetPlayerId = reader.ReadInt32();
	}
}
