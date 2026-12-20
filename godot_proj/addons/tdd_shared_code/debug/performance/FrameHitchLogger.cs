using System;
using System.Runtime;
using Godot;

public partial class FrameHitchLogger : Node
{
	public const string EnableFlag = "--qh-hitch-log";

	private const double MinHitchMs = 25.0;

	private const double HitchAverageFactor = 2.5;

	private const int WarmupFrames = 120;

	private const double AverageSmoothing = 0.05;

	private const double HintTimeShare = 0.3;

	private const double HintPhysicsShare = 0.5;

	private const double HintSpawnedNodes = 50.0;

	private const double SummaryIntervalMs = 10000.0;

	private long _peakMemoryBytes;

	private long _peakManagedBytes;

	private Rid _viewportRid;

	private bool _hasBaseline;

	private ulong _lastTimestamp;

	private double _averageMs;

	private int _frameCount;

	private int _hitchCount;

	private double _pipelinesCanvas;

	private double _pipelinesMesh;

	private double _pipelinesSurface;

	private double _pipelinesDraw;

	private double _pipelinesSpecialization;

	private double _nodeCount;

	private double _summaryElapsedMs;

	private int _summaryFrames;

	private double _summaryFrameMs;

	private double _summaryMaxFrameMs;

	private double _summaryRenderCpuMs;

	private double _summaryRenderGpuMs;

	private double _summaryMaxRenderGpuMs;

	private int _gcGen0;

	private int _gcGen1;

	private int _gcGen2;

	private TimeSpan _gcPause;

	private TimeSpan _jitTime;

	private long _jitMethods;

	public static bool IsEnabled()
	{
		return false;
	}

