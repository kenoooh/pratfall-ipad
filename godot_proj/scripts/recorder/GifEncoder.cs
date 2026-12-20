using System;
using System.Collections.Generic;
using System.IO;

public class GifEncoder
{
	private sealed class OctreeNode
	{
		public OctreeNode[] Children;

		public bool IsLeaf;

		public long R;

		public long G;

		public long B;

		public long Count;

		public long Total;
	}

	private const int MaxColors = 256;

	private const int TransparentIndex = 0;

	private const int MaxLzwCode = 4095;

	private const int LzwHashSize = 8192;

	private const int OctreeDepth = 5;

	private const int HistogramSize = 32768;

	private readonly Stream _output;

	private readonly int _width;

	private readonly int _height;

	public bool Dither;

	private readonly byte[] _previous;

	private bool _hasPrevious;

	private int _rectX;

	private int _rectY;

	private int _rectWidth;

	private int _rectHeight;

	private bool _useTransparency;

	private readonly byte[] _palette = new byte[768];

	private int _firstColor;

	private int _paletteCount;

	private readonly byte[] _indices;

	private readonly int[] _lookupCache = new int[32768];

	private readonly Dictionary<int, int> _exactColors = new Dictionary<int, int>(257);

	private readonly int[] _histCount = new int[32768];

	private readonly long[] _histR = new long[32768];

	private readonly long[] _histG = new long[32768];

	private readonly long[] _histB = new long[32768];

	private int[] _errCurR;

	private int[] _errCurG;

	private int[] _errCurB;

	private int[] _errNextR;

	private int[] _errNextG;

	private int[] _errNextB;

	private readonly int[] _lzwHashKeys = new int[8192];

	private readonly short[] _lzwHashValues = new short[8192];

	private readonly byte[] _block = new byte[255];

	private int _blockLength;

	private int _bitBuffer;

	private int _bitCount;

	private bool _finished;

	public GifEncoder(Stream output, int width, int height, int repeatCount = 0)
	{
		if (output == null)
		{
			throw new ArgumentNullException("output");
		}
		if (width <= 0 || width > 65535)
		{
			throw new ArgumentOutOfRangeException("width");
		}
		if (height <= 0 || height > 65535)
		{
			throw new ArgumentOutOfRangeException("height");
		}
		_output = output;
		_width = width;
		_height = height;
		_indices = new byte[width * height];
		_previous = new byte[width * height * 4];
		WriteHeader(repeatCount);
	}

	public void AddFrame(byte[] rgba, int delayCentiseconds)
	{
		if (_finished)
		{
			throw new InvalidOperationException("GifEncoder already finished");
		}
		if (rgba == null || rgba.Length < _width * _height * 4)
		{
			throw new ArgumentException($"Expected {_width * _height * 4} bytes of RGBA data", "rgba");
		}
		if (_hasPrevious)
		{
			_useTransparency = true;
			_firstColor = 1;
			if (!FindChangedRect(rgba))
			{
				_rectX = (_rectY = 0);
				_rectWidth = (_rectHeight = 1);
				_paletteCount = 2;
				_palette[0] = (_palette[1] = (_palette[2] = 0));
				_palette[3] = (_palette[4] = (_palette[5] = 0));
				_indices[0] = 0;
			}
			else
			{
				QuantizeRect(rgba);
			}
		}
		else
		{
			_useTransparency = false;
			_firstColor = 0;
			_rectX = (_rectY = 0);
			_rectWidth = _width;
			_rectHeight = _height;
			QuantizeRect(rgba);
		}
		int tableBits;
		for (tableBits = 1; 1 << tableBits < _paletteCount; tableBits++)
		{
		}
		WriteGraphicControlExtension(delayCentiseconds);
		WriteImageDescriptor(tableBits);
		WriteColorTable(tableBits);
		WriteLzw(Math.Max(2, tableBits));
		Buffer.BlockCopy(rgba, 0, _previous, 0, _previous.Length);
		_hasPrevious = true;
	}

