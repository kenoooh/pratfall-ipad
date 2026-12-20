#if !IOS && !DISABLE_STEAMWORKS
#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Collections.Generic;
using Epic.OnlineServices;
using Steamworks;
using Steamworks.Data;

public class SteamNetworkLobbyManager : NetworkLobbyManagerBase
{
	private readonly Dictionary<ulong, string> _memberIds = new Dictionary<ulong, string>(8);

	public SteamNetworkLobbyManager()
	{
		base.MaxLobbyMembers = ((Network.Config.MaxLobbyMembers != 0) ? Network.Config.MaxLobbyMembers : 250u);
		SteamMatchmaking.OnLobbyMemberJoined += OnLobbyMemberJoined;
		SteamMatchmaking.OnLobbyMemberDisconnected += OnLobbyMemberDisconnected;
		SteamMatchmaking.OnLobbyMemberKicked += OnLobbyMemberKicked;
		SteamMatchmaking.OnLobbyMemberLeave += OnLobbyMemberLeave;
		SteamMatchmaking.OnLobbyMemberDataChanged += OnLobbyMemberDataChanged;
	}

	~SteamNetworkLobbyManager()
	{
		SteamMatchmaking.OnLobbyMemberJoined -= OnLobbyMemberJoined;
		SteamMatchmaking.OnLobbyMemberDisconnected -= OnLobbyMemberDisconnected;
		SteamMatchmaking.OnLobbyMemberKicked -= OnLobbyMemberKicked;
		SteamMatchmaking.OnLobbyMemberLeave -= OnLobbyMemberLeave;
		SteamMatchmaking.OnLobbyMemberDataChanged -= OnLobbyMemberDataChanged;
	}

	public override void Cleanup()
	{
		base.Cleanup();
		_memberIds.Clear();
	}

	private void OnLobbyMemberJoined(Lobby lobby, Friend friend)
	{
		AddMember(lobby, friend.Id);
	}

	private void OnLobbyMemberDisconnected(Lobby lobby, Friend friend)
	{
		RemoveMember(friend.Id);
	}

	private void OnLobbyMemberKicked(Lobby lobby, Friend friend0, Friend friend1)
	{
		RemoveMember(friend0.Id);
	}

	private void OnLobbyMemberLeave(Lobby lobby, Friend friend)
	{
		RemoveMember(friend.Id);
	}

	private void OnLobbyMemberDataChanged(Lobby lobby, Friend friend)
	{
		ProductUserId eosUserId = SteamNetworkLobbyInterface.GetEosUserIdFromLobbyMemberData(lobby, friend);
		if (!(eosUserId == null))
		{
			_memberIds[friend.Id.Value] = eosUserId.ToString();
			NetworkLobbyMember member = GetMember(friend.Id);
			if (!(member == null))
			{
				member.EosUserId = eosUserId;
			}
		}
	}

	public override bool IsSupportingMultiplayer()
	{
		return true;
	}

	public override bool IsSupportingOverlay()
	{
		if (SteamClient.IsValid)
		{
			return SteamUtils.IsOverlayEnabled;
		}
		return false;
	}

	public override bool IsSupportingPlayerReporting()
	{
		return false;
	}

