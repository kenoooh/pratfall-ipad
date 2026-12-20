using Godot;

public sealed class RangeValueSetter
{
	private double _lastValue;

	private bool _hasValue;

	public bool Set(Range range, double value)
	{
		if (_hasValue && value == _lastValue)
		{
			return false;
		}
		_hasValue = true;
		_lastValue = value;
		range.Value = value;
		return true;
	}

	public void Reset()
	{
		_hasValue = false;
	}
}
