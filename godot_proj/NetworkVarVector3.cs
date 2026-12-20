using Godot;

public class NetworkVarVector3 : NetworkVar<Vector3>
{
	public NetworkVarVector3(Vector3 value = default(Vector3))
		: base(value)
	{
	}

	public override NetworkVarType GetVarType()
	{
		return NetworkVarType.Vector3;
	}

	public override void Serialize(ByteBufferWriter writer)
	{
		writer.Write(base.Value);
	}

	public override void Deserialize(ByteBufferReader reader)
	{
		_stagedValue = reader.ReadVector3();
	}
}
