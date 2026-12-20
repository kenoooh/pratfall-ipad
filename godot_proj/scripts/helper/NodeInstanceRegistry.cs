using System;
using System.Collections.Generic;
using Godot;

[GlobalClass]
public partial class NodeInstanceRegistry : Node
{
	public static NodeInstanceRegistry Instance;

	private Dictionary<Type, List<Node>> _instancesDict = new Dictionary<Type, List<Node>>(16);

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
	}

	public void RegisterNode(Node node)
	{
		Type type = node.GetType();
		if (!_instancesDict.TryGetValue(type, out var nodes))
		{
			nodes = new List<Node>();
			_instancesDict[type] = nodes;
		}
		nodes.Add(node);
	}

	public void UnregisterNode(Node node)
	{
		if (_instancesDict.TryGetValue(node.GetType(), out var nodes))
		{
			nodes.Remove(node);
		}
	}

	public List<Node> GetInstances(Type type)
	{
		if (!_instancesDict.TryGetValue(type, out var nodes))
		{
			nodes = new List<Node>();
			_instancesDict[type] = nodes;
		}
		return nodes;
	}

	public void GetInstances<T>(Action<T> callback) where T : Node
	{
		if (!_instancesDict.TryGetValue(typeof(T), out var nodes))
		{
			return;
		}
		foreach (Node node in nodes)
		{
			callback((T)node);
		}
	}

	public Dictionary<Type, List<Node>> GetInstancesDict()
	{
		return _instancesDict;
	}
}
