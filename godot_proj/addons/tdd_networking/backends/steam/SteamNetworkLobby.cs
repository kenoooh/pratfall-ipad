#if !IOS && !DISABLE_STEAMWORKS
using Steamworks.Data;

public class SteamNetworkLobby : INetworkLobby
{
	public string NativeLobbyId { get; set; }

	public string HostId { get; set; }

	public string RoomCode { get; set; }

	public string EosLobbyId { get; set; }

	public Lobby Lobby { get; init; }

	public NetworkBackendType BackendType { get; }

	public bool IsValid()
	{
		if (!string.IsNullOrEmpty(HostId))
		{
			return !string.IsNullOrEmpty(RoomCode);
		}
		return false;
	}

	public string GetLobbyOwnerName()
	{
		return Lobby.Owner.Name;
	}

	public override string ToString()
	{
		return $"SteamNetworkLobby: {Lobby.Id} Code: {RoomCode} Host: {HostId}";
	}
}

#endif
