public struct NetworkFrameData
{
	public NetworkMessageSendOption SendOption;

	public byte Receiver;

	public bool IsFullFrame;

	public uint FrameCount;

	public int DataSize;

	public int SpawnsCount;

	public uint SpawnsDataSize;

	public int VarsCount;

	public uint VarsDataSize;

	public int EventsCount;

	public uint EventsDataSize;

	public NetworkMessageId GetMessageId()
	{
		if (IsFullFrame)
		{
			return NetworkMessageId.FullFrame;
		}
		if (SendOption == NetworkMessageSendOption.Unreliable)
		{
			return NetworkMessageId.UnreliableFrame;
		}
		return NetworkMessageId.ReliableFrame;
	}

	public NetworkMessageId GetCompressedMessageId()
	{
		if (IsFullFrame)
		{
			return NetworkMessageId.FullFrameCompressed;
		}
		if (SendOption == NetworkMessageSendOption.Unreliable)
		{
			return NetworkMessageId.UnreliableFrameCompressed;
		}
		return NetworkMessageId.ReliableFrameCompressed;
	}

	public bool HasData()
	{
		if (!IsFullFrame && SpawnsCount <= 0 && VarsCount <= 0)
		{
			return EventsCount > 0;
		}
		return true;
	}
}
