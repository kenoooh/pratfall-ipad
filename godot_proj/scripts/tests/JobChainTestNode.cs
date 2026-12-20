using Godot;

public partial class JobChainTestNode : Node
{
	private class Chain
	{
		public string Name;

		public int MaxPerFrame;

		public int Fires;

		public int FiresThisFrame;

		public ulong Frame;

		public bool Stopped;

		public bool Fire()
		{
			ulong frame = Engine.GetProcessFrames();
			if (frame != Frame)
			{
				Frame = frame;
				FiresThisFrame = 0;
			}
			Fires++;
			FiresThisFrame++;
			if (FiresThisFrame <= MaxPerFrame)
			{
				return true;
			}
			Stopped = true;
			return false;
		}
	}

	private const double WaitSeconds = 0.1;

	private const double HitchAtSeconds = 1.0;

	private const int HitchMs = 500;

	private const double DurationSeconds = 4.0;

	private double _time;

	private int _frames;

	private bool _hitchDone;

	private bool _failed;

	private Chain _waitChain;

	private Chain _frameChain;

	public override void _Ready()
	{
		_waitChain = new Chain
		{
			Name = "WaitJob 0.1 s",
			MaxPerFrame = 1
		};
		_frameChain = new Chain
		{
			Name = "WaitFrameJob 0 frames",
			MaxPerFrame = 1
		};
		ScheduleWait();
		ScheduleFrame();
	}

	public override void _Process(double delta)
	{
		if (_failed)
		{
			return;
		}
		_time += delta;
		_frames++;
		if (!_hitchDone && _time >= 1.0)
		{
			_hitchDone = true;
			Log.Always($"[jobtest] long frame of {500} ms", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\tests\\JobChainTestNode.cs", 80);
			OS.DelayMsec(500);
		}
		if (_waitChain.Stopped || _frameChain.Stopped)
		{
			Fail((_waitChain.Stopped ? _waitChain.Name : _frameChain.Name) + " completed more than once in one frame");
		}
		else if (!(_time < 4.0))
		{
			double frameSeconds = _time / (double)_frames;
			int expectedMin = (int)(3.5 / (0.1 + 2.0 * frameSeconds)) - 2;
			int expectedMax = 45;
			int fps = (int)(1.0 / frameSeconds);
			if (_waitChain.Fires < expectedMin || _waitChain.Fires > expectedMax)
			{
				Fail($"{_waitChain.Name} fired {_waitChain.Fires} times in {4.0} s (expected {expectedMin}-{expectedMax} at {fps} fps)");
			}
			else
			{
				Log.Always($"[jobtest] PASS: {_waitChain.Name} fired {_waitChain.Fires} times (expected {expectedMin}-{expectedMax} at {fps} fps), {_frameChain.Name} {_frameChain.Fires} times, at most once per frame", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\tests\\JobChainTestNode.cs", 105);
				TestRunner.Instance.EndTest(TestResult.Passed);
				SetProcess(enable: false);
			}
		}
	}

	private void ScheduleWait()
	{
		WaitJob.Create(delegate
		{
			if (_waitChain.Fire())
			{
				ScheduleWait();
			}
		}, 0.1);
	}

	private void ScheduleFrame()
	{
		WaitFrameJob.Create(delegate
		{
			if (_frameChain.Fire())
			{
				ScheduleFrame();
			}
		}, 0uL);
	}

	private void Fail(string message)
	{
		_failed = true;
		Log.Always("[jobtest] FAIL: " + message, Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\tests\\JobChainTestNode.cs", 134);
		TestRunner.Instance.EndTest(TestResult.Failed);
	}
}
