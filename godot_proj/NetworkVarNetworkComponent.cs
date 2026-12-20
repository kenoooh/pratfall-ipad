public class NetworkVarNetworkComponent : NetworkVar<NetworkComponent>
{
	public NetworkVarNetworkComponent(NetworkComponent value = null)
		: base(value)
	{
	}

	public override NetworkVarType GetVarType()
	{
		return NetworkVarType.NetworkComponent;
	}

	public override void Serialize(ByteBufferWriter writer)
	{
		writer.Write(_value.IsValid() ? _value.NetworkId : NetworkId.Invalid);
	}

	public override void Deserialize(ByteBufferReader reader)
	{
		_stagedValue = Network.ComponentManager.GetNetworkComponent(reader.ReadNetworkId());
	}
}
