public struct NetworkFrameJitterBufferItem
{
	public bool IsFullFrame;

	public byte Sender;

	public uint FrameCount;

	public ushort SessionId;

	public byte[] Data;

	public int DataSize;

	public bool IsCompressed;

	public int CompressedDataSize;
}
