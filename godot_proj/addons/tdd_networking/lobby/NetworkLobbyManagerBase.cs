#define INCLUDE_LOGGING
using System;
using System.Collections.Generic;
using Epic.OnlineServices;
#if !IOS && !DISABLE_STEAMWORKS
using Steamworks;
#endif

public abstract class NetworkLobbyManagerBase
{
	public static readonly Comparer<NetworkLobbyMember> LobbyMemberIndexDescComparer = Comparer<NetworkLobbyMember>.Create((NetworkLobbyMember a, NetworkLobbyMember b) => a.Index.CompareTo(b.Index));

	public Action<NetworkLobbyMember> OnMemberJoined;

	public Action<NetworkLobbyMember> OnMemberLeft;

	private readonly List<NetworkLobbyMemberData> _pendingMemberJoinedData = new List<NetworkLobbyMemberData>();

	public NetworkLobbyManagerStatus Status { get; protected set; }

	public bool IsLobbyOwner { get; protected set; }

	public NetworkLobbyMember LobbyOwner { get; protected set; }

	public NetworkLobbyMember LocalLobbyMember { get; protected set; }

	public List<NetworkLobbyMember> LobbyMembers { get; } = new List<NetworkLobbyMember>(8);

	public int LobbyMemberPeakCount { get; protected set; }

	public INetworkLobby CurrentLobby { get; protected set; }

	public bool IsInLobby => CurrentLobby != null;

	public bool IsSingleplayerLobby
	{
		get
		{
			if (IsSupportingMultiplayer())
			{
				return LobbyMembers.Count <= 1;
			}
			return true;
		}
	}

	public uint MaxLobbyMembers { get; protected set; }

	public abstract bool IsSupportingMultiplayer();

	public abstract bool IsSupportingOverlay();

	public abstract bool IsSupportingPlayerReporting();

	public abstract void CreateLobby(NetworkLobbyCreateParams createParams, Action<bool, INetworkLobby> onComplete = null);

	public abstract void JoinLobby(string roomCode, Action<bool, INetworkLobby> onComplete = null);

	public abstract void JoinLobby(INetworkLobby lobby, Action<bool, INetworkLobby> onComplete = null);

	public abstract void LeaveLobby();

	public abstract void UpdateLobbyVisibility(NetworkLobbyVisibility visibility, Action<bool> onComplete = null);

	public abstract void ShowInviteOverlay();

	public abstract NetworkLobbyMember GetMemberByUserId(string userId);

	public abstract NetworkLobbyMemberData GetNetworkLobbyMemberData(NetworkLobbyMember member);

	public virtual void OnEnable()
	{
	}

	public virtual void Update()
	{
	}

	public virtual void Cleanup()
	{
		LeaveLobby();
		IsLobbyOwner = false;
		LobbyOwner = null;
		LocalLobbyMember = null;
		LobbyMembers.Clear();
		CurrentLobby = null;
		LobbyMemberPeakCount = 0;
		_pendingMemberJoinedData.Clear();
	}

	public virtual void ReportPlayer(NetworkLobbyMember member, string text, Action<bool> onComplete = null)
	{
	}

	public virtual void OnSetCrossplayAllowed(bool isAllowed)
	{
	}

	public virtual void OnSetAcceptNewConnections(bool accept)
	{
	}

	public byte CreateMemberIndex(NetworkLobbyMember member)
	{
		for (byte i = 1; i < byte.MaxValue; i++)
		{
			if (GetMemberByIndex(i) == null)
			{
				member.Index = i;
				return i;
			}
		}
		Log.Error("No available member index found!", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\lobby\\NetworkLobbyManagerBase.cs", 99);
		return byte.MaxValue;
	}

	public void UpdateMemberIndexes()
	{
		LobbyMembers.Sort(LobbyMemberIndexDescComparer);
	}

	public NetworkLobbyMember GetMemberByIndex(byte index)
	{
		foreach (NetworkLobbyMember member in LobbyMembers)
		{
			if (member.Index == index)
			{
				return member;
			}
		}
		return null;
	}

	public void ProcessMemberJoinedMessage(MemberJoinedNetworkMessage message)
	{
		NetworkLobbyMember member = GetMemberByUserId(message.MemberData.UserId);
		if (member != null)
		{
			if (!object.Equals(member, LocalLobbyMember))
			{
				member.Index = message.MemberData.Index;
				member.User = message.MemberData.User;
				UpdateMemberIndexes();
			}
		}
		else
		{
			_pendingMemberJoinedData.Add(message.MemberData);
		}
	}

	protected void ApplyPendingMemberJoinedData()
	{
		for (int i = _pendingMemberJoinedData.Count - 1; i >= 0; i--)
		{
			NetworkLobbyMemberData data = _pendingMemberJoinedData[i];
			NetworkLobbyMember member = GetMemberByUserId(data.UserId);
			if (!(member == null))
			{
				_pendingMemberJoinedData.RemoveAt(i);
				if (!object.Equals(member, LocalLobbyMember))
				{
					member.Index = data.Index;
					member.User = data.User;
					UpdateMemberIndexes();
				}
			}
		}
	}

#if !IOS && !DISABLE_STEAMWORKS
	public NetworkLobbyMember GetMemberBySteamId(SteamId steamId)
	{
		if (CurrentLobby == null || Network.ConnectionManager == null)
		{
			return null;
		}
		foreach (NetworkLobbyMember member in LobbyMembers)
		{
			if (member != null && (ulong)member.SteamUserId == (ulong)steamId)
			{
				return member;
			}
		}
		return null;
	}
#else
	public NetworkLobbyMember GetMemberBySteamId(ulong steamId) => null;
#endif

	public NetworkLobbyMember GetMemberByEosId(string eosId)
	{
		if (CurrentLobby == null || Network.ConnectionManager == null)
		{
			return null;
		}
		foreach (NetworkLobbyMember member in LobbyMembers)
		{
			if (member != null && member.EosUserId != null && member.EosUserId.ToString() == eosId)
			{
				return member;
			}
		}
		return null;
	}

	public NetworkLobbyMember GetMemberByEosId(ProductUserId eosId)
	{
		if (CurrentLobby == null || Network.ConnectionManager == null)
		{
			return null;
		}
		foreach (NetworkLobbyMember member in LobbyMembers)
		{
			if (member != null && member.EosUserId != null && member.EosUserId == eosId)
			{
				return member;
			}
		}
		return null;
	}

	protected void CleanupNetworkComponentsAfterMemberLeave(NetworkLobbyMember member)
	{
		Network.ComponentManager.MigrateNetworkComponentsOfMember(member);
		Network.UpdateManager.ClearJitterBuffer(member.Index);
	}

	public void ProcessKickMemberMessage(KickMemberNetworkMessage message)
	{
		Network.Instance.Shutdown(NetworkShutdownReason.Kicked);
	}

	public virtual void KickPlayer(NetworkLobbyMember member, NetworkMemberKickReason reason = NetworkMemberKickReason.Unknown)
	{
		KickMemberNetworkMessage message = new KickMemberNetworkMessage
		{
			Reason = reason
		};
		Network.MessageManager.SendMessageToMemberIndex(message, NetworkMessageSendOption.Reliable, member.Index);
	}

	public bool CanCreateOrJoinLobby()
	{
		if (Status != NetworkLobbyManagerStatus.JoiningLobby && Status != NetworkLobbyManagerStatus.CreatingLobby)
		{
			return Status != NetworkLobbyManagerStatus.LeavingLobby;
		}
		return false;
	}
}