	public void Finish()
	{
		if (!_finished)
		{
			_finished = true;
			_output.WriteByte(59);
			_output.Flush();
		}
	}

	private void WriteHeader(int repeatCount)
	{
		WriteAscii("GIF89a");
		WriteUInt16(_width);
		WriteUInt16(_height);
		_output.WriteByte(0);
		_output.WriteByte(0);
		_output.WriteByte(0);
		_output.WriteByte(33);
		_output.WriteByte(byte.MaxValue);
		_output.WriteByte(11);
		WriteAscii("NETSCAPE2.0");
		_output.WriteByte(3);
		_output.WriteByte(1);
		WriteUInt16(Math.Clamp(repeatCount, 0, 65535));
		_output.WriteByte(0);
	}

	private void WriteGraphicControlExtension(int delayCentiseconds)
	{
		_output.WriteByte(33);
		_output.WriteByte(249);
		_output.WriteByte(4);
		_output.WriteByte((byte)(4u | (_useTransparency ? 1u : 0u)));
		WriteUInt16(Math.Clamp(delayCentiseconds, 0, 65535));
		_output.WriteByte(0);
		_output.WriteByte(0);
	}

	private void WriteImageDescriptor(int tableBits)
	{
		_output.WriteByte(44);
		WriteUInt16(_rectX);
		WriteUInt16(_rectY);
		WriteUInt16(_rectWidth);
		WriteUInt16(_rectHeight);
		_output.WriteByte((byte)(0x80 | (tableBits - 1)));
	}

	private void WriteColorTable(int tableBits)
	{
		int tableSize = 1 << tableBits;
		_output.Write(_palette, 0, _paletteCount * 3);
		for (int i = _paletteCount; i < tableSize; i++)
		{
			_output.WriteByte(0);
			_output.WriteByte(0);
			_output.WriteByte(0);
		}
	}

	private bool FindChangedRect(byte[] rgba)
	{
		int minX = _width;
		int minY = _height;
		int maxX = -1;
		int maxY = -1;
		for (int y = 0; y < _height; y++)
		{
			int rowStart = y * _width * 4;
			for (int x = 0; x < _width; x++)
			{
				if (!IsUnchanged(rgba, rowStart + x * 4))
				{
					if (x < minX)
					{
						minX = x;
					}
					if (x > maxX)
					{
						maxX = x;
					}
					if (y < minY)
					{
						minY = y;
					}
					maxY = y;
				}
			}
		}
		if (maxX < 0)
		{
			return false;
		}
		_rectX = minX;
		_rectY = minY;
		_rectWidth = maxX - minX + 1;
		_rectHeight = maxY - minY + 1;
		return true;
	}

	private bool IsUnchanged(byte[] rgba, int p)
	{
		if (_useTransparency && rgba[p] == _previous[p] && rgba[p + 1] == _previous[p + 1])
		{
			return rgba[p + 2] == _previous[p + 2];
		}
		return false;
	}

	private int SourceOffset(int x, int y)
	{
		return ((_rectY + y) * _width + _rectX + x) * 4;
	}

	private void QuantizeRect(byte[] rgba)
	{
		if (_useTransparency)
		{
			_palette[0] = (_palette[1] = (_palette[2] = 0));
		}
		if (!TryBuildExactPalette(rgba))
		{
			BuildOctreePalette(rgba);
			MapPixels(rgba);
		}
	}

	private bool TryBuildExactPalette(byte[] rgba)
	{
		_exactColors.Clear();
		_paletteCount = _firstColor;
		int lastColor = -1;
		int lastIndex = 0;
		int i = 0;
		for (int y = 0; y < _rectHeight; y++)
		{
			int x = 0;
			while (x < _rectWidth)
			{
				int p = SourceOffset(x, y);
				if (IsUnchanged(rgba, p))
				{
					_indices[i] = 0;
				}
				else
				{
					int color = (rgba[p] << 16) | (rgba[p + 1] << 8) | rgba[p + 2];
					if (color != lastColor)
					{
						if (!_exactColors.TryGetValue(color, out lastIndex))
						{
							if (_paletteCount == 256)
							{
								return false;
							}
							lastIndex = _paletteCount++;
							_exactColors.Add(color, lastIndex);
							_palette[lastIndex * 3] = rgba[p];
							_palette[lastIndex * 3 + 1] = rgba[p + 1];
							_palette[lastIndex * 3 + 2] = rgba[p + 2];
						}
						lastColor = color;
					}
					_indices[i] = (byte)lastIndex;
				}
				x++;
				i++;
			}
		}
		return true;
	}

