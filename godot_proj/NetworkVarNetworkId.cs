public class NetworkVarNetworkId : NetworkVar<NetworkId>
{
	public NetworkVarNetworkId(NetworkId value = default(NetworkId))
		: base(value)
	{
	}

	public override NetworkVarType GetVarType()
	{
		return NetworkVarType.NetworkId;
	}

	public override void Serialize(ByteBufferWriter writer)
	{
		writer.Write(base.Value);
	}

	public override void Deserialize(ByteBufferReader reader)
	{
		_stagedValue = reader.ReadNetworkId();
	}
}
