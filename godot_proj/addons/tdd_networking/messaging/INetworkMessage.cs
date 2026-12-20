public interface INetworkMessage : ISerializationCallbackReceiver
{
	NetworkMessageId GetMessageId();

	NetworkTrafficType GetTrafficType();

	bool AllowSendToNotConnectedConnections();

	bool SendDirectlyToClient();

	string GetDebugString();
}
