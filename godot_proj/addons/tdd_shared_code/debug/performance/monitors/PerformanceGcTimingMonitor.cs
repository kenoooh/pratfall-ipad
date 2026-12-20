using Godot;

public partial class PerformanceGcTimingMonitor : PerformanceMonitorBase
{
	private static readonly StringName CachedMonitorName = new StringName("QuadHead/GcTiming");

	private GcTimingListener _gcListener;

	private double _cgTime;

	public override PerformanceMonitorType MonitorType => PerformanceMonitorType.QuadHeadGcTiming;

	public override StringName MonitorName => CachedMonitorName;

	protected override double UpdateMonitor()
	{
		SetupListener();
		double cgTime = _cgTime;
		_cgTime = 0.0;
		return cgTime;
	}

	private void SetupListener()
	{
		if (_gcListener == null)
		{
			_gcListener = new GcTimingListener();
			_gcListener.OnGcTiming += delegate(GcTimingListener.GcTiming t)
			{
				_cgTime += t.DurationSeconds * 1000000.0;
			};
		}
	}
}
