using Epic.OnlineServices.Lobby;

public class EosNetworkLobbyManager_Cs : EosNetworkLobbyManager
{
	public EosNetworkLobbyManager_Cs()
	{
		Network.SignalBus.Subscribe<NetworkSignal>(HandleNetworkSignal);
	}

	~EosNetworkLobbyManager_Cs()
	{
		Network.SignalBus.Unsubscribe<NetworkSignal>(HandleNetworkSignal);
	}

	private void HandleNetworkSignal(NetworkSignal signal)
	{
		if (signal.Type == NetworkSignalType.Ready)
		{
			EosLobbyManager.JoinRtcRoomIfPending();
		}
	}

	public override void ShowInviteOverlay()
	{
		Network.LobbyNativeSync?.ShowInviteOverlay();
	}

	public override void OnSetCrossplayAllowed(bool isAllowed)
	{
		EosLobbyManager.Attributes1[0] = new AttributeData
		{
			Key = EosConstants.PlatformKey,
			Value = ((int)Network.GetCrossplayPlatform()).ToString()
		};
		EosLobbyManager.AddAttributesToLobby(EosLobbyManager.LobbyId, EosLobbyManager.Attributes1);
	}
}
