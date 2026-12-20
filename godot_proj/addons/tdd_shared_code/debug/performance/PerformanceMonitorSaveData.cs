using Godot;
using Godot.Collections;

[GlobalClass]
public partial class PerformanceMonitorSaveData : Resource
{
	[Export(PropertyHint.None, "")]
	public bool DebugPerformanceMonitorLimitSamples { get; set; } = true;

	[Export(PropertyHint.None, "")]
	public int DebugPerformanceMonitorMaxSamples { get; set; } = 600;

	[Export(PropertyHint.None, "")]
	public Array<PerformanceMonitorType> DebugPerformanceMonitorEnabledTypes { get; set; } = new Array<PerformanceMonitorType>();
}
