using System;

public record struct AnalyticsUnlock(string UnlockId, int PlayerNum, Guid GameplayId, Guid RunId, int GameMode);
