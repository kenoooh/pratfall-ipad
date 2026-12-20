public interface ILeaderboardEntry
{
	GamePlatformUser User { get; set; }

	bool IsLocalPlayer { get; set; }

	int Score { get; set; }

	int GlobalRank { get; set; }
}