	public override void CreateLobby(NetworkLobbyCreateParams createParams, Action<bool, INetworkLobby> onComplete = null)
	{
		if (!SteamClient.IsValid || base.CurrentLobby != null || base.Status == NetworkLobbyManagerStatus.CreatingLobby)
		{
			onComplete?.Invoke(arg1: false, null);
			return;
		}
		base.Status = NetworkLobbyManagerStatus.CreatingLobby;
		if (!Network.ConnectionManager.CanHost)
		{
			onComplete?.Invoke(arg1: false, null);
			Network.Instance.Shutdown(NetworkShutdownReason.Error);
			Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.LobbyCreateFailed));
			return;
		}
		SteamNetworkLobbyInterface.CreateLobby(createParams, delegate(bool success, SteamNetworkLobby createdLobby)
		{
			if (success && createdLobby != null)
			{
				base.IsLobbyOwner = true;
				base.CurrentLobby = createdLobby;
				Network.PrefabManager.EnsureDataIsLoaded();
				ReadLobbyMembers();
				onComplete?.Invoke(arg1: true, base.CurrentLobby);
				Network.ConnectionManager.SetReady();
				Network.UpdateManager.HasReceivedFullState = true;
				base.Status = NetworkLobbyManagerStatus.InLobby;
				Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.LobbyCreated));
			}
			else
			{
				base.IsLobbyOwner = false;
				base.CurrentLobby = null;
				Network.Instance.Shutdown(NetworkShutdownReason.Error);
				Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.LobbyCreateFailed));
				onComplete?.Invoke(arg1: false, null);
			}
		});
	}

	public override void JoinLobby(string roomCode, Action<bool, INetworkLobby> onComplete = null)
	{
		if (!SteamClient.IsValid || base.CurrentLobby != null || base.Status == NetworkLobbyManagerStatus.JoiningLobby)
		{
			onComplete?.Invoke(arg1: false, null);
			return;
		}
		base.Status = NetworkLobbyManagerStatus.JoiningLobby;
		SteamNetworkLobbyInterface.SearchLobby(roomCode, 3, delegate(bool success, SteamNetworkLobby foundLobby)
		{
			if (success && foundLobby != null)
			{
				base.Status = NetworkLobbyManagerStatus.Ready;
				JoinLobby(foundLobby, onComplete);
			}
			else
			{
				onComplete?.Invoke(arg1: false, null);
				Network.Instance.Shutdown(NetworkShutdownReason.Error);
				Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.LobbyNotFound));
			}
		});
	}

	public override void JoinLobby(INetworkLobby lobby, Action<bool, INetworkLobby> onComplete = null)
	{
		if (!SteamClient.IsValid || base.CurrentLobby != null || base.Status == NetworkLobbyManagerStatus.JoiningLobby)
		{
			onComplete?.Invoke(arg1: false, null);
		}
		else if (lobby is SteamNetworkLobby steamLobby)
		{
			base.Status = NetworkLobbyManagerStatus.JoiningLobby;
			SteamNetworkLobbyInterface.JoinLobby(steamLobby, delegate(bool success, SteamNetworkLobby joinedLobby)
			{
				base.IsLobbyOwner = false;
				if (success && joinedLobby != null)
				{
					base.CurrentLobby = joinedLobby;
					Network.PrefabManager.EnsureDataIsLoaded();
					ReadLobbyMembers();
					base.Status = NetworkLobbyManagerStatus.InLobby;
					onComplete?.Invoke(arg1: true, null);
					Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.LobbyJoined));
				}
				else
				{
					base.CurrentLobby = null;
					onComplete?.Invoke(arg1: false, null);
					Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.LobbyJoinFailed));
				}
			});
		}
		else
		{
			onComplete?.Invoke(arg1: false, null);
			Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.LobbyJoinFailed));
		}
	}

	public override void LeaveLobby()
	{
		if (base.CurrentLobby == null || base.Status == NetworkLobbyManagerStatus.LeavingLobby || !SteamClient.IsValid)
		{
			base.Status = NetworkLobbyManagerStatus.Ready;
			base.CurrentLobby = null;
			return;
		}
		base.Status = NetworkLobbyManagerStatus.LeavingLobby;
		if (base.CurrentLobby is SteamNetworkLobby steamLobby)
		{
			SteamNetworkLobbyInterface.LeaveLobby(steamLobby);
		}
		base.CurrentLobby = null;
		base.IsLobbyOwner = false;
		Network.ConnectionManager.DisconnectAll();
		base.Status = NetworkLobbyManagerStatus.Ready;
		Network.SignalBus.Publish(NetworkSignal.Create(NetworkSignalType.LobbyLeft));
	}

	public override void OnSetAcceptNewConnections(bool accept)
	{
		if (!SteamClient.IsValid)
		{
			return;
		}
		try
		{
			if (base.CurrentLobby is SteamNetworkLobby { Lobby: var lobby })
			{
				lobby.SetJoinable(accept);
			}
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
	}

	public override void UpdateLobbyVisibility(NetworkLobbyVisibility visibility, Action<bool> onComplete = null)
	{
		if (base.CurrentLobby is SteamNetworkLobby steamLobby)
		{
			bool result = SteamNetworkLobbyInterface.UpdateLobbyVisibility(steamLobby, visibility);
			onComplete?.Invoke(result);
		}
		else
		{
			onComplete?.Invoke(obj: false);
		}
	}

	public override void ShowInviteOverlay()
	{
		if (base.CurrentLobby is SteamNetworkLobby steamLobby)
		{
			SteamNetworkLobbyInterface.ShowInviteOverlay(steamLobby);
		}
	}

	public override NetworkLobbyMember GetMemberByUserId(string userId)
	{
		if (!ulong.TryParse(userId, out var result))
		{
			return null;
		}
		return GetMember(result);
	}

	public override NetworkLobbyMemberData GetNetworkLobbyMemberData(NetworkLobbyMember member)
	{
		return new NetworkLobbyMemberData
		{
			UserId = member.SteamUserId.ToString(),
			Index = member.Index,
			User = member.User
		};
	}

	private NetworkLobbyMember GetMember(SteamId userId)
	{
		foreach (NetworkLobbyMember member in base.LobbyMembers)
		{
			if (member != null && member.SteamUserId.Value == userId.Value)
			{
				return member;
			}
		}
		return null;
	}

	private void AddMember(Lobby lobby, SteamId userId)
	{
		if (!SteamClient.IsValid || base.CurrentLobby == null)
		{
			return;
		}
		NetworkLobbyMember member = GetMember(userId);
		if (member != null)
		{
			return;
		}
		NetworkBackendType backendType = base.CurrentLobby.BackendType;
		member = new NetworkLobbyMember
		{
			MemberType = backendType,
			SteamUserId = userId,
			IsServer = (lobby.Owner.Id.Value == userId.Value),
			IsLocal = (userId.Value == Steam.UserId.Value),
			User = Game.Platform.GetUser()
		};
		string eosUserId;
		if (member.IsLocal)
		{
			member.EosUserId = EosManager.LocalUser;
		}
		else if (member.IsServer)
		{
			member.EosUserId = ProductUserId.FromString(base.CurrentLobby.HostId);
		}
		else if (_memberIds.TryGetValue(userId.Value, out eosUserId))
		{
			member.EosUserId = ProductUserId.FromString(eosUserId);
		}
		else
		{
			ProductUserId eosId = SteamNetworkLobbyInterface.GetEosUserIdFromLobbyMemberData(lobby, new Friend(userId));
			if (eosId != null)
			{
				member.EosUserId = eosId;
			}
		}
		base.LobbyMembers.Add(member);
		if (member.IsLocal)
		{
			base.LocalLobbyMember = member;
			member.Status = NetworkConnectionStatus.IsLocal;
			if (base.IsLobbyOwner)
			{
				member.Index = CreateMemberIndex(member);
			}
		}
		else if (!base.IsLobbyOwner && member.IsServer)
		{
			WaitFrameJob.Create(delegate
			{
				Network.ConnectionManager.Connect(member);
			}, 1uL);
		}
		if (base.LobbyMembers.Count > base.LobbyMemberPeakCount)
		{
			base.LobbyMemberPeakCount = base.LobbyMembers.Count;
		}
		if (member.IsServer)
		{
			base.LobbyOwner = member;
		}
		OnMemberJoined?.Invoke(member);
	}

	private void RemoveMember(SteamId userId)
	{
		if (!SteamClient.IsValid)
		{
			return;
		}
		NetworkLobbyMember member = GetMember(userId);
		if (!(member == null))
		{
			if (!base.IsLobbyOwner && member.IsServer)
			{
				Network.Instance.Shutdown(NetworkShutdownReason.ServerLeft);
				return;
			}
			if (member.IsLocal)
			{
				base.LocalLobbyMember = null;
				Network.Instance.Shutdown(NetworkShutdownReason.LocalUserLeftLobby);
				return;
			}
			CleanupNetworkComponentsAfterMemberLeave(member);
			_memberIds.Remove(member.SteamUserId.Value);
			base.LobbyMembers.Remove(member);
			OnMemberLeft?.Invoke(member);
		}
	}

	private void ReadLobbyMembers()
	{
		if (!SteamClient.IsValid || !(base.CurrentLobby is SteamNetworkLobby { Lobby: var lobby } steamLobby))
		{
			return;
		}
		foreach (Friend member in lobby.Members)
		{
			if (GetMember(member.Id) == null)
			{
				AddMember(steamLobby.Lobby, member.Id);
			}
		}
	}
}

#endif
