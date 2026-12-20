using Godot;
using Godot.Collections;

[Tool]
public partial class NoiseGraphResource : Resource
{
	private static readonly Variant ToName = new StringName("to");

	private static readonly Variant FromName = new StringName("from");

	private static readonly Variant ToSlotName = new StringName("to_slot");

	private static readonly Variant FromSlotName = new StringName("from_slot");

	[Export(PropertyHint.None, "")]
	public Array<NoiseNodeResource> Nodes { get; set; } = new Array<NoiseNodeResource>();

	[Export(PropertyHint.None, "")]
	public Array Connections { get; set; } = new Array();

	public virtual NoiseNodeResource_Master GetMasterNode()
	{
		foreach (NoiseNodeResource node in Nodes)
		{
			if (node is NoiseNodeResource_Master)
			{
				return (NoiseNodeResource_Master)node;
			}
		}
		return null;
	}

	public NoiseGraphResource CreateDuplicate()
	{
		NoiseGraphResource copy = (NoiseGraphResource)Duplicate();
		copy.Nodes = new Array<NoiseNodeResource>();
		copy.Connections = Connections;
		foreach (NoiseNodeResource node in Nodes)
		{
			copy.Nodes.Add((NoiseNodeResource)node.Duplicate(deep: true));
		}
		return copy;
	}

	public void AddNode(NoiseNodeResource node)
	{
		Nodes.Add(node);
		EmitChanged();
	}

	public void RemoveNode(string nodeId)
	{
		for (int i = 0; i < Nodes.Count; i++)
		{
			if (Nodes[i].Id == nodeId)
			{
				Nodes.RemoveAt(i--);
			}
		}
		Array toRemove = new Array();
		foreach (Variant connection in Connections)
		{
			Dictionary c = (Dictionary)connection;
			if ((string)c[FromName] == nodeId || (string)c[ToName] == nodeId)
			{
				toRemove.Add(c);
			}
		}
		foreach (Variant r in toRemove)
		{
			Connections.Remove(r);
		}
		EmitChanged();
	}

	public void AddConnection(string fromId, string fromSlot, string toId, string toSlot)
	{
		if (!DoesConnectionExist(fromId, fromSlot, toId, toSlot))
		{
			Dictionary conn = new Dictionary();
			conn[FromName] = fromId;
			conn[FromSlotName] = fromSlot;
			conn[ToName] = toId;
			conn[ToSlotName] = toSlot;
			Connections.Add(conn);
			EmitChanged();
		}
	}

	private bool DoesConnectionExist(string fromId, string fromSlot, string toId, string toSlot)
	{
		foreach (Variant connection in Connections)
		{
			Dictionary c = (Dictionary)connection;
			if ((string)c[FromName] == fromId && (string)c[FromSlotName] == fromSlot && (string)c[ToName] == toId && (string)c[ToSlotName] == toSlot)
			{
				return true;
			}
		}
		return false;
	}

	public void RemoveConnection(Dictionary conn)
	{
		Connections.Remove(conn);
		EmitChanged();
	}

	public NoiseNodeResource GetNode(string nodeId)
	{
		foreach (NoiseNodeResource node in Nodes)
		{
			if (node.Id == nodeId)
			{
				return node;
			}
		}
		return null;
	}

	public NoiseNodeResource GetConnectedNodeInput(string nodeId, int slot)
	{
		foreach (Variant connection in Connections)
		{
			Dictionary c = (Dictionary)connection;
			if ((string)c[ToName] == nodeId && (int)c[ToSlotName] == slot)
			{
				return GetNode((string)c[FromName]);
			}
		}
		return null;
	}
}