	private void BuildOctreePalette(byte[] rgba)
	{
		Array.Clear(_histCount);
		Array.Clear(_histR);
		Array.Clear(_histG);
		Array.Clear(_histB);
		for (int y = 0; y < _rectHeight; y++)
		{
			for (int x = 0; x < _rectWidth; x++)
			{
				int p = SourceOffset(x, y);
				if (!IsUnchanged(rgba, p))
				{
					int r = rgba[p];
					int g = rgba[p + 1];
					int b = rgba[p + 2];
					int key = (r >> 3 << 10) | (g >> 3 << 5) | (b >> 3);
					_histCount[key]++;
					_histR[key] += r;
					_histG[key] += g;
					_histB[key] += b;
				}
			}
		}
		int maxColors = 256 - _firstColor;
		OctreeNode root = new OctreeNode();
		List<OctreeNode>[] reducible = new List<OctreeNode>[5];
		for (int i = 0; i < 5; i++)
		{
			reducible[i] = new List<OctreeNode>();
		}
		reducible[0].Add(root);
		int leafCount = 0;
		for (int j = 0; j < 32768; j++)
		{
			int count = _histCount[j];
			if (count == 0)
			{
				continue;
			}
			int r5 = (j >> 10) & 0x1F;
			int g5 = (j >> 5) & 0x1F;
			int b5 = j & 0x1F;
			OctreeNode node = root;
			for (int level = 0; level < 5; level++)
			{
				int shift = 4 - level;
				int childIndex = (((r5 >> shift) & 1) << 2) | (((g5 >> shift) & 1) << 1) | ((b5 >> shift) & 1);
				OctreeNode octreeNode = node;
				if (octreeNode.Children == null)
				{
					octreeNode.Children = new OctreeNode[8];
				}
				OctreeNode child = node.Children[childIndex];
				if (child == null)
				{
					child = new OctreeNode();
					node.Children[childIndex] = child;
					if (level == 4)
					{
						child.IsLeaf = true;
						leafCount++;
					}
					else
					{
						reducible[level + 1].Add(child);
					}
				}
				node = child;
			}
			node.R += _histR[j];
			node.G += _histG[j];
			node.B += _histB[j];
			node.Count += count;
		}
		if (leafCount > maxColors)
		{
			ComputeTotals(root);
			for (int k = 0; k < 5; k++)
			{
				reducible[k].Sort(CompareTotalDescending);
			}
		}
		while (leafCount > maxColors)
		{
			int level2 = 4;
			while (reducible[level2].Count == 0)
			{
				level2--;
			}
			List<OctreeNode> obj = reducible[level2];
			OctreeNode node2 = obj[obj.Count - 1];
			obj.RemoveAt(obj.Count - 1);
			int merged = 0;
			for (int l = 0; l < 8; l++)
			{
				OctreeNode child2 = node2.Children[l];
				if (child2 != null)
				{
					node2.R += child2.R;
					node2.G += child2.G;
					node2.B += child2.B;
					node2.Count += child2.Count;
					merged++;
				}
			}
			node2.Children = null;
			node2.IsLeaf = true;
			leafCount -= merged - 1;
		}
		_paletteCount = _firstColor;
		CollectLeaves(root);
		Array.Fill(_lookupCache, -1);
	}

