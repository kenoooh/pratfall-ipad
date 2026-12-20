#if !IOS && !DISABLE_STEAMWORKS
#define INCLUDE_LOGGING
using System;
using Steamworks.Data;

public class SteamNetworkLobbySync : INetworkLobbyNativeSync
{
	private static SteamNetworkLobby _currentLobby;

	public void CreateLobby(NetworkLobbyCreateParams createParams, EosNetworkLobby eosLobby, Action<bool, string> onComplete = null)
	{
		if (eosLobby == null || string.IsNullOrEmpty(eosLobby.LobbyId))
		{
			onComplete?.Invoke(arg1: false, null);
			return;
		}
		createParams.EosLobbyId = eosLobby.LobbyId;
		SteamNetworkLobbyInterface.CreateLobby(createParams, delegate(bool success, SteamNetworkLobby steamLobby)
		{
			if (success)
			{
				_currentLobby = steamLobby;
				onComplete?.Invoke(arg1: true, _currentLobby.Lobby.Id.ToString());
			}
			else
			{
				Log.Error("Failed to create Steam lobby", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\steam\\SteamNetworkLobbySync.cs", 34);
				onComplete?.Invoke(arg1: false, null);
			}
		});
	}

	public void JoinLobby(EosNetworkLobby eosLobby, Action<bool> onComplete = null)
	{
		SteamNetworkLobby steamLobby = GetSteamLobbyFromId(eosLobby);
		if (steamLobby == null)
		{
			onComplete?.Invoke(obj: false);
			return;
		}
		SteamNetworkLobbyInterface.JoinLobby(steamLobby, delegate(bool success, SteamNetworkLobby joinedLobby)
		{
			if (success)
			{
				_currentLobby = joinedLobby;
			}
			else
			{
				Log.Error("Failed to join Steam lobby", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\steam\\SteamNetworkLobbySync.cs", 58);
			}
			onComplete?.Invoke(success);
		});
	}

	public void LeaveLobby(Action<bool> onComplete = null)
	{
		if (_currentLobby != null)
		{
			SteamNetworkLobbyInterface.LeaveLobby(_currentLobby);
			_currentLobby = null;
			onComplete?.Invoke(obj: true);
		}
		else
		{
			Log.Error("Failed to leave Steam lobby", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\steam\\SteamNetworkLobbySync.cs", 75);
			onComplete?.Invoke(obj: false);
		}
	}

	public void UpdateLobbyVisibility(NetworkLobbyVisibility visibility)
	{
		if (_currentLobby != null)
		{
			SteamNetworkLobbyInterface.UpdateLobbyVisibility(_currentLobby, visibility);
		}
	}

	public void ShowInviteOverlay()
	{
		if (_currentLobby != null)
		{
			SteamNetworkLobbyInterface.ShowInviteOverlay(_currentLobby);
		}
	}

	private static SteamNetworkLobby GetSteamLobbyFromId(EosNetworkLobby eosLobby)
	{
		if (!string.IsNullOrEmpty(eosLobby.NativeLobbyId) && ulong.TryParse(eosLobby.NativeLobbyId, out var lobbyId))
		{
			return new SteamNetworkLobby
			{
				Lobby = new Lobby(lobbyId),
				RoomCode = eosLobby.RoomCode,
				HostId = eosLobby.HostId,
				NativeLobbyId = eosLobby.NativeLobbyId,
				EosLobbyId = eosLobby.LobbyId
			};
		}
		return null;
	}
}

#endif
