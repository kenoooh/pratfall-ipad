#define INCLUDE_LOGGING
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;

public static class GodotExtensions
{
	private static readonly Stack<List<Node>> ChildBuffers = new Stack<List<Node>>();

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsValid(this GodotObject godotObject)
	{
		return GodotObject.IsInstanceValid(godotObject);
	}

	public static T FindChild<T>(this Node node, bool includeRoot = true)
	{
		if (includeRoot && node is T)
		{
			return (T)(object)((node is T) ? node : null);
		}
		foreach (Node child in node.GetChildren())
		{
			if (child is T)
			{
				return (T)(object)((child is T) ? child : null);
			}
		}
		return default(T);
	}

	public static T FindChildRecursive<T>(this Node node, bool includeRoot = true)
	{
		if (includeRoot && node is T)
		{
			return (T)(object)((node is T) ? node : null);
		}
		foreach (Node child in node.GetChildren())
		{
			T result = child.FindChildRecursive<T>();
			if (result != null)
			{
				return result;
			}
		}
		return default(T);
	}

	public static void FindChildren<T>(this Node node, Action<T> callback, bool includeRoot = true)
	{
		if (includeRoot && node is T targetNode)
		{
			callback?.Invoke(targetNode);
		}
		foreach (Node child2 in node.GetChildren())
		{
			if (child2 is T result)
			{
				callback?.Invoke(result);
			}
		}
	}

	public static void FindChildrenRecursive<T>(this Node node, Action<T> callback, bool includeRoot = true)
	{
		if (includeRoot && node is T targetNode)
		{
			callback?.Invoke(targetNode);
		}
		List<Node> children = node.RentChildBuffer();
		try
		{
			for (int i = 0; i < children.Count; i++)
			{
				children[i].FindChildrenRecursive(callback);
			}
		}
		finally
		{
			ReturnChildBuffer(children);
		}
	}

	public static Node FindChild(this Node node, Type type, bool includeRoot = true)
	{
		if (includeRoot && node.GetType() == type)
		{
			return node;
		}
		foreach (Node child in node.GetChildren())
		{
			if (child.GetType() == type)
			{
				return child;
			}
		}
		return null;
	}

	public static Node FindChildRecursive(this Node node, Type type, bool includeRoot = true)
	{
		if (includeRoot && node.GetType() == type)
		{
			return node;
		}
		foreach (Node child in node.GetChildren())
		{
			Node result = child.FindChildRecursive(type);
			if (result != null)
			{
				return result;
			}
		}
		return null;
	}

	public static void FindChildren(this Node node, Type type, Action<Node> callback, bool includeRoot = true)
	{
		if (includeRoot && node.GetType() == type)
		{
			callback?.Invoke(node);
		}
		foreach (Node child in node.GetChildren())
		{
			if (child.GetType() == type)
			{
				callback?.Invoke(child);
			}
		}
	}

	public static void FindChildrenRecursive(this Node node, Type type, Action<Node> callback, bool includeRoot = true)
	{
		if (includeRoot && node.GetType() == type)
		{
			callback?.Invoke(node);
		}
		foreach (Node child in node.GetChildren())
		{
			child.FindChildrenRecursive(type, callback);
		}
	}

	public static List<Node> RentChildBuffer(this Node node)
	{
		List<Node> buffer = null;
		lock (ChildBuffers)
		{
			if (ChildBuffers.Count > 0)
			{
				buffer = ChildBuffers.Pop();
			}
		}
		if (buffer == null)
		{
			buffer = new List<Node>();
		}
		int childCount = node.GetChildCount();
		for (int i = 0; i < childCount; i++)
		{
			buffer.Add(node.GetChild(i));
		}
		return buffer;
	}

	public static void ReturnChildBuffer(List<Node> buffer)
	{
		buffer.Clear();
		lock (ChildBuffers)
		{
			ChildBuffers.Push(buffer);
		}
	}

	public static bool ReturnToPool<T>(this Node node, bool removeFromParent = false) where T : Node
	{
		NodePool<T> pool = node.GetMeta(SharedConstants.PoolMetaName).As<NodePool<T>>();
		if (pool.IsValid())
		{
			return pool.Return(node as T, removeFromParent);
		}
		Log.Error($"Can't return node to pool, pool is not valid:\n{node}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_shared_code\\extensions\\GodotExtensions.cs", 229);
		return false;
	}

	public static NodePool<T> GetPool<T>(this Node node) where T : Node
	{
		return node.GetMeta(SharedConstants.PoolMetaName).As<NodePool<T>>();
	}

	public static Vector3I RoundToVector3I(this Vector3 pos)
	{
		return new Vector3I
		{
			X = Mathf.RoundToInt(pos.X),
			Y = Mathf.RoundToInt(pos.Y),
			Z = Mathf.RoundToInt(pos.Z)
		};
	}
}
