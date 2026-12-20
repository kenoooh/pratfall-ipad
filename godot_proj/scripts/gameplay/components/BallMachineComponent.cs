using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class BallMachineComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public PackedScene BallScene;

	[Export(PropertyHint.None, "")]
	public Area3D SpawnArea;

	[Export(PropertyHint.None, "")]
	public Node3D SpawnPoint;

	[Export(PropertyHint.None, "")]
	public float SpawnInterval = 3f;

	[Export(PropertyHint.None, "")]
	public int MaxBallCount = 10;

	[Export(PropertyHint.None, "")]
	public int Id;

	private float _spawnTimer;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
	}

	public void OnDestroy()
	{
	}

	public override void _Process(double delta)
	{
		_spawnTimer += (float)delta;
		if (_spawnTimer > SpawnInterval)
		{
			_spawnTimer -= SpawnInterval;
			SpawnBallIfNeeded();
		}
	}

	private void SpawnBallIfNeeded()
	{
		if (Network.LobbyManager?.LocalLobbyMember == null || !Entity.NetworkComponent.HasAuthority() || SpawnArea.GetOverlappingBodies().Count > 0)
		{
			return;
		}
		List<Node> balls = NodeInstanceRegistry.Instance.GetInstances(typeof(BallMachineSpawnedComponent));
		if (balls != null && balls.Count > 0)
		{
			int amount = 0;
			foreach (BallMachineSpawnedComponent item in balls)
			{
				if (item.Id == Id)
				{
					amount++;
				}
			}
			if (amount >= MaxBallCount)
			{
				return;
			}
		}
		Node3D ball = Network.ComponentManager.SpawnNetworkPrefab(BallScene).RootNode as Node3D;
		if (ball.IsValid())
		{
			ball.GlobalPosition = SpawnPoint.GlobalPosition;
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.BallMachineComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
