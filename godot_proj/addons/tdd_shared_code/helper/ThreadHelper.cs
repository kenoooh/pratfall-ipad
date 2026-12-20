using System;

public static class ThreadHelper
{
	public static int MainThreadId { get; private set; }

	public static void InitFromMainThread()
	{
		MainThreadId = Environment.CurrentManagedThreadId;
	}

	public static bool IsMainThread()
	{
		return Environment.CurrentManagedThreadId == MainThreadId;
	}
}
