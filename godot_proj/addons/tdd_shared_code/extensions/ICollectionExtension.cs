using System.Collections.Generic;

public static class ICollectionExtension
{
	public static bool IsNullOrEmpty<T>(this ICollection<T> collection)
	{
		if (collection != null)
		{
			return collection.Count == 0;
		}
		return true;
	}

	public static bool IsNotNullAndEmpty<T>(this ICollection<T> collection)
	{
		if (collection != null)
		{
			return collection.Count > 0;
		}
		return false;
	}
}