	private static long ComputeTotals(OctreeNode node)
	{
		if (node.IsLeaf)
		{
			node.Total = node.Count;
			return node.Total;
		}
		long total = 0L;
		for (int i = 0; i < 8; i++)
		{
			if (node.Children[i] != null)
			{
				total += ComputeTotals(node.Children[i]);
			}
		}
		node.Total = total;
		return total;
	}

	private static int CompareTotalDescending(OctreeNode a, OctreeNode b)
	{
		return b.Total.CompareTo(a.Total);
	}

	private void CollectLeaves(OctreeNode node)
	{
		if (node.IsLeaf)
		{
			if (node.Count != 0L && _paletteCount < 256)
			{
				int offset = _paletteCount * 3;
				_palette[offset] = (byte)(node.R / node.Count);
				_palette[offset + 1] = (byte)(node.G / node.Count);
				_palette[offset + 2] = (byte)(node.B / node.Count);
				_paletteCount++;
			}
		}
		else
		{
			if (node.Children == null)
			{
				return;
			}
			for (int i = 0; i < 8; i++)
			{
				if (node.Children[i] != null)
				{
					CollectLeaves(node.Children[i]);
				}
			}
		}
	}

	private void MapPixels(byte[] rgba)
	{
		if (!Dither)
		{
			int i = 0;
			for (int y = 0; y < _rectHeight; y++)
			{
				int x = 0;
				while (x < _rectWidth)
				{
					int p = SourceOffset(x, y);
					_indices[i] = (byte)((!IsUnchanged(rgba, p)) ? ((byte)FindPaletteIndex(rgba[p], rgba[p + 1], rgba[p + 2])) : 0);
					x++;
					i++;
				}
			}
			return;
		}
		EnsureErrorBuffers();
		Array.Clear(_errCurR);
		Array.Clear(_errCurG);
		Array.Clear(_errCurB);
		for (int j = 0; j < _rectHeight; j++)
		{
			Array.Clear(_errNextR);
			Array.Clear(_errNextG);
			Array.Clear(_errNextB);
			int rowStart = j * _rectWidth;
			for (int k = 0; k < _rectWidth; k++)
			{
				int p2 = SourceOffset(k, j);
				if (IsUnchanged(rgba, p2))
				{
					_indices[rowStart + k] = 0;
					continue;
				}
				int r = ClampByte(rgba[p2] + (_errCurR[k + 1] >> 4));
				int g = ClampByte(rgba[p2 + 1] + (_errCurG[k + 1] >> 4));
				int b = ClampByte(rgba[p2 + 2] + (_errCurB[k + 1] >> 4));
				int index = FindPaletteIndex(r, g, b);
				_indices[rowStart + k] = (byte)index;
				int er = r - _palette[index * 3];
				int eg = g - _palette[index * 3 + 1];
				int eb = b - _palette[index * 3 + 2];
				_errCurR[k + 2] += er * 7;
				_errCurG[k + 2] += eg * 7;
				_errCurB[k + 2] += eb * 7;
				_errNextR[k] += er * 3;
				_errNextG[k] += eg * 3;
				_errNextB[k] += eb * 3;
				_errNextR[k + 1] += er * 5;
				_errNextG[k + 1] += eg * 5;
				_errNextB[k + 1] += eb * 5;
				_errNextR[k + 2] += er;
				_errNextG[k + 2] += eg;
				_errNextB[k + 2] += eb;
			}
			int[] errNextR = _errNextR;
			int[] errCurR = _errCurR;
			_errCurR = errNextR;
			_errNextR = errCurR;
			errCurR = _errNextG;
			errNextR = _errCurG;
			_errCurG = errCurR;
			_errNextG = errNextR;
			errNextR = _errNextB;
			errCurR = _errCurB;
			_errCurB = errNextR;
			_errNextB = errCurR;
		}
	}

	private void EnsureErrorBuffers()
	{
		if (_errCurR == null)
		{
			int size = _width + 2;
			_errCurR = new int[size];
			_errCurG = new int[size];
			_errCurB = new int[size];
			_errNextR = new int[size];
			_errNextG = new int[size];
			_errNextB = new int[size];
		}
	}

