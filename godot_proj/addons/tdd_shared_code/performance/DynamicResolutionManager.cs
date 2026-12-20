using System;
using Godot;

[GlobalClass]
public partial class DynamicResolutionManager : Node
{
	public static DynamicResolutionManager Instance;

	[Export(PropertyHint.None, "")]
	public double TargetFrameMs = 16.6;

	[Export(PropertyHint.None, "")]
	public double Headroom = 0.9;

	[Export(PropertyHint.None, "")]
	public double RiseThreshold = 0.95;

	[Export(PropertyHint.None, "")]
	public double MinScale = 0.6;

	[Export(PropertyHint.None, "")]
	public double ScaleStep = 0.05;

	[Export(PropertyHint.None, "")]
	public double SampleInterval = 0.25;

	[Export(PropertyHint.None, "")]
	public double DownCooldown = 0.5;

	[Export(PropertyHint.None, "")]
	public double UpCooldown = 2.0;

	[Export(PropertyHint.None, "")]
	public int SettleFrames = 4;

	[Export(PropertyHint.None, "")]
	public int DownSamples = 1;

	[Export(PropertyHint.None, "")]
	public double MultiStepDropFactor;

	[Export(PropertyHint.None, "")]
	public double OutlierFactor;

	[Export(PropertyHint.None, "")]
	public bool SkipPipelineCompileFrames;

	[Export(PropertyHint.None, "")]
	public Viewport.Scaling3DModeEnum UpscaleMode = Viewport.Scaling3DModeEnum.Fsr;

	private bool _isEnabled;

	private Viewport _viewport;

	private Rid _viewportRid;

	private Viewport.Scaling3DModeEnum _defaultScalingMode;

	private Viewport.Scaling3DModeEnum _upscaleMode;

	private double _maxScale = 1.0;

	private double _currentScale = 1.0;

	private double _averageGpuMs;

	private ulong _lastTicksUsec;

	private double _sampleTimer;

	private double _timeSinceChange;

	private double _gpuMsSum;

	private int _gpuMsCount;

	private double _outlierMsSum;

	private int _outlierCount;

	private int _settleFramesLeft;

	private int _overBudgetSamples;

	private bool _isPaused;

	private double _pipelineCompilations;

	private int _compileSkipFramesLeft;

	private const int ChangeCostFrames = 3;

	private readonly double[] _changeFrameMs = new double[3];

	private int _changeFramesLogged = 3;

	private string _changeText;

