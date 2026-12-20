using System;

public record struct AnalyticsPlayerNumData(int PlayerNum, Guid GameplayId, Guid RunId, int ModCount);
