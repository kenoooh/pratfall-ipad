using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

public class TrackedArrayPool<T>
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct RentalInfo
	{
	}

	private readonly Dictionary<int, Stack<T[]>> _available = new Dictionary<int, Stack<T[]>>();

	private readonly Dictionary<T[], RentalInfo> _rented = new Dictionary<T[], RentalInfo>();

	private const int MaxArraysPerBucket = 32;

	public int RentedCount => _rented.Count;

	public T[] Rent(int minimumLength)
	{
		int bucketSize = GetBucketSize(minimumLength);
		T[] array = ((!_available.TryGetValue(bucketSize, out var stack) || stack.Count <= 0) ? new T[bucketSize] : stack.Pop());
		_rented.Add(array, default(RentalInfo));
		return array;
	}

	public void Return(T[] array, bool clearArray = false)
	{
		if (array != null && _rented.Remove(array))
		{
			if (clearArray)
			{
				Array.Clear(array, 0, array.Length);
			}
			if (!_available.TryGetValue(array.Length, out var stack))
			{
				stack = new Stack<T[]>();
				_available.Add(array.Length, stack);
			}
			if (stack.Count < 32)
			{
				stack.Push(array);
			}
		}
	}

	public void Clear()
	{
		_available.Clear();
		_rented.Clear();
	}

	public override string ToString()
	{
		return $"{"TrackedArrayPool"}(Rented: {RentedCount})";
	}

	private static int GetBucketSize(int minimumLength)
	{
		int size = 16;
		while (size < minimumLength && size < 1073741824)
		{
			size <<= 1;
		}
		if (size >= minimumLength)
		{
			return size;
		}
		return minimumLength;
	}
}
