using Godot;

public static class FloatExtensions
{
	public static bool ApproximatelyEqual(this float a, float b, float epsilon = 1E-06f)
	{
		return Mathf.Abs(a - b) < epsilon;
	}
}
