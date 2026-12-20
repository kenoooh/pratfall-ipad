using Godot;

public partial class HelloTestNode : Node3D
{
	private double _passedTime;

	public override void _Ready()
	{
		base._Ready();
		TestRunner.Instance.StartPerformanceCapture();
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		if (_passedTime == 0.0)
		{
			TestRunner.Instance.CaptureScreenshot("Test");
		}
		_passedTime += delta;
		if (_passedTime > 4.0)
		{
			TestRunner.Instance.EndPerformanceCapture();
			TestRunner.Instance.EndTest(TestResult.Passed);
		}
	}
}
