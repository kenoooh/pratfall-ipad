using Godot;

public class NetworkVarVector2I : NetworkVar<Vector2I>
{
	public NetworkVarVector2I(Vector2I value = default(Vector2I))
		: base(value)
	{
	}

	public override NetworkVarType GetVarType()
	{
		return NetworkVarType.Vector2I;
	}

	public override void Serialize(ByteBufferWriter writer)
	{
		writer.Write(base.Value);
	}

	public override void Deserialize(ByteBufferReader reader)
	{
		_stagedValue = reader.ReadVector2I();
	}
}
