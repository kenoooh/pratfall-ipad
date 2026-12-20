using System;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class EnemySpawnerComponent : Node, IComponent
{
	[Export(PropertyHint.None, "")]
	public PackedScene EnemyScene;

	[Export(PropertyHint.None, "")]
	public float MinDistanceToPlayer = 20f;

	[Export(PropertyHint.None, "")]
	public Node3D SpawnPoint;

	private Node3D _spawnedEnemy;

	private bool _hasSpawnedEnemy;

	private bool _isSpawningEnemy;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _EnterTree()
	{
		RegisterComponent();
		if (Entity.NetworkComponent.HasAuthority())
		{
			NodeInstanceRegistry.Instance.RegisterNode(this);
		}
	}

	public override void _ExitTree()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			NodeInstanceRegistry.Instance.UnregisterNode(this);
		}
	}

	public void UpdateSpawner()
	{
		Node3D root = GetEntity<Node3D>();
		if (!_hasSpawnedEnemy && !_isSpawningEnemy && PhysicsHelper.GetClosestPlayer(root.GlobalPosition, MinDistanceToPlayer, out var _).IsValid())
		{
			SpawnEnemy();
		}
		if (_hasSpawnedEnemy && !_spawnedEnemy.IsValid())
		{
			root.QueueFree();
		}
	}

	private void SpawnEnemy()
	{
		_isSpawningEnemy = true;
		BudgetWorker.Instance.Enqueue(delegate
		{
			if (this.IsValid())
			{
				_isSpawningEnemy = false;
				_hasSpawnedEnemy = true;
				_spawnedEnemy = Network.ComponentManager.SpawnNetworkPrefab(EnemyScene).RootNode as Node3D;
				_spawnedEnemy.GlobalPosition = SpawnPoint.GlobalPosition;
				DeathComponent deathComponent = (_spawnedEnemy as IEntity).DeathComponent;
				deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, (Action)delegate
				{
					if (this.IsValid())
					{
						_hasSpawnedEnemy = false;
						Entity.ChunkEntityComponent.MarkDead();
						GetEntity<Node3D>().QueueFree();
					}
				});
				Entity.ChunkEntityComponent.UnRegister();
			}
		});
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.EnemySpawnerComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
