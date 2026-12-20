using System.Collections.Generic;

public class ObjectPool<T> where T : IPooledObject, new()
{
	public delegate T InitializationCallback();

	private readonly int _initialSize;

	private readonly InitializationCallback _initializationCallback;

	private readonly Queue<T> _pool;

	public int InitialSize => _initialSize;

	public int AvailableCount => _pool.Count;

	public int RentedCount { get; private set; }

	public bool EnableVerboseLogging { get; set; }

	public ObjectPool(InitializationCallback initializationCallback = null)
	{
		_initialSize = 0;
		_pool = new Queue<T>();
		_initializationCallback = initializationCallback;
	}

	public ObjectPool(int initialSize, InitializationCallback initializationCallback = null)
	{
		_initialSize = initialSize;
		_pool = new Queue<T>(_initialSize);
		_initializationCallback = initializationCallback;
		IncreaseSize(_initialSize);
	}

	public T Get()
	{
		T obj = ((_pool.Count != 0) ? _pool.Dequeue() : ((_initializationCallback != null) ? _initializationCallback() : new T()));
		obj.IsInPool = false;
		RentedCount++;
		return obj;
	}

	public T Get(InitializationCallback onInitializationOverride)
	{
		T obj = ((_pool.Count != 0) ? _pool.Dequeue() : ((onInitializationOverride != null) ? onInitializationOverride() : ((_initializationCallback == null) ? new T() : _initializationCallback())));
		obj.IsInPool = false;
		RentedCount++;
		return obj;
	}

	public bool Return(T obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (obj.IsInPool)
		{
			return false;
		}
		if (RentedCount == 0)
		{
			return false;
		}
		obj.IsInPool = true;
		obj.OnReturn();
		_pool.Enqueue(obj);
		RentedCount--;
		return true;
	}

	public void IncreaseSize(int size)
	{
		if (size > 0)
		{
			for (int i = 0; i < size; i++)
			{
				T obj = ((_initializationCallback != null) ? _initializationCallback() : new T());
				_pool.Enqueue(obj);
			}
		}
	}

	public override string ToString()
	{
		return $"Initial Size: {InitialSize,-5} Available: {AvailableCount,-5} Rented: {RentedCount,-5}";
	}
}
