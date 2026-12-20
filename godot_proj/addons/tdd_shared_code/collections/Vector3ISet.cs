using System;
using Godot;

public sealed class Vector3ISet
{
	private int[] _slots;

	private int[] _xs;

	private int[] _ys;

	private int[] _zs;

	public int Count { get; private set; }

	public Vector3I this[int index] => new Vector3I(_xs[index], _ys[index], _zs[index]);

	public Vector3ISet(int capacity = 256)
	{
		int slots;
		for (slots = 16; slots < capacity * 2; slots *= 2)
		{
		}
		_slots = new int[slots];
		_xs = new int[Math.Max(8, capacity)];
		_ys = new int[_xs.Length];
		_zs = new int[_xs.Length];
	}

	public void Clear()
	{
		if (Count != 0)
		{
			Array.Clear(_slots, 0, _slots.Length);
			Count = 0;
		}
	}

	public bool Contains(Vector3I p)
	{
		return _slots[FindSlot(p.X, p.Y, p.Z)] != 0;
	}

	public bool Add(Vector3I p)
	{
		if ((Count + 1) * 2 > _slots.Length)
		{
			Grow();
		}
		int slot = FindSlot(p.X, p.Y, p.Z);
		if (_slots[slot] != 0)
		{
			return false;
		}
		if (Count == _xs.Length)
		{
			_xs = Enlarge(_xs);
			_ys = Enlarge(_ys);
			_zs = Enlarge(_zs);
		}
		_xs[Count] = p.X;
		_ys[Count] = p.Y;
		_zs[Count] = p.Z;
		Count++;
		_slots[slot] = Count;
		return true;
	}

	private int FindSlot(int x, int y, int z)
	{
		int mask = _slots.Length - 1;
		int i = Hash(x, y, z) & mask;
		while (true)
		{
			int slot = _slots[i];
			if (slot == 0)
			{
				return i;
			}
			int k = slot - 1;
			if (_xs[k] == x && _ys[k] == y && _zs[k] == z)
			{
				break;
			}
			i = (i + 1) & mask;
		}
		return i;
	}

	private void Grow()
	{
		_slots = new int[_slots.Length * 2];
		int mask = _slots.Length - 1;
		for (int k = 0; k < Count; k++)
		{
			int i = Hash(_xs[k], _ys[k], _zs[k]) & mask;
			while (_slots[i] != 0)
			{
				i = (i + 1) & mask;
			}
			_slots[i] = k + 1;
		}
	}

	private static int[] Enlarge(int[] values)
	{
		int[] larger = new int[values.Length * 2];
		Array.Copy(values, larger, values.Length);
		return larger;
	}

	private static int Hash(int x, int y, int z)
	{
		int num = (x * 73856093) ^ (y * 19349663) ^ (z * 83492791);
		return num ^ (num >> 15);
	}
}
