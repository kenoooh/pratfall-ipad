using Godot;

public class NetworkVarAngularVelocityCompressed(Vector3 value = default(Vector3)) : NetworkVar<Vector3>(value)
{
	public float MaxAngularSpeed { get; set; } = 10f;

	public override NetworkVarType GetVarType()
	{
		return NetworkVarType.AngularVelocityCompressed;
	}

	public override void Serialize(ByteBufferWriter writer)
	{
		uint compressed = NetworkCompression.CompressAngularVelocity(base.Value, MaxAngularSpeed);
		writer.Write(compressed);
	}

	public override void Deserialize(ByteBufferReader reader)
	{
		uint compressed = reader.ReadUInt32();
		_stagedValue = NetworkCompression.DecompressAngularVelocity(compressed, MaxAngularSpeed);
	}
}
