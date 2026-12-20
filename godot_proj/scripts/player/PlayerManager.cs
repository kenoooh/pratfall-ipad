using System;
using System.Collections.Generic;
using Godot;

public partial class PlayerManager : Node
{
	public static PlayerManager Instance;

	public static Action<Player> OnPlayerJoined;

	public static Action<Player> OnPlayerLeft;

	public static Action<bool> OnAllPlayersPaused;

	private Player _localPlayer;

	private readonly List<Player> _players = new List<Player>();

	public bool AreAllPlayersPaused { get; set; }

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
		NetworkLobbyManagerBase lobbyManager = Network.LobbyManager;
		lobbyManager.OnMemberJoined = (Action<NetworkLobbyMember>)Delegate.Combine(lobbyManager.OnMemberJoined, new Action<NetworkLobbyMember>(OnMemberJoined));
		NetworkVoiceManager voiceManager = Network.VoiceManager;
		voiceManager.OnVoiceParticipantStatusChanged = (Action)Delegate.Combine(voiceManager.OnVoiceParticipantStatusChanged, new Action(OnVoiceParticipantStatusChanged));
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		NetworkLobbyManagerBase lobbyManager = Network.LobbyManager;
		lobbyManager.OnMemberJoined = (Action<NetworkLobbyMember>)Delegate.Remove(lobbyManager.OnMemberJoined, new Action<NetworkLobbyMember>(OnMemberJoined));
		NetworkVoiceManager voiceManager = Network.VoiceManager;
		voiceManager.OnVoiceParticipantStatusChanged = (Action)Delegate.Remove(voiceManager.OnVoiceParticipantStatusChanged, new Action(OnVoiceParticipantStatusChanged));
	}

	private void OnVoiceParticipantStatusChanged()
	{
		LocalBlockListManager.UpdateMuteOfBlockedLobbyMembers();
	}

	private void OnMemberJoined(NetworkLobbyMember member)
	{
		if (member != null && member.IsLocal && _localPlayer.IsValid())
		{
			_localPlayer.QueueFree();
		}
	}

	public void RegisterPlayer(Player player)
	{
		_players.Add(player);
		OnPlayerJoined?.Invoke(player);
		UpdateRichPresence();
		ProcessPlayerPausedChange();
	}

	public void UnregisterPlayer(Player player)
	{
		_players.Remove(player);
		OnPlayerLeft?.Invoke(player);
		UpdateRichPresence();
		ProcessPlayerPausedChange();
	}

	public List<Player> GetAllPlayer()
	{
		return _players;
	}

	public Player GetLocalPlayer()
	{
		return _localPlayer;
	}

	public Player GetPlayer(byte playerId)
	{
		foreach (Player player in _players)
		{
			if (player.IsValid() && player.GetPlayerId() == playerId)
			{
				return player;
			}
		}
		return null;
	}

	public void ProcessPlayerPausedChange()
	{
		bool paused = true;
		foreach (Player player in _players)
		{
			if (player.IsValid() && !player.IsPaused())
			{
				paused = false;
				break;
			}
		}
		if (paused != AreAllPlayersPaused)
		{
			AreAllPlayersPaused = paused;
			OnAllPlayersPaused?.Invoke(paused);
		}
	}

	public bool IsSomeoneUsingMods()
	{
		foreach (Player player in _players)
		{
			if (player.IsValid() && player.IsUsingMods())
			{
				return true;
			}
		}
		return false;
	}

	private void UpdateRichPresence()
	{
		Game.Platform.SetRichPresence("steam_player_group_size", (_players.Count <= 1) ? null : _players.Count.ToString());
	}
}
