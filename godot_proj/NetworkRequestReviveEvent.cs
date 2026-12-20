using Godot;

public struct NetworkRequestReviveEvent(Vector3 pos, int health, bool freeze, bool directRevive, bool playEffects, bool byStatue) : INetworkEvent, ISerializationCallbackReceiver
{
	public Vector3 Pos = pos;

	public int Health = health;

	public bool Freeze = freeze;

	public bool DirectRevive = directRevive;

	public bool PlayEffects = playEffects;

	public bool ByStatue = byStatue;

	public override string ToString()
	{
		return $"NetworkRequestReviveEvent, Pos: {Pos},  Health: {Health}, Freeze: {Freeze},  DirectRevive: {DirectRevive}, PlayEffects: {PlayEffects}, ByStatue: {ByStatue}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(Pos);
		writer.Write(Health);
		writer.Write(Freeze);
		writer.Write(DirectRevive);
		writer.Write(PlayEffects);
		writer.Write(ByStatue);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		Pos = reader.ReadVector3();
		Health = reader.ReadInt32();
		Freeze = reader.ReadBoolean();
		DirectRevive = reader.ReadBoolean();
		PlayEffects = reader.ReadBoolean();
		ByStatue = reader.ReadBoolean();
	}
}
