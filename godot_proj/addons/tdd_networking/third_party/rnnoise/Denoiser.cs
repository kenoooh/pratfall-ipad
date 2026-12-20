using System;

namespace RNNoise.NET;

public class Denoiser : IDisposable
{
	private nint state;

	private float[] processingBuffer;

	private int processingBufferDataStart;

	private float[] processedData;

	private int processedDataRemaining;

	public Denoiser()
	{
		state = Native.rnnoise_create(IntPtr.Zero);
		processingBuffer = new float[480];
		processedData = new float[480];
	}

	public unsafe int Denoise(Span<float> buffer, bool finish = true)
	{
		int count = 0;
		fixed (float* processingPtr = &processingBuffer[0])
		{
			fixed (float* bufferPtr = buffer)
			{
				while (buffer.Length > 0 || processingBufferDataStart == 480)
				{
					if (processedDataRemaining > 0)
					{
						Span<float> sourceSlice = buffer;
						if (sourceSlice.Length > processedDataRemaining)
						{
							sourceSlice = sourceSlice.Slice(0, processedDataRemaining);
						}
						sourceSlice.CopyTo(processingBuffer.AsSpan().Slice(processingBufferDataStart));
						processingBufferDataStart += sourceSlice.Length;
						Span<float> processed = processedData.AsSpan().Slice(processedData.Length - processedDataRemaining);
						if (processed.Length > buffer.Length)
						{
							processed = processed.Slice(0, buffer.Length);
						}
						processed.CopyTo(buffer);
						buffer = buffer.Slice(processed.Length);
						processedDataRemaining -= processed.Length;
						count += processed.Length;
					}
					if (processingBufferDataStart > 0 || buffer.Length < 480)
					{
						Span<float> processing = processingBuffer.AsSpan();
						processing = processing.Slice(processingBufferDataStart);
						Span<float> sourceSlice2 = buffer;
						if (sourceSlice2.Length > processing.Length)
						{
							sourceSlice2 = sourceSlice2.Slice(0, processing.Length);
						}
						sourceSlice2.CopyTo(processing);
						processingBufferDataStart += sourceSlice2.Length;
						processing = processing.Slice(sourceSlice2.Length);
						if ((processing.Length == 0) | finish)
						{
							if (processing.Length > 0)
							{
								processing.Fill(0f);
							}
							for (int i = 0; i < 480; i++)
							{
								processingBuffer[i] *= 32767f;
							}
							fixed (float* processedPtr = &processedData[0])
							{
								Native.rnnoise_process_frame(state, processedPtr, processingPtr);
							}
							for (int j = 0; j < 480; j++)
							{
								processedData[j] *= 3.051851E-05f;
							}
							processedDataRemaining = 480;
							Span<float> processed2 = processedData.AsSpan();
							if (processed2.Length > sourceSlice2.Length)
							{
								processed2 = processed2.Slice(0, sourceSlice2.Length);
							}
							processed2.CopyTo(buffer);
							count += sourceSlice2.Length;
							if (finish)
							{
								processedDataRemaining = 0;
							}
							else
							{
								processedDataRemaining -= processed2.Length;
							}
							processingBufferDataStart = 0;
						}
						buffer = buffer.Slice(sourceSlice2.Length);
					}
					else
					{
						for (int k = 0; k < 480; k++)
						{
							buffer[k] *= 32767f;
						}
						Native.rnnoise_process_frame(state, bufferPtr + count, bufferPtr + count);
						for (int l = 0; l < 480; l++)
						{
							buffer[l] *= 3.051851E-05f;
						}
						buffer = buffer.Slice(480);
						count += 480;
					}
				}
			}
		}
		return count;
	}

	public void Dispose()
	{
		if (state != IntPtr.Zero)
		{
			Native.rnnoise_destroy(state);
			state = IntPtr.Zero;
		}
		processingBuffer = null;
	}
}
