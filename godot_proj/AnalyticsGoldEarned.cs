using System;

public record struct AnalyticsGoldEarned(int PlayerNum, Guid GameplayId, Guid RunId, int GameMode, int MaxDepth, int Difficulty, float Duration, int GoldCollected, int GoldTreasure, int TotalGold);
