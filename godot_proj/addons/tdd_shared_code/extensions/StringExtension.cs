public static class StringExtension
{
	public static bool IsNullOrEmpty(this string value)
	{
		return string.IsNullOrEmpty(value);
	}

	public static bool IsNotNullOrEmpty(this string value)
	{
		if (value != null)
		{
			return value.Length > 0;
		}
		return false;
	}
}
