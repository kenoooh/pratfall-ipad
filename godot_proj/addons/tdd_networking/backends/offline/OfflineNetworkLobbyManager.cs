using System;

public class OfflineNetworkLobbyManager : NetworkLobbyManagerBase
{
	private readonly INetworkLobby _lobby = new OfflineNetworkLobby();

	private readonly NetworkLobbyMember _localUser = new NetworkLobbyMember
	{
		MemberType = NetworkBackendType.Native,
		Index = 1,
		IsServer = true,
		IsLocal = true,
		SteamUserId = Steam.UserId,
		User = Game.Platform.GetUser()
	};

	public override void OnEnable()
	{
		base.OnEnable();
		base.IsLobbyOwner = true;
		base.LobbyOwner = _localUser;
		base.LocalLobbyMember = _localUser;
		base.LobbyMembers.Add(_localUser);
		base.CurrentLobby = _lobby;
	}

	public override bool IsSupportingMultiplayer()
	{
		return false;
	}

	public override bool IsSupportingOverlay()
	{
		return false;
	}

	public override bool IsSupportingPlayerReporting()
	{
		return false;
	}

	public override void CreateLobby(NetworkLobbyCreateParams createParams, Action<bool, INetworkLobby> onComplete = null)
	{
		base.Status = NetworkLobbyManagerStatus.InLobby;
		Network.PrefabManager.EnsureDataIsLoaded();
		onComplete?.Invoke(arg1: true, _lobby);
	}

	public override void JoinLobby(string roomCode, Action<bool, INetworkLobby> onComplete = null)
	{
		base.Status = NetworkLobbyManagerStatus.InLobby;
		Network.PrefabManager.EnsureDataIsLoaded();
		onComplete?.Invoke(arg1: true, _lobby);
	}

	public override void JoinLobby(INetworkLobby lobby, Action<bool, INetworkLobby> onComplete = null)
	{
		base.Status = NetworkLobbyManagerStatus.InLobby;
		Network.PrefabManager.EnsureDataIsLoaded();
		onComplete?.Invoke(arg1: true, _lobby);
	}

	public override void LeaveLobby()
	{
		base.Status = NetworkLobbyManagerStatus.Ready;
	}

	public override void UpdateLobbyVisibility(NetworkLobbyVisibility visibility, Action<bool> onComplete = null)
	{
		onComplete?.Invoke(obj: true);
	}

	public override void ShowInviteOverlay()
	{
	}

	public override NetworkLobbyMember GetMemberByUserId(string userId)
	{
		return _localUser;
	}

	public override NetworkLobbyMemberData GetNetworkLobbyMemberData(NetworkLobbyMember member)
	{
		return new NetworkLobbyMemberData
		{
			Index = member.Index
		};
	}
}
