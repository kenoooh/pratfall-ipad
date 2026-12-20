using Godot;

public struct NetworkKnockbackFromPickaxeEvent(Vector3 point, Vector3 normal) : INetworkEvent, ISerializationCallbackReceiver
{
	public Vector3 Point = point;

	public Vector3 Normal = normal;

	public override string ToString()
	{
		return $"NetworkKnockbackFromPickaxeEvent, Point: {Point}, Normal: {Normal}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(Point);
		writer.Write(Normal);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Point = reader.ReadVector3();
		Normal = reader.ReadVector3();
	}
}
