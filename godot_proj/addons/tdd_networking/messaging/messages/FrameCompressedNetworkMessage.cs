using System;

public struct FrameCompressedNetworkMessage : INetworkMessage, ISerializationCallbackReceiver
{
	public NetworkMessageId MessageId;

	public uint FrameCount;

	public ushort SessionId;

	public uint OriginalDataSize;

	public ReadOnlyMemory<byte> Data;

	public NetworkMessageId GetMessageId()
	{
		return MessageId;
	}

	public NetworkTrafficType GetTrafficType()
	{
		return NetworkTrafficType.GameData;
	}

	public bool AllowSendToNotConnectedConnections()
	{
		return false;
	}

	public bool SendDirectlyToClient()
	{
		return false;
	}

	public string GetDebugString()
	{
		return $"FrameCount: {FrameCount}, Session Id: {SessionId}, Original Bytes: {OriginalDataSize}, Compressed Bytes: {Data.Length}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.WritePackedUInt32(FrameCount);
		if (Network.Config.EnableFrameSessionId)
		{
			writer.Write(SessionId);
		}
		writer.WritePackedUInt32(OriginalDataSize);
		writer.WriteBytesAndSize(Data);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		FrameCount = reader.ReadPackedUInt32();
		if (Network.Config.EnableFrameSessionId)
		{
			SessionId = reader.ReadUInt16();
		}
		OriginalDataSize = reader.ReadPackedUInt32();
		Data = reader.ReadBytesAndSize();
	}
}
