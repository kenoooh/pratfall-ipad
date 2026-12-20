using System.Collections.Generic;

public struct HandshakeResponseNetworkMessage : INetworkMessage, ISerializationCallbackReceiver
{
	private static readonly List<NetworkLobbyMemberData> _members = new List<NetworkLobbyMemberData>(8);

	public uint RequestId;

	public NetworkHandshakeResponseType ResponseType;

	public byte SenderIndex;

	public byte AssignedIndex;

	public double NetworkTime;

	public List<NetworkLobbyMemberData> Members => _members;

	public NetworkMessageId GetMessageId()
	{
		return NetworkMessageId.HandshakeResponse;
	}

	public NetworkTrafficType GetTrafficType()
	{
		return NetworkTrafficType.GameData;
	}

	public bool AllowSendToNotConnectedConnections()
	{
		return true;
	}

	public bool SendDirectlyToClient()
	{
		return false;
	}

	public string GetDebugString()
	{
		return $"RequestId: {RequestId}, ResponseType: {ResponseType}, SenderIndex: {SenderIndex}, AssignedIndex: {AssignedIndex}, NetworkTime: {NetworkTime}, Members: {Members.Count}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.WritePackedUInt32(RequestId);
		writer.Write((byte)ResponseType);
		writer.Write(SenderIndex);
		writer.Write(AssignedIndex);
		writer.Write(NetworkTime);
		writer.WritePackedUInt32((uint)Members.Count);
		foreach (NetworkLobbyMemberData member2 in Members)
		{
			member2.Serialize(writer);
		}
	}

	public void Deserialize(ByteBufferReader reader)
	{
		RequestId = reader.ReadPackedUInt32();
		ResponseType = (NetworkHandshakeResponseType)reader.ReadByte();
		SenderIndex = reader.ReadByte();
		AssignedIndex = reader.ReadByte();
		NetworkTime = reader.ReadDouble();
		Log.Always($"Received handshake response with type: {ResponseType}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\messaging\\messages\\HandshakeResponseNetworkMessage.cs", 59);
		Members.Clear();
		uint memberCount = reader.ReadPackedUInt32();
		for (int i = 0; i < memberCount; i++)
		{
			NetworkLobbyMemberData member = default(NetworkLobbyMemberData);
			member.Deserialize(reader);
			Members.Add(member);
		}
	}
}
