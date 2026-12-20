public static class ArrayExtension
{
	public static bool IsNullOrEmpty<T>(this T[] array)
	{
		if (array != null)
		{
			return array.Length == 0;
		}
		return true;
	}

	public static bool IsNotNullAndEmpty<T>(this T[] array)
	{
		if (array != null)
		{
			return array.Length != 0;
		}
		return false;
	}
}
