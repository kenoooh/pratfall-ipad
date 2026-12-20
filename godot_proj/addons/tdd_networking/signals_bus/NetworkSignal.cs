public readonly struct NetworkSignal(NetworkSignalType type, object payload = null)
{
	public readonly NetworkSignalType Type = type;

	public readonly object Payload = payload;

	public static NetworkSignal Create(NetworkSignalType type)
	{
		return new NetworkSignal(type);
	}

	public static NetworkSignal Create(NetworkSignalType type, object payload)
	{
		return new NetworkSignal(type, payload);
	}

	public override string ToString()
	{
		return $"NetworkSignal, Type: {Type}, Payload: {Payload}";
	}
}
