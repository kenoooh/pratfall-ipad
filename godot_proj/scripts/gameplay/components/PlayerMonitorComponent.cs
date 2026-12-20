using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerMonitorComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public float DespawnDistance = 50f;

	[Export(PropertyHint.None, "")]
	public float CheckDelay = 10f;

	public Action OnDespawn;

	private float _currentDelay;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public static PlayerMonitorComponent SpawnMonitor(Vector3 position, Action onDespawn, float despawnDistance = 50f)
	{
		Node3DEntity playerMonitorEntity = new Node3DEntity();
		PlayerMonitorComponent monitor = new PlayerMonitorComponent();
		monitor.DespawnDistance = despawnDistance;
		playerMonitorEntity.AddChild(monitor, forceReadableName: false, InternalMode.Disabled);
		if (LevelManager.GetActiveWorldRoot(out var worldRoot))
		{
			worldRoot.AddChild(playerMonitorEntity, forceReadableName: false, InternalMode.Disabled);
		}
		playerMonitorEntity.GlobalPosition = position;
		monitor.OnDespawn = (Action)Delegate.Combine(monitor.OnDespawn, (Action)delegate
		{
			onDespawn?.Invoke();
		});
		return monitor;
	}

	public void OnDestroy()
	{
		OnDespawn?.Invoke();
	}

	public override void _Process(double delta)
	{
		_currentDelay += (float)delta;
		if (_currentDelay >= CheckDelay)
		{
			_currentDelay -= CheckDelay;
			CheckForDespawn();
		}
	}

	private void CheckForDespawn()
	{
		float minDistanceToPlayer = float.MaxValue;
		foreach (Player item in PlayerManager.Instance.GetAllPlayer())
		{
			float dist = item.GlobalPosition.DistanceSquaredTo(base.GlobalPosition);
			if (dist < minDistanceToPlayer)
			{
				minDistanceToPlayer = dist;
			}
		}
		if (minDistanceToPlayer > DespawnDistance * DespawnDistance)
		{
			GetEntity<Node3D>().QueueFree();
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
		return ComponentType.PlayerMonitorComponent;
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
