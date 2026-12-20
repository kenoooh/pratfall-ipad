public struct SpeedrunLeaderboardUpdate
{
	public int Score;

	public bool Changed;

	public int NewGlobalRank;

	public int OldGlobalRank;

	public int RankChange => NewGlobalRank - OldGlobalRank;
}
