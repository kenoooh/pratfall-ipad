#if !IOS && !DISABLE_STEAMWORKS
using System;
using System.Threading.Tasks;
using Steamworks;
using Steamworks.Data;

public class SteamLeaderboardManager : ILeaderboardManager
{
	private static readonly SteamId[] Ids = new SteamId[1];

	public void LoadLeaderboard(string name, Action<bool, ILeaderboard> onComplete)
	{
		if (!SteamClient.IsValid)
		{
			onComplete?.Invoke(arg1: false, null);
		}
		else
		{
			LoadLeaderboardAsync(name, onComplete);
		}
	}

	private async Task LoadLeaderboardAsync(string name, Action<bool, ILeaderboard> onComplete)
	{
		Leaderboard? leaderboard = await SteamUserStats.FindOrCreateLeaderboardAsync(name, LeaderboardSort.Ascending, LeaderboardDisplay.TimeMilliSeconds);
		if (leaderboard.HasValue)
		{
			onComplete?.Invoke(arg1: true, new SteamLeaderboard
			{
				Leaderboard = leaderboard.Value
			});
		}
		else
		{
			onComplete?.Invoke(arg1: false, null);
		}
	}

	public void GetLeaderboardEntries(ILeaderboard leaderboard, ILeaderboard previousLeaderboard, LeaderboardMode mode, int count, Action<bool, ILeaderboardEntry[]> onComplete)
	{
		SteamLeaderboard steamLeaderboard = leaderboard as SteamLeaderboard;
		if (steamLeaderboard != null)
		{
			SteamLeaderboard steamPreviousLeaderboard = previousLeaderboard as SteamLeaderboard;
			if (steamPreviousLeaderboard != null)
			{
				Task.Run(async delegate
				{
					LeaderboardEntry[] entries = null;
					switch (mode)
					{
					case LeaderboardMode.Player:
						entries = await steamLeaderboard.Leaderboard.GetScoresAroundUserAsync();
						break;
					case LeaderboardMode.Friends:
						entries = await steamLeaderboard.Leaderboard.GetScoresFromFriendsAsync();
						break;
					case LeaderboardMode.Top:
						entries = await steamLeaderboard.Leaderboard.GetScoresAsync(count);
						break;
					case LeaderboardMode.Previous:
						entries = await steamPreviousLeaderboard.Leaderboard.GetScoresAsync(count);
						break;
					}
					MainThreadDispatcher.Instance.Enqueue(delegate
					{
						if (entries != null && entries.Length != 0)
						{
							ILeaderboardEntry[] array = new ILeaderboardEntry[entries.Length];
							for (int i = 0; i < entries.Length; i++)
							{
								array[i] = new SteamLeaderboardEntry(entries[i]);
							}
							onComplete?.Invoke(arg1: true, array);
						}
						else
						{
							onComplete?.Invoke(arg1: false, null);
						}
					});
				});
				return;
			}
		}
		onComplete?.Invoke(arg1: false, null);
	}

	public void GetCurrentRank(ILeaderboard leaderboard, Action<bool, int, int> onComplete)
	{
		if (!SteamClient.IsValid)
		{
			onComplete?.Invoke(arg1: false, -1, -1);
		}
		else
		{
			GetCurrentRankAsync(leaderboard, onComplete);
		}
	}

	private async Task GetCurrentRankAsync(ILeaderboard leaderboard, Action<bool, int, int> onComplete)
	{
		if (leaderboard is SteamLeaderboard steamLeaderboard)
		{
			Ids[0] = Steam.UserId;
			LeaderboardEntry[] entries = await steamLeaderboard.Leaderboard.GetScoresForUsersAsync(Ids);
			if (entries == null || entries.Length == 0)
			{
				onComplete?.Invoke(arg1: false, -1, -1);
			}
			else
			{
				onComplete?.Invoke(arg1: true, entries[0].GlobalRank, entries[0].Score);
			}
		}
		else
		{
			onComplete?.Invoke(arg1: false, -1, -1);
		}
	}

	public void SubmitScore(ILeaderboard leaderboard, int score, Action<bool, LeaderboardUpdate> onComplete, int[] details = null)
	{
		if (!SteamClient.IsValid)
		{
			onComplete?.Invoke(arg1: false, default(LeaderboardUpdate));
		}
		else
		{
			SubmitScoreAsync(leaderboard, score, onComplete, details);
		}
	}

	private async Task SubmitScoreAsync(ILeaderboard leaderboard, int score, Action<bool, LeaderboardUpdate> onComplete, int[] details = null)
	{
		if (leaderboard is SteamLeaderboard { Leaderboard: var leaderboard2 })
		{
			Steamworks.Data.LeaderboardUpdate? result = await leaderboard2.SubmitScoreAsync(score, details);
			if (result.HasValue)
			{
				Steamworks.Data.LeaderboardUpdate value = result.Value;
				onComplete?.Invoke(arg1: true, new LeaderboardUpdate
				{
					Score = value.Score,
					Changed = value.Changed,
					NewGlobalRank = value.NewGlobalRank,
					OldGlobalRank = value.OldGlobalRank
				});
				return;
			}
		}
		onComplete?.Invoke(arg1: false, default(LeaderboardUpdate));
	}

	public string GetCurrentWeekLeaderboardName(bool forceNonDebugLeaderboard = false)
	{
		return $"{"Weekly_"}{Helper.GetCalendarWeekAndYear()}";
	}

	public string GetPreviousWeekLeaderboardName()
	{
		DateTime now = DateTime.UtcNow.AddDays(-7.0);
		return $"{"Weekly_"}{Helper.GetCalendarWeekAndYear(now)}";
	}
}

#endif
