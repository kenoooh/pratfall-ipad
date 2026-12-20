using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Godot.Collections;

[Tool]
public partial class NoiseGraphEditor : Control
{
	private GraphEdit graphEdit;

	private NoiseGraphResource currentResource;

	private VBoxContainer toolbar;

	private OptionButton _typeSelect;

	private Type[] _nodeTypes = new Type[17]
	{
		typeof(NoiseNodeResource_Master),
		typeof(NoiseNodeResource_MasterSelect),
		typeof(NoiseNodeResource_Noise),
		typeof(NoiseNodeResource_Combine),
		typeof(NoiseNodeResource_Multiply),
		typeof(NoiseNodeResource_Const),
		typeof(NoiseNodeResource_Abs),
		typeof(NoiseNodeResource_Remap),
		typeof(NoiseNodeResource_Mask),
		typeof(NoiseNodeResource_Clamp),
		typeof(NoiseNodeResource_Select),
		typeof(NoiseNodeResource_Coordinate),
		typeof(NoiseNodeResource_SetMaterial),
		typeof(NoiseNodeResource_Lerp),
		typeof(NoiseNodeResource_Cache),
		typeof(NoiseNodeResource_Blend),
		typeof(NoiseNodeResource_Floor)
	};

	private System.Collections.Generic.Dictionary<NoiseNodeResource, GraphNode> _nodes = new System.Collections.Generic.Dictionary<NoiseNodeResource, GraphNode>();

	private int _currentSeed;

	public override void _Ready()
	{
		base.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		base.SizeFlagsVertical = SizeFlags.ExpandFill;
		HBoxContainer h = new HBoxContainer();
		h.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		h.SizeFlagsVertical = SizeFlags.ExpandFill;
		AddChild(h, forceReadableName: false, InternalMode.Disabled);
		toolbar = new VBoxContainer();
		toolbar.CustomMinimumSize = new Vector2(200f, 0f);
		toolbar.SizeFlagsVertical = SizeFlags.ExpandFill;
		h.AddChild(toolbar, forceReadableName: false, InternalMode.Disabled);
		Button reloadBtn = new Button
		{
			Text = "Reload"
		};
		reloadBtn.Pressed += RebuildGraphFromResource;
		toolbar.AddChild(reloadBtn, forceReadableName: false, InternalMode.Disabled);
		Label addLabel = new Label
		{
			Text = "Add node:"
		};
		toolbar.AddChild(addLabel, forceReadableName: false, InternalMode.Disabled);
		_typeSelect = new OptionButton();
		Type[] nodeTypes = _nodeTypes;
		foreach (Type t in nodeTypes)
		{
			_typeSelect.AddItem(t.Name);
		}
		toolbar.AddChild(_typeSelect, forceReadableName: false, InternalMode.Disabled);
		Button addBtn = new Button
		{
			Text = "Add"
		};
		addBtn.Pressed += OnAddNodePressed;
		toolbar.AddChild(addBtn, forceReadableName: false, InternalMode.Disabled);
		Button saveBtn = new Button
		{
			Text = "Save Resource"
		};
		saveBtn.Pressed += OnSavePressed;
		toolbar.AddChild(saveBtn, forceReadableName: false, InternalMode.Disabled);
		Control spacer = new Control();
		spacer.SetVSizeFlags(SizeFlags.ExpandFill);
		toolbar.AddChild(spacer, forceReadableName: false, InternalMode.Disabled);
		graphEdit = new GraphEdit();
		graphEdit.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		graphEdit.SizeFlagsVertical = SizeFlags.ExpandFill;
		graphEdit.Visible = true;
		graphEdit.Connect("connection_request", new Callable(this, "OnConnectionRequest"));
		graphEdit.Connect("disconnection_request", new Callable(this, "OnDisconnectionRequest"));
		graphEdit.RightDisconnects = true;
		h.AddChild(graphEdit, forceReadableName: false, InternalMode.Disabled);
		graphEdit.Owner = null;
		ColorRect bg = new ColorRect();
		bg.Color = new Color(0f, 0f, 0f, 0.03f);
		bg.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		bg.SizeFlagsVertical = SizeFlags.ExpandFill;
		graphEdit.AddChild(bg, forceReadableName: false, InternalMode.Disabled);
		graphEdit.GuiInput += OnGraphEditGuiInput;
	}

	private void OnGraphEditGuiInput(InputEvent ev)
	{
		if (ev is InputEventKey { Pressed: not false } keyEv && keyEv.Keycode == Key.Delete && _nodes.Count > 0)
		{
			KeyValuePair<NoiseNodeResource, GraphNode> gnode = _nodes.First((KeyValuePair<NoiseNodeResource, GraphNode> n) => n.Value.Selected);
			if (gnode.Value != null)
			{
				DeleteNode(gnode.Key);
			}
		}
	}

	private void AddNodeAtPosition(string typeName, Vector2 position)
	{
		if (currentResource == null)
		{
			return;
		}
		Type nodeType = _nodeTypes.FirstOrDefault((Type t) => t.Name == typeName);
		if (!(nodeType == null))
		{
			try
			{
				NoiseNodeResource node = (NoiseNodeResource)Activator.CreateInstance(nodeType);
				node.Position = position;
				currentResource.AddNode(node);
			}
			catch
			{
				GD.PrintErr("Failed to create node of type: " + typeName);
			}
			RebuildGraphFromResource();
		}
	}

