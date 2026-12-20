public class EosNetworkLobby : INetworkLobby
{
	public string NativeLobbyId { get; set; }

	public string HostId { get; set; }

	public string RoomCode { get; set; }

	public string LobbyId { get; set; }

	public NetworkBackendType BackendType { get; } = NetworkBackendType.Eos;

	public bool IsValid()
	{
		if (!string.IsNullOrEmpty(HostId) && !string.IsNullOrEmpty(RoomCode))
		{
			return !string.IsNullOrEmpty(LobbyId);
		}
		return false;
	}

	public string GetLobbyOwnerName()
	{
		return string.Empty;
	}

	public override string ToString()
	{
		return "EosNetworkLobby: " + LobbyId + " - Room Code: " + RoomCode;
	}
}
