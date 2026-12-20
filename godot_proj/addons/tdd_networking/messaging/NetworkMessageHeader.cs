public struct NetworkMessageHeader : ISerializationCallbackReceiver
{
	public NetworkMessageId MessageId { get; set; }

	public byte SenderIndex { get; set; }

	public byte ReceiverIndex { get; set; }

	public NetworkMessageSendOption SendOption { get; set; }

	public override string ToString()
	{
		return $"Message Id: {MessageId}, Sender: {SenderIndex}, Receiver: {ReceiverIndex}, Send Option: {SendOption}";
	}

	public void Serialize(ByteBufferWriter writer)
	{
		writer.Write((byte)MessageId);
		writer.Write(SenderIndex);
		writer.Write(ReceiverIndex);
		writer.Write((byte)SendOption);
	}

	public void Deserialize(ByteBufferReader reader)
	{
		MessageId = (NetworkMessageId)reader.ReadByte();
		SenderIndex = reader.ReadByte();
		ReceiverIndex = reader.ReadByte();
		SendOption = (NetworkMessageSendOption)reader.ReadByte();
	}
}