	public void EditResource(NoiseGraphResource resource)
	{
		graphEdit.CustomMinimumSize = new Vector2(GetRect().Size.X - toolbar.Size.X, GetRect().Size.Y);
		currentResource = resource;
		RebuildGraphFromResource();
	}

	private void RebuildGraphFromResource()
	{
		if (graphEdit == null)
		{
			return;
		}
		_currentSeed = (int)GD.Randi();
		graphEdit.ClearConnections();
		_nodes.Clear();
		for (int i = graphEdit.GetChildCount() - 1; i >= 0; i--)
		{
			Node ch = graphEdit.GetChild(i);
			if (ch is GraphNode)
			{
				ch.QueueFree();
				graphEdit.RemoveChild(ch);
			}
		}
		if (currentResource == null)
		{
			return;
		}
		int idx = 0;
		foreach (NoiseNodeResource nres in currentResource.Nodes)
		{
			GraphNode gnode = new GraphNode();
			gnode.Name = nres.Id;
			gnode.Title = nres.TypeName;
			Vector2 pos = nres.Position;
			if (pos == Vector2.Zero)
			{
				pos = new Vector2(150 * idx, 100 * idx);
			}
			gnode.SetPositionOffset(pos);
			gnode.UpdateMinimumSize();
			nres.SetupGraphNode(gnode, graphEdit, currentResource, _currentSeed);
			graphEdit.AddChild(gnode, forceReadableName: false, InternalMode.Disabled);
			_nodes.Add(nres, gnode);
			gnode.PositionOffsetChanged += GnodeOnPositionOffsetChanged;
			gnode.NodeSelected += GnodeOnNodeSelected;
			idx++;
		}
		foreach (Variant connection in currentResource.Connections)
		{
			Dictionary c = (Dictionary)connection;
			string from = (string)c["from"];
			string to = (string)c["to"];
			bool fromFound = false;
			bool toFound = false;
			foreach (Node child in graphEdit.GetChildren())
			{
				if (child is GraphNode gn)
				{
					if (gn.Name == (StringName)from)
					{
						fromFound = true;
					}
					if (gn.Name == (StringName)to)
					{
						toFound = true;
					}
				}
			}
			if (fromFound && toFound)
			{
				graphEdit.ConnectNode(from, (int)c["from_slot"], to, (int)c["to_slot"]);
			}
		}
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		foreach (KeyValuePair<NoiseNodeResource, GraphNode> node in _nodes)
		{
			node.Key.Update(delta);
		}
	}

	private void GnodeOnNodeSelected()
	{
		if (_nodes.Count != 0)
		{
			_nodes.First((KeyValuePair<NoiseNodeResource, GraphNode> n) => n.Value.Selected);
		}
	}

	private void GnodeOnPositionOffsetChanged()
	{
		foreach (KeyValuePair<NoiseNodeResource, GraphNode> graphNode in _nodes)
		{
			graphNode.Key.Position = graphNode.Value.PositionOffset;
		}
	}

	private void OnAddNodePressed()
	{
		string type = _typeSelect.GetItemText(_typeSelect.Selected);
		if (currentResource == null)
		{
			return;
		}
		Type nodeType = typeof(NoiseNodeResource);
		Type[] nodeTypes = _nodeTypes;
		foreach (Type t in nodeTypes)
		{
			if (t.Name == type)
			{
				nodeType = t;
				break;
			}
		}
		try
		{
			NoiseNodeResource node = (NoiseNodeResource)Activator.CreateInstance(nodeType);
			node.Position = graphEdit.ScrollOffset + graphEdit.Size * 0.5f;
			currentResource.AddNode(node);
		}
		catch
		{
			GD.PrintErr("Failed to create node of type: " + type);
		}
		RebuildGraphFromResource();
	}

	private void OnSavePressed()
	{
		if (currentResource != null)
		{
			ResourceSaver.Save(currentResource, currentResource.ResourcePath, ResourceSaver.SaverFlags.None);
			GD.Print("Saved resource: " + currentResource.ResourcePath);
		}
	}

	private void OnConnectionRequest(string fromNode, int fromSlot, string toNode, int toSlot)
	{
		if (currentResource != null)
		{
			currentResource.AddConnection(fromNode, fromSlot.ToString(), toNode, toSlot.ToString());
			graphEdit.ConnectNode(fromNode, fromSlot, toNode, toSlot);
		}
	}

	private void OnDisconnectionRequest(string fromNode, int fromSlot, string toNode, int toSlot)
	{
		if (currentResource == null)
		{
			return;
		}
		Dictionary found = null;
		foreach (Variant connection in currentResource.Connections)
		{
			Dictionary c = (Dictionary)connection;
			if ((string)c["from"] == fromNode && (string)c["to"] == toNode)
			{
				found = c;
				break;
			}
		}
		if (found != null)
		{
			currentResource.RemoveConnection(found);
		}
		graphEdit.DisconnectNode(fromNode, fromSlot, toNode, toSlot);
	}

	private void DeleteNode(NoiseNodeResource nodeResource)
	{
		if (nodeResource != null && _nodes.ContainsKey(nodeResource))
		{
			_nodes[nodeResource].QueueFree();
			_nodes.Remove(nodeResource);
			currentResource.RemoveNode(nodeResource.Id);
			GD.Print("Deleted node: " + nodeResource.Id);
			RebuildGraphFromResource();
		}
	}
}
