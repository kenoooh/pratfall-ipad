using Godot;

public class NetworkVarQuaternion : NetworkVar<Quaternion>
{
	public NetworkVarQuaternion(Quaternion value = default(Quaternion))
		: base(value)
	{
	}

	public override NetworkVarType GetVarType()
	{
		return NetworkVarType.Quaternion;
	}

	public override void Serialize(ByteBufferWriter writer)
	{
		writer.Write(base.Value);
	}

	public override void Deserialize(ByteBufferReader reader)
	{
		_stagedValue = reader.ReadQuaternion();
	}
}
