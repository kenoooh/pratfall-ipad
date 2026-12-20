using System.Diagnostics;

public static class PerformanceHelper
{
	public static long GetMemoryUsage()
	{
		using Process p = Process.GetCurrentProcess();
		p.Refresh();
		return p.WorkingSet64;
	}
}
