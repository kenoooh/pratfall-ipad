using System;
using Godot;

public partial class NodeCounter<T> : Node where T : Node
{
	public static NodeCounter<T> Instance;

	public int Current { get; private set; }

	public int Count { get; private set; }

	public int Peak { get; private set; }

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
		GetTree().NodeAdded += OnNodeAdded;
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		GetTree().NodeAdded -= OnNodeAdded;
	}

	private void OnNodeAdded(Node node)
	{
		Type nodeType = node.GetType();
		if (!(nodeType != typeof(T)) || nodeType.IsSubclassOf(typeof(T)))
		{
			Count++;
			Current++;
			if (Current > Peak)
			{
				Peak = Current;
			}
			node.TreeExiting += delegate
			{
				Current--;
			};
		}
	}
}
