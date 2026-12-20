using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class GoblinSpawnComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public PackedScene GoblinScene;

	[Export(PropertyHint.None, "")]
	public bool Spawn = true;

	[Export(PropertyHint.None, "")]
	public float SpawnRadius = 20f;

	[Export(PropertyHint.None, "")]
	public float SpawnDepth = 10f;

	[Export(PropertyHint.None, "")]
	public Vector2 GoblinSpawnDepth = new Vector2(20f, 100f);

	[Export(PropertyHint.None, "")]
	public Vector2 GoblinRespawnDepth = new Vector2(10f, 50f);

	[Export(PropertyHint.None, "")]
	public float DespawnRange = 50f;

	private RigidBody3DEntity _goblin;

	private float _nextGoblinSpawnDepth;

	private float _checkTimer;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		_nextGoblinSpawnDepth = (float)GD.RandRange(GoblinSpawnDepth.X, GoblinSpawnDepth.Y);
	}

	public override void _Process(double delta)
	{
		if (!Spawn || !Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		_checkTimer -= (float)delta;
		if (!(_checkTimer < 0f))
		{
			return;
		}
		_checkTimer = 1f;
		if (!_goblin.IsValid())
		{
			Player player = GetFurthestPlayer();
			if (player != null && player.GlobalPosition.Y < 0f - _nextGoblinSpawnDepth)
			{
				TriggerGoblin();
			}
		}
		else if (GetClosestPlayerDistance() > DespawnRange)
		{
			DespawnGoblin();
		}
	}

	private void DespawnGoblin()
	{
		bool respawn = true;
		if (_goblin.GoblinMovementComponent.Mode == GoblinMovementMode.RunAway)
		{
			respawn = false;
		}
		_goblin.QueueFree();
		if (respawn)
		{
			Player furthestPlayer = GetFurthestPlayer();
			_nextGoblinSpawnDepth = 0f - furthestPlayer.GlobalPosition.Y + (float)GD.RandRange(GoblinRespawnDepth.X, GoblinRespawnDepth.Y);
		}
		else
		{
			_nextGoblinSpawnDepth = float.MaxValue;
		}
	}

	[DebugAction("Goblin")]
	private void TriggerGoblin()
	{
		if (!_goblin.IsValid() && GetRandomPositionAroundPlayers(out var pos))
		{
			SpawnGoblin(pos);
		}
	}

	[DebugAction("Goblin")]
	private void KillGoblin()
	{
		if (_goblin.IsValid())
		{
			_goblin.QueueFree();
			_nextGoblinSpawnDepth = float.MaxValue;
		}
	}

	private void SpawnGoblin(Vector3 pos)
	{
		(_goblin = Network.ComponentManager.SpawnNetworkPrefab(GoblinScene).RootNode as RigidBody3DEntity).GlobalPosition = pos;
		ExplosionManager.Instance.DoShovel(pos, Vector3.Up, 0, 2f, spawnChunk: false);
		DeathComponent deathComponent = _goblin.DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, (Action)delegate
		{
			if (this.IsValid())
			{
				_nextGoblinSpawnDepth = float.MaxValue;
			}
		});
	}

	private bool GetRandomPositionAroundPlayers(out Vector3 pos)
	{
		Player player = GetFurthestPlayer();
		for (int i = 0; i < 10; i++)
		{
			pos = player.GlobalPosition + new Vector3(0f, 0f - SpawnDepth, 0f);
			pos += Basis.FromEuler(new Vector3(0f, GD.RandRange(0, 360), 0f), EulerOrder.Yxz) * new Vector3(SpawnRadius, 0f, 0f);
			if (ProceduralCaveComponent.Instance.VoxelField.GetVoxelAtWorldPosition(pos).density > 0f)
			{
				return true;
			}
		}
		pos = Vector3.Zero;
		return false;
	}

	private Player GetFurthestPlayer()
	{
		Player player = null;
		float maxDist = 0f;
		foreach (Player p in PlayerManager.Instance.GetAllPlayer())
		{
			if (0f - p.GlobalPosition.Y > maxDist)
			{
				maxDist = 0f - p.GlobalPosition.Y;
				player = p;
			}
		}
		return player;
	}

	private float GetClosestPlayerDistance()
	{
		float minDist = float.MaxValue;
		foreach (Player item in PlayerManager.Instance.GetAllPlayer())
		{
			float distance = item.GlobalPosition.DistanceTo(_goblin.GlobalPosition);
			if (distance < minDist)
			{
				minDist = distance;
			}
		}
		return minDist;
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
		return ComponentType.GoblinSpawnComponent;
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
