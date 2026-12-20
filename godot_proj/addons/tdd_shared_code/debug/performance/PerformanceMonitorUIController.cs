using System.Collections.Generic;
using System.Text.Json;
using Godot;

public partial class PerformanceMonitorUIController : Node
{
	public static PerformanceMonitorUIController Instance;

	private static PerformanceMonitorSaveData _saveData;

	private bool _isRunning;

	private readonly HashSet<PerformanceMonitorType> _enabledMonitorTypes = new HashSet<PerformanceMonitorType>(16);

	private readonly Dictionary<PerformanceMonitorType, List<double>> _performanceValues = new Dictionary<PerformanceMonitorType, List<double>>();

	private readonly Dictionary<PerformanceMonitorType, float[]> _plotScratch = new Dictionary<PerformanceMonitorType, float[]>();

	private readonly Dictionary<PerformanceMonitorType, PerformanceMonitorBase> _customMonitors = new Dictionary<PerformanceMonitorType, PerformanceMonitorBase>(16);

	public bool ShowUi { get; set; } = true;

	public bool LimitSamples { get; private set; } = true;

	public int MaxSamples { get; private set; } = 600;

	public bool IsRunning => _isRunning;

	public static void Create(Node parent = null)
	{
		if (Instance.IsValid())
		{
			return;
		}
		LoadSaveData();
		if (!parent.IsValid())
		{
			parent = Game.RootNode;
		}
		Instance = new PerformanceMonitorUIController();
		Instance.Name = new StringName("PerformanceMonitorUIController");
		parent.AddChild(Instance, forceReadableName: false, InternalMode.Disabled);
		Instance.ProcessMode = ProcessModeEnum.Disabled;
		PerformanceAllocMonitor allocMonitor = new PerformanceAllocMonitor();
		allocMonitor.Add();
		Instance._customMonitors[allocMonitor.MonitorType] = allocMonitor;
		PerformanceGcTimingMonitor gcTimingMonitor = new PerformanceGcTimingMonitor();
		gcTimingMonitor.Add();
		Instance._customMonitors[gcTimingMonitor.MonitorType] = gcTimingMonitor;
		if (!_saveData.IsValid())
		{
			return;
		}
		Instance.LimitSamples = _saveData.DebugPerformanceMonitorLimitSamples;
		Instance.MaxSamples = _saveData.DebugPerformanceMonitorMaxSamples;
		foreach (PerformanceMonitorType monitor in _saveData.DebugPerformanceMonitorEnabledTypes)
		{
			Instance.EnableMonitor(monitor);
		}
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		foreach (PerformanceMonitorType monitor in _enabledMonitorTypes)
		{
			double value = GetMonitorValue(monitor);
			_performanceValues[monitor].Add(value);
		}
		if (ShowUi)
		{
			DrawGui();
		}
	}

	public void Start()
	{
		if (_isRunning)
		{
			return;
		}
		_isRunning = true;
		Instance.ProcessMode = ProcessModeEnum.Always;
		foreach (PerformanceMonitorType key in _performanceValues.Keys)
		{
			_performanceValues[key].Clear();
		}
	}

	public void Stop()
	{
		if (_isRunning)
		{
			_isRunning = false;
			Instance.ProcessMode = ProcessModeEnum.Disabled;
		}
	}

	public void SetLimitSamples(bool value)
	{
		LimitSamples = value;
		if (_saveData.IsValid())
		{
			_saveData.DebugPerformanceMonitorLimitSamples = LimitSamples;
			SaveSaveData();
		}
	}

	public void SetMaxSamples(int value)
	{
		MaxSamples = value;
		if (_saveData.IsValid())
		{
			_saveData.DebugPerformanceMonitorMaxSamples = MaxSamples;
			SaveSaveData();
		}
	}

	public void EnableMonitor(PerformanceMonitorType monitorType)
	{
		if (_enabledMonitorTypes.Add(monitorType) && !_performanceValues.ContainsKey(monitorType))
		{
			_performanceValues[monitorType] = new List<double>();
		}
		if (_saveData.IsValid() && !_saveData.DebugPerformanceMonitorEnabledTypes.Contains(monitorType))
		{
			_saveData.DebugPerformanceMonitorEnabledTypes.Add(monitorType);
			SaveSaveData();
		}
	}

	public void DisableMonitor(PerformanceMonitorType monitorType)
	{
		if (_enabledMonitorTypes.Remove(monitorType))
		{
			_performanceValues[monitorType].Clear();
		}
		if (_saveData.IsValid())
		{
			_saveData.DebugPerformanceMonitorEnabledTypes.Remove(monitorType);
			SaveSaveData();
		}
	}

	public bool IsMonitored(PerformanceMonitorType monitorType)
	{
		return _enabledMonitorTypes.Contains(monitorType);
	}

	public double GetMonitorValue(PerformanceMonitorType monitorType)
	{
		if ((int)monitorType < 1000)
		{
			return Performance.GetMonitor((Performance.Monitor)monitorType);
		}
		if (_customMonitors.TryGetValue(monitorType, out var customMonitor))
		{
			return Performance.GetCustomMonitor(customMonitor.MonitorName).AsDouble();
		}
		return 0.0;
	}

	private void DrawGui()
	{
	}

	public void WriteToFile(string filePath)
	{
		string json = JsonSerializer.Serialize(_performanceValues, PeformanceValuesSourceGenerationContext.Default.DictionaryPerformanceMonitorTypeListDouble);
		using FileAccess file = FileAccess.Open(filePath, FileAccess.ModeFlags.Write);
		file?.StoreString(json);
	}

	private static void LoadSaveData()
	{
		_saveData = ResourceLoader.Load<PerformanceMonitorSaveData>("user://peformance_monitor_save_data.tres", null, ResourceLoader.CacheMode.Reuse);
		if (!_saveData.IsValid())
		{
			_saveData = new PerformanceMonitorSaveData();
		}
	}

	private static void SaveSaveData()
	{
		if (_saveData.IsValid())
		{
			string filePath = "user://peformance_monitor_save_data.tres";
			ResourceSaver.Save(_saveData, filePath, ResourceSaver.SaverFlags.None);
		}
	}
}
