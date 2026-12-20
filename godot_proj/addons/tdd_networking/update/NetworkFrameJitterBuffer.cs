using System.Collections.Generic;

public class NetworkFrameJitterBuffer
{
	private readonly Queue<NetworkFrameJitterBufferItem> _frames = new Queue<NetworkFrameJitterBufferItem>();

	private uint _lastFrameCount;

	public bool DropOldFrames { get; init; }

	public int DroppedFramesCount { get; private set; }

	public void AddFrame(NetworkFrameJitterBufferItem frame)
	{
		_frames.Enqueue(frame);
	}

	public void ApplyFrames()
	{
		if (_frames.Count <= 0)
		{
			return;
		}
		do
		{
			NetworkFrameJitterBufferItem frame = _frames.Dequeue();
			if (DropOldFrames && frame.FrameCount <= _lastFrameCount)
			{
				DroppedFramesCount++;
				Network.UpdateManager.CleanupFrame(frame);
			}
			else
			{
				Network.UpdateManager.ApplyFrameData(frame);
				_lastFrameCount = frame.FrameCount;
			}
		}
		while (_frames.Count >= 2);
	}

	public Queue<NetworkFrameJitterBufferItem> GetFrames()
	{
		return _frames;
	}

	public void Clear()
	{
		DroppedFramesCount = 0;
		foreach (NetworkFrameJitterBufferItem frame in _frames)
		{
			Network.UpdateManager.CleanupFrame(frame);
		}
		_frames.Clear();
		_lastFrameCount = 0u;
	}
}
