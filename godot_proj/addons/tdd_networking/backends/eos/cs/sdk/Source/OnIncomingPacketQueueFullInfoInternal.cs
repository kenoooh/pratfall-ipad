namespace Epic.OnlineServices.P2P;

internal struct OnIncomingPacketQueueFullInfoInternal : ICallbackInfoInternal, IGettable<OnIncomingPacketQueueFullInfo>
{
	private nint m_ClientData;

	private ulong m_PacketQueueMaxSizeBytes;

	private ulong m_PacketQueueCurrentSizeBytes;

	private nint m_OverflowPacketLocalUserId;

	private byte m_OverflowPacketChannel;

	private uint m_OverflowPacketSizeBytes;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out OnIncomingPacketQueueFullInfo other)
	{
		other = default(OnIncomingPacketQueueFullInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		other.PacketQueueMaxSizeBytes = m_PacketQueueMaxSizeBytes;
		other.PacketQueueCurrentSizeBytes = m_PacketQueueCurrentSizeBytes;
		Helper.Get(m_OverflowPacketLocalUserId, out ProductUserId OverflowPacketLocalUserIdPublic);
		other.OverflowPacketLocalUserId = OverflowPacketLocalUserIdPublic;
		other.OverflowPacketChannel = m_OverflowPacketChannel;
		other.OverflowPacketSizeBytes = m_OverflowPacketSizeBytes;
	}
}
