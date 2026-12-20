public struct NetworkLobbyCreateParams
{
	public string EosLobbyId;

	public string RoomCode;

	public NetworkLobbyVisibility Visibility;

	public NetworkCrossplayPlatform CrossplayPlatform;

	public override string ToString()
	{
		return $"EosLobbyId: {EosLobbyId}, RoomCode: {RoomCode}, Visibility: {Visibility}, CrossplayPlatform: {CrossplayPlatform}";
	}
}