	private int FindPaletteIndex(int r, int g, int b)
	{
		int key = (r >> 3 << 10) | (g >> 3 << 5) | (b >> 3);
		int cached = _lookupCache[key];
		if (cached >= 0)
		{
			return cached;
		}
		int cr = (r & -8) | 4;
		int cg = (g & -8) | 4;
		int cb = (b & -8) | 4;
		int best = _firstColor;
		int bestDistance = int.MaxValue;
		for (int i = _firstColor; i < _paletteCount; i++)
		{
			int num = cr - _palette[i * 3];
			int dg = cg - _palette[i * 3 + 1];
			int db = cb - _palette[i * 3 + 2];
			int distance = num * num + dg * dg + db * db;
			if (distance < bestDistance)
			{
				bestDistance = distance;
				best = i;
				if (distance == 0)
				{
					break;
				}
			}
		}
		_lookupCache[key] = best;
		return best;
	}

	private void WriteLzw(int minCodeSize)
	{
		_output.WriteByte((byte)minCodeSize);
		int clearCode = 1 << minCodeSize;
		int endCode = clearCode + 1;
		int codeSize = minCodeSize + 1;
		int maxCode = endCode;
		_blockLength = 0;
		_bitBuffer = 0;
		_bitCount = 0;
		Array.Fill(_lzwHashKeys, -1);
		WriteCode(clearCode, codeSize);
		int pixelCount = _rectWidth * _rectHeight;
		int prefix = _indices[0];
		for (int i = 1; i < pixelCount; i++)
		{
			int suffix = _indices[i];
			int key = (prefix << 8) | suffix;
			int slot = HashSlot(key);
			while (_lzwHashKeys[slot] != -1 && _lzwHashKeys[slot] != key)
			{
				slot = (slot + 1) & 0x1FFF;
			}
			if (_lzwHashKeys[slot] == key)
			{
				prefix = _lzwHashValues[slot];
				continue;
			}
			WriteCode(prefix, codeSize);
			maxCode++;
			_lzwHashKeys[slot] = key;
			_lzwHashValues[slot] = (short)maxCode;
			if (maxCode >= 1 << codeSize)
			{
				codeSize++;
			}
			if (maxCode == 4095)
			{
				WriteCode(clearCode, codeSize);
				codeSize = minCodeSize + 1;
				maxCode = endCode;
				Array.Fill(_lzwHashKeys, -1);
			}
			prefix = suffix;
		}
		WriteCode(prefix, codeSize);
		WriteCode(endCode, codeSize);
		if (_bitCount > 0)
		{
			WriteBlockByte((byte)_bitBuffer);
		}
		FlushBlock();
		_output.WriteByte(0);
	}

	private static int HashSlot(int key)
	{
		return (key * -1640531535 >>> 19) & 0x1FFF;
	}

	private void WriteCode(int code, int codeSize)
	{
		_bitBuffer |= code << _bitCount;
		_bitCount += codeSize;
		while (_bitCount >= 8)
		{
			WriteBlockByte((byte)_bitBuffer);
			_bitBuffer >>= 8;
			_bitCount -= 8;
		}
	}

	private void WriteBlockByte(byte value)
	{
		_block[_blockLength++] = value;
		if (_blockLength == _block.Length)
		{
			FlushBlock();
		}
	}

	private void FlushBlock()
	{
		if (_blockLength != 0)
		{
			_output.WriteByte((byte)_blockLength);
			_output.Write(_block, 0, _blockLength);
			_blockLength = 0;
		}
	}

	private static int ClampByte(int value)
	{
		if (value >= 0)
		{
			if (value <= 255)
			{
				return value;
			}
			return 255;
		}
		return 0;
	}

	private void WriteUInt16(int value)
	{
		_output.WriteByte((byte)(value & 0xFF));
		_output.WriteByte((byte)((value >> 8) & 0xFF));
	}

	private void WriteAscii(string value)
	{
		for (int i = 0; i < value.Length; i++)
		{
			_output.WriteByte((byte)value[i]);
		}
	}
}
