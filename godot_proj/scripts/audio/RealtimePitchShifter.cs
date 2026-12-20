using System;

public class RealtimePitchShifter
{
	private const float FloatTolerance = 0.001f;

	private const int NumTaps = 2;

	private const float MinPitch = 0.5f;

	private const float MaxPitch = 1.9f;

	private readonly float[] _buffer;

	private readonly int _capacity;

	private readonly int _grainSize;

	private readonly float[] _window;

	private int _writePos;

	private readonly float[] _tapPos;

	private readonly int[] _tapGrainPos;

	private bool _isShifting;

	public float Pitch = 1f;

	public float Gain = 1f;

	public RealtimePitchShifter(int capacity = 48000, int grainSizeSamples = 1920)
	{
		_capacity = capacity;
		_buffer = new float[_capacity];
		_writePos = 0;
		_grainSize = grainSizeSamples;
		_window = new float[_grainSize];
		for (int i = 0; i < _grainSize; i++)
		{
			_window[i] = 0.5f - 0.5f * (float)Math.Cos(Math.PI * 2.0 * (double)i / (double)_grainSize);
		}
		_tapPos = new float[2];
		_tapGrainPos = new int[2];
	}

	public int Process(ReadOnlySpan<byte> pcm16, int length, float[] output, bool processAudio = true)
	{
		int sampleCount = Math.Min(length / 2, output.Length);
		float pitch = Math.Clamp(Pitch, 0.5f, 1.9f);
		if (!processAudio || Math.Abs(pitch - 1f) < 0.001f)
		{
			_isShifting = false;
			bool applyGain = processAudio && Math.Abs(Gain - 1f) >= 0.001f;
			for (int i = 0; i < sampleCount; i++)
			{
				float sample = (float)(short)(pcm16[i * 2] | (pcm16[i * 2 + 1] << 8)) / 32768f;
				_buffer[_writePos] = sample;
				_writePos = (_writePos + 1) % _capacity;
				if (applyGain)
				{
					sample *= Gain;
					if (float.IsNaN(sample) || float.IsInfinity(sample))
					{
						sample = 0f;
					}
					sample = (float)Math.Tanh(sample);
				}
				output[i] = sample;
			}
			return sampleCount;
		}
		if (!_isShifting)
		{
			ResetTaps(pitch);
			_isShifting = true;
		}
		for (int j = 0; j < sampleCount; j++)
		{
			short s = (short)(pcm16[j * 2] | (pcm16[j * 2 + 1] << 8));
			_buffer[_writePos] = (float)s / 32768f;
			_writePos = (_writePos + 1) % _capacity;
			float sample2 = 0f;
			for (int t = 0; t < 2; t++)
			{
				sample2 += ReadTap(t) * _window[_tapGrainPos[t]];
				AdvanceTap(t, pitch);
			}
			sample2 *= Gain;
			if (float.IsNaN(sample2) || float.IsInfinity(sample2))
			{
				sample2 = 0f;
			}
			output[j] = (float)Math.Tanh(sample2);
		}
		return sampleCount;
	}

	private void ResetTaps(float pitch)
	{
		for (int t = 0; t < 2; t++)
		{
			int grainPos = t * _grainSize / 2;
			_tapGrainPos[t] = grainPos;
			_tapPos[t] = WrapPosition((float)(_writePos - _grainSize) + (float)grainPos * pitch);
		}
	}

	private float WrapPosition(float pos)
	{
		pos %= (float)_capacity;
		if (pos < 0f)
		{
			pos += (float)_capacity;
		}
		if (pos >= (float)_capacity)
		{
			pos = 0f;
		}
		return pos;
	}

	private float ReadTap(int t)
	{
		float num = _tapPos[t];
		int i0 = (int)num;
		int i1 = (i0 + 1) % _capacity;
		float frac = num - (float)i0;
		float s0 = _buffer[i0];
		float s1 = _buffer[i1];
		return s0 + (s1 - s0) * frac;
	}

	private void AdvanceTap(int t, float pitch)
	{
		_tapPos[t] += pitch;
		if (_tapPos[t] >= (float)_capacity)
		{
			_tapPos[t] -= _capacity;
		}
		_tapGrainPos[t]++;
		if (_tapGrainPos[t] >= _grainSize)
		{
			_tapGrainPos[t] = 0;
			int anchor = _writePos - _grainSize;
			anchor %= _capacity;
			if (anchor < 0)
			{
				anchor += _capacity;
			}
			_tapPos[t] = anchor;
		}
	}
}
