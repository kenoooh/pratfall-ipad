using System;

public static class EosNativeLibrary
{
	public static bool Load()
	{
		return true;
	}

	public static nint GetFunction(string name)
	{
		return IntPtr.Zero;
	}
}
