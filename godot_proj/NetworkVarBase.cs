public abstract class NetworkVarBase
{
	public NetworkComponent NetworkComponent { get; private set; }

	public NetworkId NetworkId { get; private set; }

	public NetworkMessageSendOption SendOption { get; private set; } = NetworkMessageSendOption.Reliable;

	public byte Index { get; private set; }

	public string Name { get; set; }

	public bool IsAlive { get; private set; } = true;

	public bool IsDirty { get; protected set; }

	public bool HasUnappliedValueChange { get; protected set; }

	public bool HasDefaultValue { get; protected set; } = true;

	public bool EmitNetworkComponentError { get; set; } = true;

	public abstract NetworkVarType GetVarType();

	public abstract void ApplyData();

	public abstract void Serialize(ByteBufferWriter writer);

	public abstract void Deserialize(ByteBufferReader reader);

	public void SetNetworkComponentReference(NetworkComponent networkComponent, NetworkId networkId, byte index, NetworkMessageSendOption sendOption)
	{
		NetworkComponent = networkComponent;
		NetworkId = networkId;
		Index = index;
		SendOption = sendOption;
	}

	public void ClearDirty()
	{
		IsDirty = false;
	}

	public void NetworkComponentReferenceGotDestroyed()
	{
		IsAlive = false;
	}
}
