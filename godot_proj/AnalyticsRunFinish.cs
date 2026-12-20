using System;

public record struct AnalyticsRunFinish(int PlayerNum, Guid GameplayId, Guid RunId, int GameMode, float Duration);