	public int ChangeCount { get; private set; }

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
	}

	public override void _Ready()
	{
		base._Ready();
		SetProcessMode(ProcessModeEnum.Always);
		SetProcess(enable: false);
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		if (!_viewport.IsValid())
		{
			Disable();
			return;
		}
		ulong ticksUsec = Time.GetTicksUsec();
		double realDelta = (double)(ticksUsec - _lastTicksUsec) / 1000000.0;
		_lastTicksUsec = ticksUsec;
		_timeSinceChange += realDelta;
		if (_changeFramesLogged < 3)
		{
			_changeFrameMs[_changeFramesLogged++] = realDelta * 1000.0;
			if (_changeFramesLogged == 3)
			{
				_ = $"Dynamic resolution {_changeText}, next frames {_changeFrameMs[0]:F1} / {_changeFrameMs[1]:F1} / {_changeFrameMs[2]:F1} ms";
			}
		}
		if (_settleFramesLeft > 0)
		{
			_settleFramesLeft--;
		}
		else
		{
			if (_isPaused)
			{
				return;
			}
			if (SkipPipelineCompileFrames)
			{
				double compilations = GetPipelineCompilations();
				if (compilations != _pipelineCompilations)
				{
					_pipelineCompilations = compilations;
					_compileSkipFramesLeft = SettleFrames + 1;
				}
				if (_compileSkipFramesLeft > 0)
				{
					_compileSkipFramesLeft--;
					return;
				}
			}
			_sampleTimer += realDelta;
			double gpuMs = RenderingServer.ViewportGetMeasuredRenderTimeGpu(_viewportRid);
			if (gpuMs > 0.0)
			{
				if (OutlierFactor <= 0.0 || gpuMs <= TargetFrameMs * OutlierFactor)
				{
					_gpuMsSum += gpuMs;
					_gpuMsCount++;
				}
				else
				{
					_outlierMsSum += gpuMs;
					_outlierCount++;
				}
			}
			if (!(_sampleTimer < SampleInterval) && _gpuMsCount + _outlierCount != 0)
			{
				_averageGpuMs = ((_outlierCount > _gpuMsCount) ? ((_gpuMsSum + _outlierMsSum) / (double)(_gpuMsCount + _outlierCount)) : (_gpuMsSum / (double)_gpuMsCount));
				ResetSamples();
				double newScale = GetNewScale();
				if (newScale != _currentScale)
				{
					ApplyScale(newScale);
				}
			}
		}
	}

	private double GetNewScale()
	{
		double budgetMs = TargetFrameMs * Headroom;
		double minScale = Mathf.Min(MinScale, _maxScale);
		if (_averageGpuMs > budgetMs)
		{
			_overBudgetSamples++;
			if (_overBudgetSamples < DownSamples)
			{
				return _currentScale;
			}
			if (_timeSinceChange < DownCooldown || _currentScale <= minScale)
			{
				return _currentScale;
			}
			double nextLowerStep = SnapDown(_currentScale - 0.0001);
			if (MultiStepDropFactor > 0.0 && _averageGpuMs <= budgetMs * MultiStepDropFactor)
			{
				return Mathf.Clamp(nextLowerStep, minScale, _maxScale);
			}
			double desiredScale = _currentScale * Mathf.Sqrt(budgetMs / _averageGpuMs);
			return Mathf.Clamp(Mathf.Min(SnapDown(desiredScale), nextLowerStep), minScale, _maxScale);
		}
		_overBudgetSamples = 0;
		if (_timeSinceChange < UpCooldown || _currentScale >= _maxScale)
		{
			return _currentScale;
		}
		double nextHigherStep = Mathf.Min(SnapDown(_currentScale + 0.0001) + ScaleStep, _maxScale);
		double ratio = nextHigherStep / _currentScale;
		if (!(_averageGpuMs * ratio * ratio <= budgetMs * RiseThreshold))
		{
			return _currentScale;
		}
		return nextHigherStep;
	}

	private static double GetPipelineCompilations()
	{
		return Performance.GetMonitor(Performance.Monitor.PipelineCompilationsCanvas) + Performance.GetMonitor(Performance.Monitor.PipelineCompilationsMesh) + Performance.GetMonitor(Performance.Monitor.PipelineCompilationsSurface) + Performance.GetMonitor(Performance.Monitor.PipelineCompilationsDraw) + Performance.GetMonitor(Performance.Monitor.PipelineCompilationsSpecialization);
	}

	private double SnapDown(double scale)
	{
		if (ScaleStep <= 0.0)
		{
			return scale;
		}
		return Math.Round(Math.Floor(scale / ScaleStep + 0.0001) * ScaleStep, 4);
	}

	private void ApplyScale(double scale)
	{
		_changeText = $"{_currentScale:F2} -> {scale:F2} (gpu {_averageGpuMs:F1} ms)";
		ChangeCount++;
		_changeFramesLogged = 0;
		_overBudgetSamples = 0;
		_currentScale = scale;
		_timeSinceChange = 0.0;
		_settleFramesLeft = SettleFrames;
		ResetSamples();
		_viewport.Scaling3DMode = ((scale < 0.9999) ? _upscaleMode : _defaultScalingMode);
		_viewport.Scaling3DScale = (float)scale;
	}

	private void ResetSamples()
	{
		_sampleTimer = 0.0;
		_gpuMsSum = 0.0;
		_gpuMsCount = 0;
		_outlierMsSum = 0.0;
		_outlierCount = 0;
	}

	private Viewport.Scaling3DModeEnum ResolveUpscaleMode()
	{
		if ((UpscaleMode == Viewport.Scaling3DModeEnum.Fsr || UpscaleMode == Viewport.Scaling3DModeEnum.Fsr2) && GodotHelper.GetRenderer() != GodotRenderer.ForwardPlus)
		{
			return Viewport.Scaling3DModeEnum.Bilinear;
		}
		return UpscaleMode;
	}

	public double GetCurrentScale()
	{
		return _currentScale;
	}

	public double GetMaxScale()
	{
		return _maxScale;
	}

	public double GetAverageGpuMs()
	{
		return _averageGpuMs;
	}

	public bool IsEnabled()
	{
		return _isEnabled;
	}

	public bool Enable(double maxScale, Viewport viewport = null)
	{
		Viewport target = (viewport.IsValid() ? viewport : GetViewport());
		if (!target.IsValid())
		{
			return false;
		}
		if (_isEnabled)
		{
			if (target == _viewport)
			{
				SetMaxScale(maxScale);
				return true;
			}
			Disable();
		}
		_viewport = target;
		_viewportRid = _viewport.GetViewportRid();
		_defaultScalingMode = _viewport.Scaling3DMode;
		_upscaleMode = ResolveUpscaleMode();
		_maxScale = maxScale;
		_averageGpuMs = 0.0;
		_lastTicksUsec = Time.GetTicksUsec();
		_isEnabled = true;
		RenderingServer.ViewportSetMeasureRenderTime(_viewportRid, enable: true);
		ApplyScale(_maxScale);
		SetProcess(enable: true);
		return true;
	}

	public void SetPaused(bool paused)
	{
		if (_isPaused == paused)
		{
			return;
		}
		_isPaused = paused;
		if (!_isEnabled)
		{
			return;
		}
		if (paused)
		{
			if (_currentScale != _maxScale)
			{
				ApplyScale(_maxScale);
			}
		}
		else
		{
			_settleFramesLeft = SettleFrames;
			_overBudgetSamples = 0;
			ResetSamples();
		}
	}

	public void SetMaxScale(double maxScale)
	{
		_maxScale = maxScale;
		if (_isEnabled)
		{
			ApplyScale(_maxScale);
		}
	}

	public bool Disable()
	{
		if (!_isEnabled)
		{
			return false;
		}
		if (_viewport.IsValid())
		{
			_viewport.Scaling3DMode = _defaultScalingMode;
			_viewport.Scaling3DScale = (float)_maxScale;
		}
		_isEnabled = false;
		_viewport = null;
		_viewportRid = default(Rid);
		_currentScale = _maxScale;
		_averageGpuMs = 0.0;
		ResetSamples();
		SetProcess(enable: false);
		return true;
	}
}
