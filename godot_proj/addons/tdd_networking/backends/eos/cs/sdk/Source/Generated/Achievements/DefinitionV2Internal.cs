namespace Epic.OnlineServices.Achievements;

internal struct DefinitionV2Internal : IGettable<DefinitionV2>
{
	private int m_ApiVersion;

	private nint m_AchievementId;

	private nint m_UnlockedDisplayName;

	private nint m_UnlockedDescription;

	private nint m_LockedDisplayName;

	private nint m_LockedDescription;

	private nint m_FlavorText;

	private nint m_UnlockedIconURL;

	private nint m_LockedIconURL;

	private int m_IsHidden;

	private uint m_StatThresholdsCount;

	private nint m_StatThresholds;

	public void Get(out DefinitionV2 other)
	{
		other = default(DefinitionV2);
		Helper.Get(m_AchievementId, out Utf8String AchievementIdPublic);
		other.AchievementId = AchievementIdPublic;
		Helper.Get(m_UnlockedDisplayName, out Utf8String UnlockedDisplayNamePublic);
		other.UnlockedDisplayName = UnlockedDisplayNamePublic;
		Helper.Get(m_UnlockedDescription, out Utf8String UnlockedDescriptionPublic);
		other.UnlockedDescription = UnlockedDescriptionPublic;
		Helper.Get(m_LockedDisplayName, out Utf8String LockedDisplayNamePublic);
		other.LockedDisplayName = LockedDisplayNamePublic;
		Helper.Get(m_LockedDescription, out Utf8String LockedDescriptionPublic);
		other.LockedDescription = LockedDescriptionPublic;
		Helper.Get(m_FlavorText, out Utf8String FlavorTextPublic);
		other.FlavorText = FlavorTextPublic;
		Helper.Get(m_UnlockedIconURL, out Utf8String UnlockedIconURLPublic);
		other.UnlockedIconURL = UnlockedIconURLPublic;
		Helper.Get(m_LockedIconURL, out Utf8String LockedIconURLPublic);
		other.LockedIconURL = LockedIconURLPublic;
		Helper.Get(m_IsHidden, out bool IsHiddenPublic);
		other.IsHidden = IsHiddenPublic;
		Helper.Get<StatThresholdsInternal, StatThresholds>(m_StatThresholds, out var StatThresholdsPublic, m_StatThresholdsCount, isArrayItemAllocated: false);
		other.StatThresholds = StatThresholdsPublic;
	}
}
