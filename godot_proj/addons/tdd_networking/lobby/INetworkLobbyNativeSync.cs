using System;

public interface INetworkLobbyNativeSync
{
	void CreateLobby(NetworkLobbyCreateParams createParams, EosNetworkLobby eosLobby, Action<bool, string> onComplete = null);

	void JoinLobby(EosNetworkLobby eosLobby, Action<bool> onComplete = null);

	void LeaveLobby(Action<bool> onComplete = null);

	void UpdateLobbyVisibility(NetworkLobbyVisibility visibility);

	void ShowInviteOverlay();
}
