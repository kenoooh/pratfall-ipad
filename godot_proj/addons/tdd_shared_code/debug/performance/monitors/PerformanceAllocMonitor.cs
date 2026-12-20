using System;
using Godot;

public partial class PerformanceAllocMonitor : PerformanceMonitorBase
{
	private static readonly StringName CachedMonitorName = new StringName("QuadHead/TotalAllocatedBytes");

	public override PerformanceMonitorType MonitorType => PerformanceMonitorType.QuadHeadTotalAllocatedBytes;

	public override StringName MonitorName => CachedMonitorName;

	protected override double UpdateMonitor()
	{
		return GC.GetTotalAllocatedBytes();
	}
}
