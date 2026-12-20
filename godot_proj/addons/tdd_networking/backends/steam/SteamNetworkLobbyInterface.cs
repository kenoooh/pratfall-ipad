#if !IOS && !DISABLE_STEAMWORKS
#define INCLUDE_LOGGING
#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Threading.Tasks;
using Epic.OnlineServices;
using Steamworks;
using Steamworks.Data;

public static class SteamNetworkLobbyInterface
{
	private const string EosLobbyKey = "EosLobby";

	private const string RoomCodeKey = "RoomCode";

	private const string HostIdKey = "HostId";

	private const string UserIdKey = "UserId";

	public static void CreateLobby(NetworkLobbyCreateParams createParams, Action<bool, SteamNetworkLobby> onComplete = null)
	{
		if (!SteamClient.IsValid)
		{
			onComplete?.Invoke(arg1: false, null);
		}
		else
		{
			CreateLobbyAsync(createParams, onComplete);
		}
	}

	private static async Task CreateLobbyAsync(NetworkLobbyCreateParams createParams, Action<bool, SteamNetworkLobby> onComplete = null)
	{
		Lobby? lobbyResult = await SteamMatchmaking.CreateLobbyAsync((int)Network.Config.MaxLobbyMembers);
		if (lobbyResult.HasValue)
		{
			Lobby lobby = lobbyResult.Value;
			SteamNetworkLobby steamLobby = new SteamNetworkLobby
			{
				Lobby = lobby,
				RoomCode = createParams.RoomCode,
				EosLobbyId = createParams.EosLobbyId
			};
			UpdateLobbyVisibility(steamLobby, createParams.Visibility);
			string localUserId = Network.ConnectionManager.GetEosUserId();
			if (!string.IsNullOrEmpty(localUserId))
			{
				steamLobby.HostId = localUserId;
				steamLobby.Lobby.SetMemberData("UserId", localUserId);
				SetLobbyData(steamLobby, "HostId", localUserId);
			}
			else
			{
				Log.Error("Failed to get eos user id at lobby create", "[color=brown]Steam[/color]", "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\backends\\steam\\SteamNetworkLobbyInterface.cs", 62);
			}
			if (!string.IsNullOrEmpty(createParams.RoomCode))
			{
				SetLobbyData(steamLobby, "RoomCode", createParams.RoomCode);
			}
			if (!string.IsNullOrEmpty(createParams.EosLobbyId))
			{
				SetLobbyData(steamLobby, "EosLobby", createParams.EosLobbyId);
			}
			onComplete?.Invoke(arg1: true, steamLobby);
		}
		else
		{
			onComplete?.Invoke(arg1: false, null);
		}
	}

	public static void SearchLobby(string roomCode, int maxAttempts, Action<bool, SteamNetworkLobby> onComplete = null)
	{
		if (!SteamClient.IsValid || string.IsNullOrEmpty(roomCode))
		{
			onComplete?.Invoke(arg1: false, null);
		}
		else
		{
			SearchLobbyAsync(roomCode, maxAttempts, onComplete);
		}
	}

	private static async Task SearchLobbyAsync(string roomCode, int maxAttempts, Action<bool, SteamNetworkLobby> onComplete = null)
	{
		_ = 1;
		try
		{
			Lobby[] lobbies = null;
			for (int attempt = 0; attempt < maxAttempts; attempt++)
			{
				lobbies = await SteamMatchmaking.LobbyList.WithKeyValue("RoomCode", roomCode).FilterDistanceWorldwide().RequestAsync();
				if (lobbies != null && lobbies.Length != 0)
				{
					break;
				}
				if (attempt < maxAttempts - 1)
				{
					await Task.Delay(2000);
				}
			}
			if (lobbies != null && lobbies.Length != 0)
			{
				Lobby lobby = lobbies[0];
				SteamNetworkLobby steamLobby = new SteamNetworkLobby
				{
					Lobby = lobby,
					RoomCode = roomCode,
					HostId = GetHostIdFromLobby(lobby),
					EosLobbyId = GetEosLobbyIdFromLobby(lobby)
				};
				onComplete?.Invoke(arg1: true, steamLobby);
			}
			else
			{
				onComplete?.Invoke(arg1: false, null);
			}
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
			onComplete?.Invoke(arg1: false, null);
		}
	}

	public static void JoinLobby(SteamNetworkLobby lobbyToJoin, Action<bool, SteamNetworkLobby> onComplete = null)
	{
		if (!SteamClient.IsValid || lobbyToJoin == null)
		{
			onComplete?.Invoke(arg1: false, null);
		}
		else
		{
			JoinLobbyAsync(lobbyToJoin, onComplete);
		}
	}

