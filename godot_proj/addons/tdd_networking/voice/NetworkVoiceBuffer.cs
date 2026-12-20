using System.Threading;

public class NetworkVoiceBuffer
{
	private readonly NetworkVoiceData[] _slots;

	private readonly int _capacity;

	private int _head;

	private int _tail;

	public NetworkVoiceBuffer(int capacity = 8)
	{
		_capacity = capacity;
		_slots = new NetworkVoiceData[capacity];
		for (int i = 0; i < capacity; i++)
		{
			_slots[i] = new NetworkVoiceData();
		}
	}

	public bool Write(short[] samples, uint sampleRate, bool isLocalPlayer, bool outputToSpeaker)
	{
		int head = _head;
		if (head - Volatile.Read(in _tail) >= _capacity)
		{
			return false;
		}
		NetworkVoiceData buffer = _slots[head % _capacity];
		buffer.IsLocalPlayer = isLocalPlayer;
		buffer.OutputToSpeaker = outputToSpeaker;
		buffer.SampleRate = sampleRate;
		int length = samples.Length;
		int byteLength = length * 2;
		buffer.EnsureCapacity(byteLength);
		buffer.Length = byteLength;
		for (int i = 0; i < length; i++)
		{
			short sample = samples[i];
			buffer.Data[i * 2] = (byte)(sample & 0xFF);
			buffer.Data[i * 2 + 1] = (byte)((sample >> 8) & 0xFF);
		}
		Volatile.Write(ref _head, head + 1);
		return true;
	}

	public bool TryPeek(out NetworkVoiceData data)
	{
		int tail = _tail;
		if (tail == Volatile.Read(in _head))
		{
			data = null;
			return false;
		}
		data = _slots[tail % _capacity];
		return true;
	}

	public void Release()
	{
		int tail = _tail;
		if (tail != Volatile.Read(in _head))
		{
			Volatile.Write(ref _tail, tail + 1);
		}
	}
}
