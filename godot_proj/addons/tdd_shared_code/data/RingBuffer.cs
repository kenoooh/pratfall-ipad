using System;
using System.Collections;
using System.Collections.Generic;

public class RingBuffer<T> : IEnumerable<T>, IEnumerable
{
	private T[] _buffer;

	private int _itemStart;

	private int _itemLength;

	public T this[int index] => GetByRef(index);

	public int Count => _itemLength;

	public int MaxCapacity => _buffer.Length;

	public RingBuffer(int maxItemCount)
	{
		_buffer = new T[maxItemCount];
		_itemStart = 0;
		_itemLength = 0;
	}

	public void Add(T newItem)
	{
		if (_itemLength < _buffer.Length)
		{
			_buffer[(_itemStart + _itemLength) % _buffer.Length] = newItem;
			_itemLength++;
		}
		else
		{
			_buffer[OverwriteIndex()] = newItem;
		}
	}

	public ref T AddByRef()
	{
		if (_itemLength < _buffer.Length)
		{
			_itemLength++;
			return ref _buffer[(_itemStart + (_itemLength - 1)) % _buffer.Length];
		}
		return ref _buffer[OverwriteIndex()];
	}

	public ref T GetByRef(int index)
	{
		if (index < 0)
		{
			throw new IndexOutOfRangeException();
		}
		if (index >= _itemLength)
		{
			throw new IndexOutOfRangeException();
		}
		return ref _buffer[(_itemStart + index) % _buffer.Length];
	}

	public void RemoveFirst()
	{
		if (_itemLength == 0)
		{
			throw new IndexOutOfRangeException();
		}
		_itemStart++;
		_itemLength--;
		if (_itemStart == _buffer.Length)
		{
			_itemStart = 0;
		}
	}

	public void Clear()
	{
		for (int i = 0; i < _itemLength; i++)
		{
			_buffer[(_itemStart + i) % _buffer.Length] = default(T);
		}
		_itemLength = 0;
		_itemStart = 0;
	}

	public IEnumerator<T> GetEnumerator()
	{
		if (_itemLength != 0)
		{
			for (int i = 0; i < _itemLength; i++)
			{
				int bufferIndex = (_itemStart + i) % _buffer.Length;
				yield return _buffer[bufferIndex];
			}
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	private int OverwriteIndex()
	{
		_itemStart = (_itemStart + 1) % _buffer.Length;
		return (_itemStart - 1 + _buffer.Length) % _buffer.Length;
	}
}
