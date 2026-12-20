#if !IOS && !DISABLE_STEAMWORKS
using Steamworks.Data;

public class SteamLeaderboard : ILeaderboard
{
	public Leaderboard Leaderboard { get; set; }
}

#endif
