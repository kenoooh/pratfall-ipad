public interface INetworkLobby
{
	string NativeLobbyId { get; set; }

	string HostId { get; set; }

	string RoomCode { get; set; }

	NetworkBackendType BackendType { get; }

	bool IsValid();

	string GetLobbyOwnerName();
}
