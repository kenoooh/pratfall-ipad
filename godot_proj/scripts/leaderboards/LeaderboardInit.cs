public static class LeaderboardInit
{
	public static ILeaderboardManager GetLeaderboardManager()
	{
#if !IOS && !DISABLE_STEAMWORKS
		return new SteamLeaderboardManager();
#else
		return null;
#endif
	}
}
