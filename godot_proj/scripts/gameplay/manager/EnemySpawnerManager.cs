using System.Collections.Generic;
using Godot;

[GlobalClass]
public partial class EnemySpawnerManager : Node
{
	private int _currentIndex;

	public override void _Process(double delta)
	{
		if (!NodeInstanceRegistry.Instance.IsValid())
		{
			return;
		}
		List<Node> instances = NodeInstanceRegistry.Instance.GetInstances(typeof(EnemySpawnerComponent));
		if (instances != null && instances.Count != 0)
		{
			_currentIndex %= instances.Count;
			if (_currentIndex < instances.Count)
			{
				((EnemySpawnerComponent)instances[_currentIndex]).UpdateSpawner();
			}
			_currentIndex = (_currentIndex + 1) % instances.Count;
		}
	}
}