	private static async Task JoinLobbyAsync(SteamNetworkLobby lobbyToJoin, Action<bool, SteamNetworkLobby> onComplete = null)
	{
		Lobby? lobbyResult = await SteamMatchmaking.JoinLobbyAsync(lobbyToJoin.Lobby.Id);
		if (lobbyResult.HasValue)
		{
			Lobby joinedLobby = lobbyResult.Value;
			SteamNetworkLobby steamLobby = new SteamNetworkLobby
			{
				Lobby = joinedLobby,
				RoomCode = GetRoomCodeFromLobby(joinedLobby),
				HostId = GetHostIdFromLobby(joinedLobby),
				EosLobbyId = GetEosLobbyIdFromLobby(joinedLobby)
			};
			try
			{
				string localUserId = Network.ConnectionManager.GetEosUserId();
				if (!string.IsNullOrEmpty(localUserId))
				{
					joinedLobby.SetMemberData("UserId", localUserId);
				}
			}
			catch (Exception exception)
			{
				CrashReporter.CaptureException(exception);
			}
			onComplete?.Invoke(arg1: true, steamLobby);
		}
		else
		{
			onComplete?.Invoke(arg1: false, null);
		}
	}

	public static bool LeaveLobby(SteamNetworkLobby steamLobby)
	{
		if (!SteamClient.IsValid || steamLobby == null)
		{
			return false;
		}
		steamLobby.Lobby.Leave();
		return true;
	}

	public static string GetHostIdFromLobby(Lobby lobby)
	{
		try
		{
			string hostId = lobby.GetData("HostId");
			if (!string.IsNullOrEmpty(hostId))
			{
				return hostId;
			}
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
		return lobby.Owner.Id.Value.ToString();
	}

	public static string GetEosLobbyIdFromLobby(Lobby lobby)
	{
		try
		{
			string eosLobbyId = lobby.GetData("EosLobby");
			if (!string.IsNullOrEmpty(eosLobbyId))
			{
				return eosLobbyId;
			}
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
		return null;
	}

	public static string GetRoomCodeFromLobby(Lobby lobby)
	{
		try
		{
			string roomCode = lobby.GetData("RoomCode");
			if (!string.IsNullOrEmpty(roomCode))
			{
				return roomCode;
			}
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
		return null;
	}

	public static bool SetLobbyData(SteamNetworkLobby steamLobby, string key, string value)
	{
		try
		{
			if (steamLobby.Lobby.SetData(key, value))
			{
				return true;
			}
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
		return false;
	}

	public static bool UpdateLobbyVisibility(SteamNetworkLobby steamLobby, NetworkLobbyVisibility visibility)
	{
		if (!SteamClient.IsValid || steamLobby == null)
		{
			return false;
		}
		try
		{
			return visibility switch
			{
				NetworkLobbyVisibility.Public => steamLobby.Lobby.SetPublic(), 
				NetworkLobbyVisibility.Private => steamLobby.Lobby.SetPrivate(), 
				NetworkLobbyVisibility.FriendsOnly => steamLobby.Lobby.SetFriendsOnly(), 
				_ => false, 
			};
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
		return false;
	}

	public static void ShowInviteOverlay(SteamNetworkLobby steamLobby)
	{
		if (!SteamClient.IsValid || steamLobby == null)
		{
			return;
		}
		try
		{
			SteamFriends.OpenGameInviteOverlay(steamLobby.Lobby.Id);
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
	}

	public static ProductUserId GetEosUserIdFromLobbyMemberData(Lobby lobby, Friend friend)
	{
		string userId = lobby.GetMemberData(friend, "UserId");
		if (string.IsNullOrEmpty(userId))
		{
			return null;
		}
		return ProductUserId.FromString(userId);
	}

	public static async Task<bool> RefreshLobbyDataAsync(Lobby lobby, int timeoutMs = 5000)
	{
		TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
		SteamMatchmaking.OnLobbyDataChanged += OnDataChanged;
		lobby.Refresh();
		Task timeout = Task.Delay(timeoutMs);
		if (await Task.WhenAny(tcs.Task, timeout) == timeout)
		{
			SteamMatchmaking.OnLobbyDataChanged -= OnDataChanged;
			return false;
		}
		return true;
		void OnDataChanged(Lobby updatedLobby)
		{
			if ((ulong)updatedLobby.Id == (ulong)lobby.Id)
			{
				SteamMatchmaking.OnLobbyDataChanged -= OnDataChanged;
				tcs.TrySetResult(result: true);
			}
		}
	}

	public static void RefreshLobbyData(Lobby lobby, Action<bool, Lobby> onComplete)
	{
		SteamMatchmaking.OnLobbyDataChanged += OnDataChanged;
		if (!lobby.Refresh())
		{
			SteamMatchmaking.OnLobbyDataChanged -= OnDataChanged;
			onComplete?.Invoke(arg1: false, default(Lobby));
		}
		void OnDataChanged(Lobby updatedLobby)
		{
			if ((ulong)updatedLobby.Id == (ulong)lobby.Id)
			{
				onComplete?.Invoke(arg1: true, updatedLobby);
				SteamMatchmaking.OnLobbyDataChanged -= OnDataChanged;
			}
		}
	}
}

#endif
