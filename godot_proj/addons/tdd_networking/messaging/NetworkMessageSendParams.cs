using System;

public struct NetworkMessageSendParams
{
	public ReadOnlyMemory<byte> Data = default(ReadOnlyMemory<byte>);

	public NetworkMessageSendOption SendOption = NetworkMessageSendOption.Reliable;

	public NetworkLobbyMember Receiver = null;

	public bool AllowSendToNotConnectedConnections = false;

	public NetworkMessageSendParams()
	{
	}

	public override string ToString()
	{
		return $"Bytes: {Data.Length}, SendOption: {SendOption}, Receiver: {Receiver}, AllowSendToNotConnectedConnections: {AllowSendToNotConnectedConnections}";
	}
}
