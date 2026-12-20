#if !IOS && !DISABLE_STEAMWORKS
using Steamworks.Data;

public class SteamLeaderboardEntry : ILeaderboardEntry
{
	public GamePlatformUser User { get; set; }

	public bool IsLocalPlayer { get; set; }

	public int Score { get; set; }

	public int GlobalRank { get; set; }

	public LeaderboardEntry Entry { get; private set; }

	public SteamLeaderboardEntry(LeaderboardEntry entry)
	{
		Score = entry.Score;
		GlobalRank = entry.GlobalRank;
		Entry = entry;
		IsLocalPlayer = (ulong)entry.User.Id == (ulong)Steam.UserId;
		User = new GamePlatformUser
		{
			Name = entry.User.Name,
			SteamId = entry.User.Id,
			Platform = GamePlatformType.Steam
		};
	}
}

#endif
