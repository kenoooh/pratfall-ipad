public static class GameplayTagExtensions
{
	public static void AddGameplayTag(this IEntity entity, GameplayTag tag)
	{
		entity?.GameplayTagComponent.AddTag(tag);
	}

	public static void RemoveGameplayTag(this IEntity entity, GameplayTag tag)
	{
		entity?.GameplayTagComponent.RemoveTag(tag);
	}

	public static bool HasGameplayTag(this IEntity entity, GameplayTag tag)
	{
		return entity?.GameplayTagComponent.HasTag(tag) ?? false;
	}

	public static void AddTag(this GameplayTagContainer container, GameplayTag tag)
	{
		if (container.IsValid())
		{
			container.InternalAddTag(tag);
		}
	}

	public static void RemoveTag(this GameplayTagContainer container, GameplayTag tag)
	{
		if (container.IsValid())
		{
			container.InternalRemoveTag(tag);
		}
	}

	public static bool HasTag(this GameplayTagContainer container, GameplayTag tag)
	{
		if (container.IsValid())
		{
			return container.InternalHasTag(tag);
		}
		return false;
	}

	public static void AddTag(this GameplayTagComponent component, GameplayTag tag)
	{
		if (component.IsValid())
		{
			component.Tags.AddTag(tag);
		}
	}

	public static void RemoveTag(this GameplayTagComponent component, GameplayTag tag)
	{
		if (component.IsValid())
		{
			component.Tags.RemoveTag(tag);
		}
	}

	public static bool HasTag(this GameplayTagComponent component, GameplayTag tag)
	{
		if (component.IsValid())
		{
			return component.Tags.HasTag(tag);
		}
		return false;
	}
}
