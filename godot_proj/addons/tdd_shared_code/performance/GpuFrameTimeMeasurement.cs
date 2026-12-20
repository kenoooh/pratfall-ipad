#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Collections.Generic;
using Godot;

public partial class GpuFrameTimeMeasurement : Node
{
	public double WarmupSeconds = 2.0;

	public int SampleFrames = 90;

	public double TimeoutSeconds = 20.0;

	public Action<float> OnMeasured;

	private readonly List<double> _samples = new List<double>();

	private Rid _viewportRid;

	private double _time;

	public static GpuFrameTimeMeasurement Start(Viewport viewport, Action<float> onMeasured)
	{
		GpuFrameTimeMeasurement measurement = new GpuFrameTimeMeasurement
		{
			Name = new StringName("GpuFrameTimeMeasurement"),
			OnMeasured = onMeasured,
			ProcessMode = ProcessModeEnum.Always
		};
		viewport.AddChild(measurement, forceReadableName: false, InternalMode.Disabled);
		return measurement;
	}

	public override void _Ready()
	{
		base._Ready();
		_viewportRid = GetViewport().GetViewportRid();
		RenderingServer.ViewportSetMeasureRenderTime(_viewportRid, enable: true);
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		_time += delta;
		if (_time > TimeoutSeconds)
		{
			Finish(0f);
		}
		else if (!(_time < WarmupSeconds))
		{
			double gpuMs = RenderingServer.ViewportGetMeasuredRenderTimeGpu(_viewportRid);
			if (gpuMs > 0.0)
			{
				_samples.Add(gpuMs);
			}
			if (_samples.Count >= SampleFrames)
			{
				Finish((float)Median());
			}
		}
	}

	private double Median()
	{
		_samples.Sort();
		return _samples[_samples.Count / 2];
	}

	private void Finish(float gpuMs)
	{
		SetProcess(enable: false);
		QueueFree();
		try
		{
			OnMeasured?.Invoke(gpuMs);
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
	}
}
