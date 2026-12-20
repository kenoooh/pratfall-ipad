using System;

public interface INetworkVoiceSendProcessor
{
	void Process(Span<short> samples, uint sampleRate, uint channels);
}
