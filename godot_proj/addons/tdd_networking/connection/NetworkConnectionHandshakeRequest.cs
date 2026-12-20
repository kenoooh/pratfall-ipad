public struct NetworkConnectionHandshakeRequest
{
	public uint Id;

	public NetworkLobbyMember Receiver;

	public ulong Timestamp;

	public NetworkConnectionHandshakeHandler.HandshakeRequestCallback OnComplete;

	public bool IsValid()
	{
		if (Id != 0)
		{
			return OnComplete != null;
		}
		return false;
	}

	public void InvokeOnComplete(NetworkLobbyMember receiver, NetworkHandshakeResponseType status, HandshakeResponseNetworkMessage message)
	{
		Log.Always($"Handshake request {Id} completed with status: {status}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\connection\\NetworkConnectionHandshakeRequest.cs", 16);
		OnComplete?.Invoke(receiver, status, message);
	}

	public override string ToString()
	{
		return $"Id: {Id}";
	}
}
