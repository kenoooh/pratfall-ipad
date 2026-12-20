using Godot;

public abstract partial class PerformanceMonitorBase : RefCounted
{
	private static readonly StringName UpdateName = new StringName("UpdateMonitor");

	private StringName _monitorName;

	private bool _isAdded;

	public abstract PerformanceMonitorType MonitorType { get; }

	public abstract StringName MonitorName { get; }

	protected abstract double UpdateMonitor();

	public void Add()
	{
		if (!_isAdded)
		{
			_isAdded = true;
			if (_monitorName == null)
			{
				_monitorName = MonitorName;
			}
			Performance.AddCustomMonitor(_monitorName, new Callable(this, UpdateName), null, Performance.MonitorType.Quantity);
		}
	}

	public void Remove()
	{
		if (_isAdded)
		{
			_isAdded = false;
			Performance.RemoveCustomMonitor(_monitorName);
		}
	}
}
