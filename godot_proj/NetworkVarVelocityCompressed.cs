using Godot;

public class NetworkVarVelocityCompressed(Vector3 value = default(Vector3)) : NetworkVar<Vector3>(value)
{
	public float MaxSpeed { get; set; } = 100f;

	public override NetworkVarType GetVarType()
	{
		return NetworkVarType.VelocityCompressed;
	}

	public override void Serialize(ByteBufferWriter writer)
	{
		writer.Write(NetworkCompression.EncodeVelocity(base.Value.X, MaxSpeed));
		writer.Write(NetworkCompression.EncodeVelocity(base.Value.Y, MaxSpeed));
		writer.Write(NetworkCompression.EncodeVelocity(base.Value.Z, MaxSpeed));
	}

	public override void Deserialize(ByteBufferReader reader)
	{
		float x = NetworkCompression.DecodeVelocity(reader.ReadUInt16(), MaxSpeed);
		float y = NetworkCompression.DecodeVelocity(reader.ReadUInt16(), MaxSpeed);
		float z = NetworkCompression.DecodeVelocity(reader.ReadUInt16(), MaxSpeed);
		_stagedValue = new Vector3(x, y, z);
	}
}
