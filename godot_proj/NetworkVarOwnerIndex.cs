public class NetworkVarOwnerIndex : NetworkVar<byte>
{
	public NetworkVarOwnerIndex(byte value = 0)
		: base(value)
	{
	}

	public override NetworkVarType GetVarType()
	{
		return NetworkVarType.OwnerIndex;
	}

	public override void Serialize(ByteBufferWriter writer)
	{
		writer.Write(base.Value);
	}

	public override void Deserialize(ByteBufferReader reader)
	{
		_stagedValue = reader.ReadByte();
	}
}
