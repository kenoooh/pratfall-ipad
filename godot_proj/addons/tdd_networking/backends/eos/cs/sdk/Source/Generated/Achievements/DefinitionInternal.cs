namespace Epic.OnlineServices.Achievements;

internal struct DefinitionInternal : IGettable<Definition>
{
	private int m_ApiVersion;

	private nint m_AchievementId;

	private nint m_DisplayName;

	private nint m_Description;

	private nint m_LockedDisplayName;

	private nint m_LockedDescription;

	private nint m_HiddenDescription;

	private nint m_CompletionDescription;

	private nint m_UnlockedIconId;

	private nint m_LockedIconId;

	private int m_IsHidden;

	private int m_StatThresholdsCount;

	private nint m_StatThresholds;

	public void Get(out Definition other)
	{
		other = default(Definition);
		Helper.Get(m_AchievementId, out Utf8String AchievementIdPublic);
		other.AchievementId = AchievementIdPublic;
		Helper.Get(m_DisplayName, out Utf8String DisplayNamePublic);
		other.DisplayName = DisplayNamePublic;
		Helper.Get(m_Description, out Utf8String DescriptionPublic);
		other.Description = DescriptionPublic;
		Helper.Get(m_LockedDisplayName, out Utf8String LockedDisplayNamePublic);
		other.LockedDisplayName = LockedDisplayNamePublic;
		Helper.Get(m_LockedDescription, out Utf8String LockedDescriptionPublic);
		other.LockedDescription = LockedDescriptionPublic;
		Helper.Get(m_HiddenDescription, out Utf8String HiddenDescriptionPublic);
		other.HiddenDescription = HiddenDescriptionPublic;
		Helper.Get(m_CompletionDescription, out Utf8String CompletionDescriptionPublic);
		other.CompletionDescription = CompletionDescriptionPublic;
		Helper.Get(m_UnlockedIconId, out Utf8String UnlockedIconIdPublic);
		other.UnlockedIconId = UnlockedIconIdPublic;
		Helper.Get(m_LockedIconId, out Utf8String LockedIconIdPublic);
		other.LockedIconId = LockedIconIdPublic;
		Helper.Get(m_IsHidden, out bool IsHiddenPublic);
		other.IsHidden = IsHiddenPublic;
		Helper.Get<StatThresholdsInternal, StatThresholds>(m_StatThresholds, out var StatThresholdsPublic, m_StatThresholdsCount, isArrayItemAllocated: false);
		other.StatThresholds = StatThresholdsPublic;
	}
}
