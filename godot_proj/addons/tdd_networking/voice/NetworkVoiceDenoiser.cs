using System;
using RNNoise.NET;

public class NetworkVoiceDenoiser : INetworkVoiceSendProcessor
{
	private const int FrameSize = 480;

	private readonly nint _state;

	private readonly float[] _frame = new float[480];

	public NetworkVoiceDenoiser()
	{
		_state = Native.rnnoise_create(IntPtr.Zero);
	}

	public void Process(Span<short> samples, uint sampleRate, uint channels)
	{
		if (_state == IntPtr.Zero)
		{
			return;
		}
		int frameCount = (((int)channels > 0) ? (samples.Length / (int)channels) : 0);
		int blockCount = (int)((sampleRate != 0 && frameCount > 0 && (long)frameCount * 100L % sampleRate == 0L) ? ((long)frameCount * 100L / sampleRate) : 0);
		if (blockCount != 0)
		{
			int blockFrames = frameCount / blockCount;
			int blockSamples = blockFrames * (int)channels;
			for (int i = 0; i < blockCount; i++)
			{
				ProcessBlock(samples.Slice(i * blockSamples, blockSamples), blockFrames, (int)channels);
			}
		}
	}

	private unsafe void ProcessBlock(Span<short> samples, int blockFrames, int channels)
	{
		ReadFrame(samples, blockFrames, channels);
		fixed (float* framePtr = _frame)
		{
			Native.rnnoise_process_frame(_state, framePtr, framePtr);
		}
		WriteFrame(samples, blockFrames, channels);
	}

	private void ReadFrame(Span<short> samples, int blockFrames, int channels)
	{
		if (blockFrames == 480)
		{
			for (int i = 0; i < 480; i++)
			{
				_frame[i] = ReadMono(samples, i, channels);
			}
			return;
		}
		float step = (float)blockFrames / 480f;
		for (int j = 0; j < 480; j++)
		{
			float pos = (float)j * step;
			int i2 = Math.Min((int)pos, blockFrames - 1);
			int i3 = Math.Min(i2 + 1, blockFrames - 1);
			float s0 = ReadMono(samples, i2, channels);
			float s1 = ReadMono(samples, i3, channels);
			_frame[j] = s0 + (s1 - s0) * (pos - (float)i2);
		}
	}

	private void WriteFrame(Span<short> samples, int blockFrames, int channels)
	{
		for (int i = 0; i < blockFrames; i++)
		{
			float sample;
			if (blockFrames == 480)
			{
				sample = _frame[i];
			}
			else if (blockFrames < 480)
			{
				int start = (int)((long)i * 480L / blockFrames);
				int end = Math.Max((int)((long)(i + 1) * 480L / blockFrames), start + 1);
				float sum = 0f;
				for (int j = start; j < end; j++)
				{
					sum += _frame[j];
				}
				sample = sum / (float)(end - start);
			}
			else
			{
				float pos = (float)i * 480f / (float)blockFrames;
				int i2 = Math.Min((int)pos, 479);
				int i3 = Math.Min(i2 + 1, 479);
				sample = _frame[i2] + (_frame[i3] - _frame[i2]) * (pos - (float)i2);
			}
			if (float.IsNaN(sample))
			{
				sample = 0f;
			}
			short value = (short)Math.Clamp(sample, -32768f, 32767f);
			int offset = i * channels;
			for (int c = 0; c < channels; c++)
			{
				samples[offset + c] = value;
			}
		}
	}

	private static float ReadMono(Span<short> samples, int frame, int channels)
	{
		if (channels == 1)
		{
			return samples[frame];
		}
		int offset = frame * channels;
		float sum = 0f;
		for (int c = 0; c < channels; c++)
		{
			sum += (float)samples[offset + c];
		}
		return sum / (float)channels;
	}
}
