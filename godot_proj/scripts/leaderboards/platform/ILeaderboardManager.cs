using System;

public interface ILeaderboardManager
{
	void LoadLeaderboard(string name, Action<bool, ILeaderboard> onComplete);

	void GetLeaderboardEntries(ILeaderboard leaderboard, ILeaderboard previousLeaderboard, LeaderboardMode mode, int count, Action<bool, ILeaderboardEntry[]> onComplete);

	void GetCurrentRank(ILeaderboard leaderboard, Action<bool, int, int> onComplete);

	void SubmitScore(ILeaderboard leaderboard, int score, Action<bool, LeaderboardUpdate> onComplete, int[] details = null);

	string GetCurrentWeekLeaderboardName(bool forceNonDebugLeaderboard = false);

	string GetPreviousWeekLeaderboardName();
}
