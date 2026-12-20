using System;

public static class Lz4Codec
{
	private const int MinMatch = 4;

	private const int LastLiterals = 5;

	private const int MfLimit = 12;

	private const int MaxDistance = 65535;

	private const int HashLog = 12;

	private const int HashTableSize = 4096;

	private static int[] _hashTable;

	public static int MaximumOutputSize(int length)
	{
		return length + length / 255 + 16;
	}

	private static uint Read32(ReadOnlySpan<byte> s, int i)
	{
		return (uint)(s[i] | (s[i + 1] << 8) | (s[i + 2] << 16) | (s[i + 3] << 24));
	}

	private static int Hash32(uint sequence)
	{
		return (int)sequence * -1640531535 >>> 20;
	}

	public static int Encode(ReadOnlySpan<byte> src, Span<byte> dst)
	{
		int srcLen = src.Length;
		int op = 0;
		if (srcLen < 13)
		{
			return EmitLastLiterals(src, 0, srcLen, dst, op);
		}
		int[] hash = _hashTable;
		if (hash == null)
		{
			hash = (_hashTable = new int[4096]);
		}
		else
		{
			for (int i = 0; i < 4096; i++)
			{
				hash[i] = 0;
			}
		}
		int mflimit = srcLen - 12;
		int matchlimit = srcLen - 5;
		int anchor = 0;
		hash[Hash32(Read32(src, 0))] = 1;
		int ip = 1;
		while (ip <= mflimit)
		{
			uint seq = Read32(src, ip);
			int h = Hash32(seq);
			int match = hash[h] - 1;
			hash[h] = ip + 1;
			if (match < 0 || match >= ip || ip - match > 65535 || Read32(src, match) != seq)
			{
				ip++;
				continue;
			}
			while (ip > anchor && match > 0 && src[ip - 1] == src[match - 1])
			{
				ip--;
				match--;
			}
			int litLength = ip - anchor;
			int tokenPos = op++;
			int token;
			if (litLength >= 15)
			{
				token = 240;
				int l;
				for (l = litLength - 15; l >= 255; l -= 255)
				{
					dst[op++] = byte.MaxValue;
				}
				dst[op++] = (byte)l;
			}
			else
			{
				token = litLength << 4;
			}
			for (int j = 0; j < litLength; j++)
			{
				dst[op++] = src[anchor + j];
			}
			int offset = ip - match;
			dst[op++] = (byte)offset;
			dst[op++] = (byte)(offset >> 8);
			int fwd = ip + 4;
			int mp = match + 4;
			int matchStart = fwd;
			while (fwd < matchlimit && src[fwd] == src[mp])
			{
				fwd++;
				mp++;
			}
			int matchLength = fwd - matchStart;
			if (matchLength >= 15)
			{
				token |= 0xF;
				dst[tokenPos] = (byte)token;
				int l2;
				for (l2 = matchLength - 15; l2 >= 255; l2 -= 255)
				{
					dst[op++] = byte.MaxValue;
				}
				dst[op++] = (byte)l2;
			}
			else
			{
				token |= matchLength;
				dst[tokenPos] = (byte)token;
			}
			ip = fwd;
			anchor = ip;
			if (ip > mflimit)
			{
				break;
			}
			hash[Hash32(Read32(src, ip))] = ip + 1;
		}
		return EmitLastLiterals(src, anchor, srcLen, dst, op);
	}

	private static int EmitLastLiterals(ReadOnlySpan<byte> src, int anchor, int srcLen, Span<byte> dst, int op)
	{
		int litLength = srcLen - anchor;
		if (litLength >= 15)
		{
			dst[op++] = 240;
			int l;
			for (l = litLength - 15; l >= 255; l -= 255)
			{
				dst[op++] = byte.MaxValue;
			}
			dst[op++] = (byte)l;
		}
		else
		{
			dst[op++] = (byte)(litLength << 4);
		}
		for (int i = 0; i < litLength; i++)
		{
			dst[op++] = src[anchor + i];
		}
		return op;
	}

	public static int Decode(ReadOnlySpan<byte> src, Span<byte> dst)
	{
		int srcLen = src.Length;
		int dstLen = dst.Length;
		int sIdx = 0;
		int dIdx = 0;
		while (sIdx < srcLen)
		{
			int token = src[sIdx++];
			int litLength = token >> 4;
			if (litLength == 15)
			{
				int b;
				do
				{
					if (sIdx >= srcLen)
					{
						return -1;
					}
					b = src[sIdx++];
					litLength += b;
				}
				while (b == 255);
			}
			if (litLength > srcLen - sIdx || litLength > dstLen - dIdx)
			{
				return -1;
			}
			for (int i = 0; i < litLength; i++)
			{
				dst[dIdx++] = src[sIdx++];
			}
			if (sIdx >= srcLen)
			{
				break;
			}
			if (srcLen - sIdx < 2)
			{
				return -1;
			}
			int offset = src[sIdx++] | (src[sIdx++] << 8);
			int matchLength = token & 0xF;
			if (matchLength == 15)
			{
				int b2;
				do
				{
					if (sIdx >= srcLen)
					{
						return -1;
					}
					b2 = src[sIdx++];
					matchLength += b2;
				}
				while (b2 == 255);
			}
			matchLength += 4;
			if (offset == 0 || offset > dIdx || matchLength > dstLen - dIdx)
			{
				return -1;
			}
			int mPos = dIdx - offset;
			for (int j = 0; j < matchLength; j++)
			{
				dst[dIdx++] = dst[mPos++];
			}
		}
		return dIdx;
	}
}
