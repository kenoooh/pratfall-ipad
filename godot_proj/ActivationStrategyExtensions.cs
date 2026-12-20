using System;

public static class ActivationStrategyExtensions
{
	public static ActivationStrategy Instantiate(this ActivationStrategy strategy, IEntity entity, IComponent component, Action<IEntity, ActivationStrategy> onActivate)
	{
		if (strategy == null)
		{
			return null;
		}
		ActivationStrategy obj = (ActivationStrategy)strategy.Duplicate();
		obj.OnActivate = onActivate;
		obj.Setup(entity, component);
		return obj;
	}

	public static void CleanupIfNotNull(this ActivationStrategy strategy)
	{
		if (strategy.IsValid())
		{
			strategy.Cleanup();
		}
	}
}
