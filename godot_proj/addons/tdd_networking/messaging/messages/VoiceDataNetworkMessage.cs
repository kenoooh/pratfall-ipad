using System;

public struct VoiceDataNetworkMessage : INetworkMessage, ISerializationCallbackReceiver
{
	public byte SpeakerIndex;

	public ReadOnlyMemory<byte> Data;

	public NetworkMessageId GetMessageId()
	{
		return NetworkMessageId.VoiceData;
	}

	public NetworkTrafficType GetTrafficType()
	{
		return NetworkTrafficType.VoiceData;
	}

	public bool AllowSendToNotConnectedConnections()
	{
		return Network.Config.EnableDirectVoiceConnection;
	}

	public bool SendDirectlyToClient()
	{
		return Network.Config.EnableDirectVoiceConnection;
	}

	public string GetDebugString()
	{
		return $"SpeakerIndex: {SpeakerIndex}, Data: {Data.Length}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write(SpeakerIndex);
		writer.WriteBytesAndSize(Data);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		SpeakerIndex = reader.ReadByte();
		Data = reader.ReadBytesAndSize();
	}
}
