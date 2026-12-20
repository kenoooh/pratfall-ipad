#if !IOS && !DISABLE_STEAMWORKS
using System;
using Steamworks;
using Steamworks.Data;

public class SteamNetworkLobbyInviteHandler
{
	public static SteamNetworkLobbyInviteHandler Instance;

	public static void Setup()
	{
		Instance = new SteamNetworkLobbyInviteHandler();
	}

	public SteamNetworkLobbyInviteHandler()
	{
		SteamFriends.OnGameLobbyJoinRequested += OnGameLobbyJoinRequested;
		CheckIfLaunchedFromInvite();
	}

	~SteamNetworkLobbyInviteHandler()
	{
		SteamFriends.OnGameLobbyJoinRequested -= OnGameLobbyJoinRequested;
	}

	private void OnGameLobbyJoinRequested(Lobby lobby, SteamId steamId)
	{
		if (!SteamClient.IsValid)
		{
			return;
		}
		foreach (INetworkLobby invite in Network.Invites)
		{
			if (invite is SteamNetworkLobby { Lobby: var lobby2 } && (ulong)lobby2.Id == (ulong)lobby.Id)
			{
				return;
			}
		}
		CreateLobbyFromId(lobby, delegate(bool success, INetworkLobby networkLobby)
		{
			if (success && networkLobby != null)
			{
				Network.AddAcceptedInviteToQueue(networkLobby);
			}
		});
	}

	private void CheckIfLaunchedFromInvite()
	{
		if (!SteamClient.IsValid)
		{
			return;
		}
		string[] args = Environment.GetCommandLineArgs();
		for (int i = 0; i < args.Length; i++)
		{
			if (!args[i].StartsWith("+connect_lobby") || i >= args.Length - 1 || !ulong.TryParse(args[i + 1], out var lobbyId))
			{
				continue;
			}
			CreateLobbyFromId(new Lobby(lobbyId), delegate(bool success, INetworkLobby steamLobby)
			{
				if (success && steamLobby != null)
				{
					Network.Invites.Enqueue(steamLobby);
				}
			});
			break;
		}
	}

	private static void CreateLobbyFromId(Lobby lobby, Action<bool, INetworkLobby> onComplete)
	{
		SteamNetworkLobbyInterface.RefreshLobbyData(lobby, delegate(bool success, Lobby updatedLobby)
		{
			if (!success)
			{
				onComplete?.Invoke(arg1: false, null);
			}
			else
			{
				string eosLobbyIdFromLobby = SteamNetworkLobbyInterface.GetEosLobbyIdFromLobby(updatedLobby);
				if (string.IsNullOrEmpty(eosLobbyIdFromLobby))
				{
					SteamNetworkLobby arg = new SteamNetworkLobby
					{
						Lobby = updatedLobby,
						RoomCode = SteamNetworkLobbyInterface.GetRoomCodeFromLobby(updatedLobby),
						HostId = SteamNetworkLobbyInterface.GetHostIdFromLobby(updatedLobby),
						EosLobbyId = eosLobbyIdFromLobby
					};
					onComplete?.Invoke(arg1: true, arg);
				}
				else
				{
					EosNetworkLobby arg2 = new EosNetworkLobby
					{
						LobbyId = eosLobbyIdFromLobby,
						RoomCode = SteamNetworkLobbyInterface.GetRoomCodeFromLobby(updatedLobby),
						HostId = SteamNetworkLobbyInterface.GetHostIdFromLobby(updatedLobby)
					};
					onComplete?.Invoke(arg1: true, arg2);
				}
			}
		});
	}
}

#endif
