public struct NetworkVarCacheData
{
	public NetworkId NetworkId;

	public byte Index;

	public byte[] Data;

	public ulong Time;

	public override string ToString()
	{
		return $"Id: {NetworkId}, Index: {Index}, Data Size: {Data.Length} bytes";
	}
}
