using System.Collections.Generic;
using Godot;

[GlobalClass]
public partial class DespawnWhenTooFarAwayManager : Node
{
	private int _currentIndex;

	public override void _Process(double delta)
	{
		if (!NodeInstanceRegistry.Instance.IsValid())
		{
			return;
		}
		List<Node> instances = NodeInstanceRegistry.Instance.GetInstances(typeof(DespawnWhenTooFarAwayComponent));
		if (instances != null && instances.Count != 0)
		{
			_currentIndex %= instances.Count;
			if (_currentIndex < instances.Count)
			{
				((DespawnWhenTooFarAwayComponent)instances[_currentIndex]).CheckForDespawn();
			}
			_currentIndex = (_currentIndex + 1) % instances.Count;
		}
	}
}
