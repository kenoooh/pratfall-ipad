using System;

public record struct AnalyticsDepthData(int MaxDepth, int PlayerNum, Guid GameplayId, Guid RunId, int GameMode);
