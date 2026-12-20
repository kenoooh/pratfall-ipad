public class OfflineNetworkLobby : INetworkLobby
{
	public string NativeLobbyId { get; set; }

	public string HostId { get; set; }

	public NetworkBackendType BackendType { get; set; }

	public string RoomCode { get; set; } = string.Empty;

	public bool IsValid()
	{
		return true;
	}

	public string GetLobbyOwnerName()
	{
		return string.Empty;
	}
}
