public struct AchievementStatus
{
	public Achievement Achievement { get; init; }

	public bool IsUnlocked { get; init; }

	public override string ToString()
	{
		return $"{Achievement}, IsUnlocked: {IsUnlocked}";
	}
}
