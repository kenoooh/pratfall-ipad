using Godot;

public static class DoubleExtensions
{
	public static bool ApproximatelyEqual(this double a, double b, double epsilon = 9.999999974752427E-07)
	{
		return Mathf.Abs(a - b) < epsilon;
	}
}