	public override void _Ready()
	{
		base._Ready();
		base.ProcessMode = ProcessModeEnum.Always;
		_viewportRid = GetViewport().GetViewportRid();
		RenderingServer.ViewportSetMeasureRenderTime(_viewportRid, enable: true);
		Log.Always($"Frame hitch logger enabled (gc: server {GCSettings.IsServerGC}, latency {GCSettings.LatencyMode}, concurrent setting {AppContext.GetData("System.GC.Concurrent") ?? "default"})", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\debug\\performance\\FrameHitchLogger.cs", 100);
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		ulong timestamp = Time.GetTicksUsec();
		double frameMs = (double)(timestamp - _lastTimestamp) / 1000.0;
		_lastTimestamp = timestamp;
		double pipelinesCanvas = Performance.GetMonitor(Performance.Monitor.PipelineCompilationsCanvas);
		double pipelinesMesh = Performance.GetMonitor(Performance.Monitor.PipelineCompilationsMesh);
		double pipelinesSurface = Performance.GetMonitor(Performance.Monitor.PipelineCompilationsSurface);
		double pipelinesDraw = Performance.GetMonitor(Performance.Monitor.PipelineCompilationsDraw);
		double pipelinesSpecialization = Performance.GetMonitor(Performance.Monitor.PipelineCompilationsSpecialization);
		double nodeCount = Performance.GetMonitor(Performance.Monitor.ObjectNodeCount);
		int gcGen0Delta = 0;
		int gcGen1Delta = 0;
		int gcGen2Delta = 0;
		double gcPauseMs = 0.0;
		double jitMs = 0.0;
		long jitMethodsDelta = 0L;
		int gcGen0 = GC.CollectionCount(0);
		int gcGen1 = GC.CollectionCount(1);
		int gcGen2 = GC.CollectionCount(2);
		TimeSpan gcPause = GC.GetTotalPauseDuration();
		TimeSpan jitTime = JitInfo.GetCompilationTime(currentThread: true);
		long jitMethods = JitInfo.GetCompiledMethodCount(currentThread: true);
		gcGen0Delta = gcGen0 - _gcGen0;
		gcGen1Delta = gcGen1 - _gcGen1;
		gcGen2Delta = gcGen2 - _gcGen2;
		gcPauseMs = (gcPause - _gcPause).TotalMilliseconds;
		jitMs = (jitTime - _jitTime).TotalMilliseconds;
		jitMethodsDelta = jitMethods - _jitMethods;
		_gcGen0 = gcGen0;
		_gcGen1 = gcGen1;
		_gcGen2 = gcGen2;
		_gcPause = gcPause;
		_jitTime = jitTime;
		_jitMethods = jitMethods;
		if (_hasBaseline)
		{
			_frameCount++;
			if (_frameCount > 120 && frameMs > 25.0 && frameMs > _averageMs * 2.5)
			{
				LogHitch(frameMs, pipelinesCanvas - _pipelinesCanvas, pipelinesMesh - _pipelinesMesh, pipelinesSurface - _pipelinesSurface, pipelinesDraw - _pipelinesDraw, pipelinesSpecialization - _pipelinesSpecialization, nodeCount - _nodeCount, gcGen0Delta, gcGen1Delta, gcGen2Delta, gcPauseMs, jitMs, jitMethodsDelta);
			}
			else
			{
				_averageMs = ((_frameCount == 1) ? frameMs : Mathf.Lerp(_averageMs, frameMs, 0.05));
				AddToSummary(frameMs);
			}
		}
		_hasBaseline = true;
		_pipelinesCanvas = pipelinesCanvas;
		_pipelinesMesh = pipelinesMesh;
		_pipelinesSurface = pipelinesSurface;
		_pipelinesDraw = pipelinesDraw;
		_pipelinesSpecialization = pipelinesSpecialization;
		_nodeCount = nodeCount;
	}

	private string DescribeMemory()
	{
		long memory = PerformanceHelper.GetMemoryUsage();
		long managed = GC.GetTotalMemory(forceFullCollection: false);
		_peakMemoryBytes = Math.Max(_peakMemoryBytes, memory);
		_peakManagedBytes = Math.Max(_peakManagedBytes, managed);
		return $" | memory {memory / 1048576} MB (peak {_peakMemoryBytes / 1048576} MB) managed {managed / 1048576} MB (peak {_peakManagedBytes / 1048576} MB)";
	}

	private void AddToSummary(double frameMs)
	{
		double renderGpuMs = RenderingServer.ViewportGetMeasuredRenderTimeGpu(_viewportRid);
		_summaryFrames++;
		_summaryFrameMs += frameMs;
		_summaryMaxFrameMs = Mathf.Max(_summaryMaxFrameMs, frameMs);
		_summaryRenderCpuMs += RenderingServer.ViewportGetMeasuredRenderTimeCpu(_viewportRid);
		_summaryRenderGpuMs += renderGpuMs;
		_summaryMaxRenderGpuMs = Mathf.Max(_summaryMaxRenderGpuMs, renderGpuMs);
		_summaryElapsedMs += frameMs;
		if (!(_summaryElapsedMs < 10000.0))
		{
			double n = _summaryFrames;
			Log.Always($"Frame summary ({_summaryFrames} frames): avg {_summaryFrameMs / n:F1}ms max {_summaryMaxFrameMs:F1}ms | render cpu {_summaryRenderCpuMs / n:F1}ms gpu {_summaryRenderGpuMs / n:F1}ms (max {_summaryMaxRenderGpuMs:F1}ms) | fps {Engine.GetFramesPerSecond():F0} nodes {Performance.GetMonitor(Performance.Monitor.ObjectNodeCount):F0} draw calls {Performance.GetMonitor(Performance.Monitor.RenderTotalDrawCallsInFrame):F0} primitives {Performance.GetMonitor(Performance.Monitor.RenderTotalPrimitivesInFrame):F0}" + DescribeMemory(), Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\debug\\performance\\FrameHitchLogger.cs", 234);
			_summaryElapsedMs = 0.0;
			_summaryFrames = 0;
			_summaryFrameMs = 0.0;
			_summaryMaxFrameMs = 0.0;
			_summaryRenderCpuMs = 0.0;
			_summaryRenderGpuMs = 0.0;
			_summaryMaxRenderGpuMs = 0.0;
		}
	}

	private void LogHitch(double frameMs, double pipelinesCanvas, double pipelinesMesh, double pipelinesSurface, double pipelinesDraw, double pipelinesSpecialization, double spawnedNodes, int gcGen0, int gcGen1, int gcGen2, double gcPauseMs, double jitMs, long jitMethods)
	{
		if (DisplayServer.WindowIsFocused())
		{
			_hitchCount++;
			double processMs = Performance.GetMonitor(Performance.Monitor.TimeProcess) * 1000.0;
			double physicsMs = Performance.GetMonitor(Performance.Monitor.TimePhysicsProcess) * 1000.0;
			double renderCpuMs = RenderingServer.ViewportGetMeasuredRenderTimeCpu(_viewportRid);
			double renderGpuMs = RenderingServer.ViewportGetMeasuredRenderTimeGpu(_viewportRid);
			string hint = GetHint(frameMs, pipelinesSurface + pipelinesDraw, spawnedNodes, gcPauseMs, jitMs, physicsMs);
			bool isLoading = false;
			isLoading = GcManager.Instance.IsValid() && GcManager.Instance.IsBlocked;
			string message = $"#{_hitchCount} frame {Engine.GetFramesDrawn()}: {frameMs:F1}ms (avg {_averageMs:F1}ms) hint: {hint}{(isLoading ? " (loading)" : "")} | process {processMs:F1}ms physics {physicsMs:F1}ms render cpu {renderCpuMs:F1}ms gpu {renderGpuMs:F1}ms | pipelines draw +{pipelinesDraw:F0} surface +{pipelinesSurface:F0} mesh +{pipelinesMesh:F0} canvas +{pipelinesCanvas:F0} specialization +{pipelinesSpecialization:F0}";
			message += $" | gc pause {gcPauseMs:F1}ms gen0 +{gcGen0} gen1 +{gcGen1} gen2 +{gcGen2} | jit {jitMs:F1}ms +{jitMethods} methods";
			if (gcGen2 > 0)
			{
				GCMemoryInfo info = GC.GetGCMemoryInfo(GCKind.Any);
				ReadOnlySpan<TimeSpan> pauses = info.PauseDurations;
				message += $" | last gc gen{info.Generation} concurrent {info.Concurrent} compacted {info.Compacted} pauses {pauses[0].TotalMilliseconds:F1}/{pauses[1].TotalMilliseconds:F1}ms heap {info.HeapSizeBytes / 1048576} MB promoted {info.PromotedBytes / 1048576} MB (gc #{info.Index}, last background #{GC.GetGCMemoryInfo(GCKind.Background).Index}, last full blocking #{GC.GetGCMemoryInfo(GCKind.FullBlocking).Index})";
			}
			message += $" | nodes {((spawnedNodes > 0.0) ? "+" : "")}{spawnedNodes:F0}";
			Log.Always(message, Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\debug\\performance\\FrameHitchLogger.cs", 301);
		}
	}

	private static string GetHint(double frameMs, double blockingPipelines, double spawnedNodes, double gcPauseMs, double jitMs, double physicsMs)
	{
		if (gcPauseMs >= frameMs * 0.3)
		{
			return "gc";
		}
		if (jitMs >= frameMs * 0.3)
		{
			return "jit";
		}
		if (blockingPipelines > 0.0)
		{
			return "pipeline";
		}
		if (spawnedNodes >= 50.0)
		{
			return "spawn";
		}
		if (physicsMs >= frameMs * 0.5)
		{
			return "physics";
		}
		return "unknown";
	}
}
