using System;
using System.Buffers;
using System.Collections.Generic;

public class EosChunkReassembler
{
	private sealed class Inflight
	{
		public int Expected;

		public int Received;

		public int TotalPayloadBytes;

		public byte[][] Parts;

		public int[] PartLengths;

		public bool[] Seen;

		public DateTime CreatedAt;

		public void Reset(int totalChunks)
		{
			for (int i = 0; i < Parts?.Length; i++)
			{
				if (Parts[i] != null)
				{
					ArrayPool<byte>.Shared.Return(Parts[i]);
					Parts[i] = null;
				}
			}
			Expected = totalChunks;
			Received = 0;
			TotalPayloadBytes = 0;
			CreatedAt = DateTime.UtcNow;
			if (Parts == null || Parts.Length < totalChunks)
			{
				Parts = new byte[totalChunks][];
				PartLengths = new int[totalChunks];
			}
			else
			{
				Array.Clear(Parts, 0, totalChunks);
				Array.Clear(PartLengths, 0, totalChunks);
			}
			if (Seen == null || Seen.Length < totalChunks)
			{
				Seen = new bool[totalChunks];
			}
			else
			{
				Array.Clear(Seen, 0, totalChunks);
			}
		}
	}

	private const int HeaderSize = 3;

	private readonly TimeSpan _expireAfter;

	private DateTime _lastCleanup = DateTime.MinValue;

	private readonly Dictionary<(int conn, byte id), Inflight> _inflight = new Dictionary<(int, byte), Inflight>();

	private readonly List<(int, byte)> _expiredKeys = new List<(int, byte)>();

	public EosChunkReassembler(TimeSpan? expireAfter = null)
	{
		_expireAfter = expireAfter ?? TimeSpan.FromSeconds(30.0);
	}

	public bool TryAddChunk(int connectionId, ReadOnlySpan<byte> packetData, out PooledMessage message)
	{
		message = default(PooledMessage);
		if (packetData.Length < 3)
		{
			return false;
		}
		byte packetId = packetData[0];
		byte chunkIndex = packetData[1];
		byte totalChunks = packetData[2];
		if (totalChunks == 0 || chunkIndex >= totalChunks)
		{
			return false;
		}
		(int, byte) key = (connectionId, packetId);
		ReadOnlySpan<byte> payload = packetData.Slice(3);
		if (!_inflight.TryGetValue(key, out var inflight))
		{
			inflight = new Inflight();
			inflight.Reset(totalChunks);
			_inflight[key] = inflight;
		}
		else if (inflight.Expected != totalChunks)
		{
			inflight.Reset(totalChunks);
		}
		if (!inflight.Seen[chunkIndex])
		{
			inflight.Seen[chunkIndex] = true;
			inflight.Received++;
			byte[] part = ArrayPool<byte>.Shared.Rent(payload.Length);
			payload.CopyTo(part);
			inflight.Parts[chunkIndex] = part;
			inflight.PartLengths[chunkIndex] = payload.Length;
			inflight.TotalPayloadBytes += payload.Length;
		}
		if (inflight.Received == inflight.Expected)
		{
			byte[] output = ArrayPool<byte>.Shared.Rent(inflight.TotalPayloadBytes);
			int offset = 0;
			for (int i = 0; i < inflight.Expected; i++)
			{
				byte[] part2 = inflight.Parts[i];
				if (part2 == null)
				{
					ArrayPool<byte>.Shared.Return(output);
					ReturnParts(inflight);
					_inflight.Remove(key);
					return false;
				}
				int len = inflight.PartLengths[i];
				part2.AsSpan(0, len).CopyTo(output.AsSpan(offset, len));
				offset += len;
			}
			int totalBytes = inflight.TotalPayloadBytes;
			ReturnParts(inflight);
			_inflight.Remove(key);
			message = new PooledMessage(output, totalBytes);
			return true;
		}
		MaybeCleanupExpired();
		return false;
	}

	private static void ReturnParts(Inflight inflight)
	{
		for (int i = 0; i < inflight.Parts.Length; i++)
		{
			if (inflight.Parts[i] != null)
			{
				ArrayPool<byte>.Shared.Return(inflight.Parts[i]);
				inflight.Parts[i] = null;
			}
		}
	}

	private void MaybeCleanupExpired()
	{
		DateTime now = DateTime.UtcNow;
		if (now - _lastCleanup < _expireAfter)
		{
			return;
		}
		_lastCleanup = now;
		foreach (KeyValuePair<(int, byte), Inflight> kv in _inflight)
		{
			if (now - kv.Value.CreatedAt > _expireAfter)
			{
				_expiredKeys.Add(kv.Key);
			}
		}
		foreach (var key in _expiredKeys)
		{
			ReturnParts(_inflight[key]);
			_inflight.Remove(key);
		}
		_expiredKeys.Clear();
	}

	public void Clear()
	{
		foreach (KeyValuePair<(int, byte), Inflight> item in _inflight)
		{
			ReturnParts(item.Value);
		}
		_inflight.Clear();
	}
}
