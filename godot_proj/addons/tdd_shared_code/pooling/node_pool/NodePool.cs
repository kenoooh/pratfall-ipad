#define INCLUDE_LOGGING
using System;
using System.Collections.Generic;
using Godot;

public partial class NodePool<T> : RefCounted where T : Node
{
	private readonly PackedScene _prefab;

	private readonly ObjectPool<NodePoolObject<T>> _pool;

	private readonly List<NodePoolObject<T>> _rentedObjects;

	private NodePool()
	{
	}

	public NodePool(PackedScene prefab, int initialSize = 0)
	{
		_prefab = prefab;
		_rentedObjects = new List<NodePoolObject<T>>(Math.Max(initialSize, 4));
		_pool = new ObjectPool<NodePoolObject<T>>(initialSize, delegate
		{
			T val = _prefab.Instantiate<T>(PackedScene.GenEditState.Disabled);
			val.SetMeta(SharedConstants.PoolMetaName, this);
			return new NodePoolObject<T>
			{
				Target = val
			};
		});
	}

	public void Destroy()
	{
		Clear();
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (!disposing)
		{
			return;
		}
		try
		{
			Clear();
		}
		catch (Exception)
		{
		}
	}

	public T Get(Node parent = null)
	{
		NodePoolObject<T> nodePoolObject;
		T node;
		do
		{
			nodePoolObject = _pool.Get();
			node = nodePoolObject.Target;
		}
		while (!node.IsValid());
		_rentedObjects.Add(nodePoolObject);
		if (parent.IsValid())
		{
			if (node.GetParent().IsValid())
			{
				node.Reparent(parent);
			}
			else
			{
				parent.AddChild(node, forceReadableName: false, Node.InternalMode.Disabled);
			}
		}
		if (nodePoolObject.UsageCount > 0)
		{
			RegisterLifecycleHandler(node);
		}
		nodePoolObject.UsageCount++;
		return node;
	}

	public bool Return(T node, bool removeFromParent = false)
	{
		if (!node.IsValid())
		{
			return false;
		}
		(int, NodePoolObject<T>) rentedObject = GetRentedObject(node);
		if (rentedObject.Item1 == -1 || !rentedObject.Item2.Target.IsValid())
		{
			Log.Error($"Can't return object, it's not rented or not valid:\n{node}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\pooling\\node_pool\\NodePool.cs", 128);
			return false;
		}
		if (removeFromParent)
		{
			node.GetParent().RemoveChild(node);
		}
		UnregisterLifecycleHandler(rentedObject.Item2.Target);
		_rentedObjects.RemoveAt(rentedObject.Item1);
		_pool.Return(rentedObject.Item2);
		return true;
	}

	public void IncreaseSize(int size)
	{
		_pool.IncreaseSize(size);
	}

	public void ReduceSize(int size)
	{
		if (size < 0)
		{
			return;
		}
		while (_pool.AvailableCount > size)
		{
			NodePoolObject<T> obj = _pool.Get();
			if (obj.Target.IsValid())
			{
				if (obj.Target.IsInsideTree())
				{
					obj.Target.QueueFree();
				}
				else
				{
					obj.Target.Free();
				}
			}
		}
	}

	public void Clear()
	{
		ReduceSize(0);
		_ = _rentedObjects.Count;
		_ = 0;
	}

	private (int Index, NodePoolObject<T> Object) GetRentedObject(Node node)
	{
		for (int i = 0; i < _rentedObjects.Count; i++)
		{
			NodePoolObject<T> rentedObject = _rentedObjects[i];
			if (rentedObject.Target == node)
			{
				return (Index: i, Object: rentedObject);
			}
		}
		return (Index: -1, Object: null);
	}

	private void RegisterLifecycleHandler(Node root)
	{
		root.FindChildrenRecursive(delegate(ILifecycleHandler handler)
		{
			LifecycleManager.Instance.Register(handler);
			handler.OnReady();
		});
	}

	private void UnregisterLifecycleHandler(Node root)
	{
		root.FindChildrenRecursive(delegate(ILifecycleHandler handler)
		{
			handler.OnDestroy();
		});
	}

	public override string ToString()
	{
		return $"NodePool<{typeof(T).Name}>, Pool: {_pool}";
	}
}
