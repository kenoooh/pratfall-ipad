public class NetworkVoiceData
{
	public bool IsLocalPlayer;

	public bool OutputToSpeaker;

	public int Length;

	public uint SampleRate;

	public byte[] Data = new byte[1024];

	public void EnsureCapacity(int size)
	{
		if (Data.Length < size)
		{
			Data = new byte[size + 64];
		}
	}
}
