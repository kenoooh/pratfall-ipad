using System.Collections.Generic;

public static class LocalBlockListManager
{
	public static void BlockPlayer(GamePlatformType platform, NetworkLobbyMember member, string playerName)
	{
		string playerId = member.GetLobbyMemberId();
		if (!IsPlayerBlocked(playerId))
		{
			SavegameManager.CurrentSavegame.LocalBlockList.Add(new LocalBlockListEntry
			{
				PlatformType = platform,
				PlayerId = playerId,
				PlayerName = playerName
			});
			SavegameManager.Save();
			UpdateMuteOfBlockedLobbyMembers();
		}
	}

	public static void UnblockPlayer(string playerId)
	{
		for (int i = 0; i < SavegameManager.CurrentSavegame.LocalBlockList.Count; i++)
		{
			if (SavegameManager.CurrentSavegame.LocalBlockList[i].PlayerId == playerId)
			{
				SavegameManager.CurrentSavegame.LocalBlockList.RemoveAt(i--);
				SavegameManager.Save();
				UpdateMuteOfBlockedLobbyMembers();
				break;
			}
		}
	}

	public static bool IsPlayerBlocked(string playerId)
	{
		foreach (LocalBlockListEntry localBlock in SavegameManager.CurrentSavegame.LocalBlockList)
		{
			if (localBlock.PlayerId == playerId)
			{
				return true;
			}
		}
		return false;
	}

	public static void UpdateMuteOfBlockedLobbyMembers()
	{
		foreach (NetworkLobbyMember lobbyManagerLobbyMember in Network.LobbyManager.LobbyMembers)
		{
			if (!lobbyManagerLobbyMember.IsLocal)
			{
				if (IsPlayerBlocked(lobbyManagerLobbyMember.GetLobbyMemberId()))
				{
					Network.VoiceManager.Mute(mute: true, NetworkVoiceMuteReason.LocalBlockList, lobbyManagerLobbyMember);
				}
				else
				{
					Network.VoiceManager.Mute(mute: false, NetworkVoiceMuteReason.LocalBlockList, lobbyManagerLobbyMember);
				}
			}
		}
	}

	public static List<LocalBlockListEntry> GetBlockedPlayers()
	{
		return SavegameManager.CurrentSavegame.LocalBlockList;
	}
}
