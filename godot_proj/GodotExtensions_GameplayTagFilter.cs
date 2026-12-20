public static class GodotExtensions_GameplayTagFilter
{
	public static bool IsMatch(this GameplayTagFilter filter, GameplayTagContainer tags)
	{
		if (!filter.IsValid())
		{
			return true;
		}
		if (!tags.IsValid())
		{
			if (filter.HasAllTags.Count == 0)
			{
				return filter.HasAnyTags.Count == 0;
			}
			return false;
		}
		if (filter.HasAnyTags.Count > 0 && !tags.HasAnyTag(filter.HasAnyTags))
		{
			return false;
		}
		if (tags.HasAllTags(filter.HasAllTags))
		{
			return !tags.HasAnyTag(filter.HasNotTags);
		}
		return false;
	}

	public static bool IsMatch(this GameplayTagFilter filter, GameplayTagComponent tagComponent)
	{
		if (!filter.IsValid())
		{
			return true;
		}
		if (!tagComponent.IsValid())
		{
			if (filter.HasAllTags.Count == 0)
			{
				return filter.HasAnyTags.Count == 0;
			}
			return false;
		}
		return filter.IsMatch(tagComponent.Tags);
	}
}
