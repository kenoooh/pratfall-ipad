namespace Epic.OnlineServices.RTC;

internal struct RoomStatisticsUpdatedInfoInternal : ICallbackInfoInternal, IGettable<RoomStatisticsUpdatedInfo>
{
	private nint m_ClientData;

	private nint m_LocalUserId;

	private nint m_RoomName;

	private nint m_Statistic;

	public nint ClientDataPointer => m_ClientData;

	public void Get(out RoomStatisticsUpdatedInfo other)
	{
		other = default(RoomStatisticsUpdatedInfo);
		Helper.Get(m_ClientData, out object ClientDataPublic);
		other.ClientData = ClientDataPublic;
		Helper.Get(m_LocalUserId, out ProductUserId LocalUserIdPublic);
		other.LocalUserId = LocalUserIdPublic;
		Helper.Get(m_RoomName, out Utf8String RoomNamePublic);
		other.RoomName = RoomNamePublic;
		Helper.Get(m_Statistic, out Utf8String StatisticPublic);
		other.Statistic = StatisticPublic;
	}
}
