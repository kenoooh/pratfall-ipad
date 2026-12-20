using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerJourneyRecordComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public float RecordInterval = 5f;

	public List<List<(Vector4, bool)>> PositionsGraphs = new List<List<(Vector4, bool)>>();

	public List<Vector4> SpeedrunPositions = new List<Vector4>();

	private float _currentDelay;

	private float _speedrunDelay;

	private float _totalTime;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public float GetTotalTime()
	{
		return _totalTime;
	}

	public void OnStart()
	{
		GameEventBus.OnGameEventReceived += OnGameEventReceived;
		DeathComponent deathComponent = Entity.DeathComponent;
		deathComponent.OnResurrect = (Action)Delegate.Combine(deathComponent.OnResurrect, (Action)delegate
		{
			PositionsGraphs.Add(new List<(Vector4, bool)>());
		});
		DeathComponent deathComponent2 = Entity.DeathComponent;
		deathComponent2.OnDeath = (Action)Delegate.Combine(deathComponent2.OnDeath, (Action)delegate
		{
			RecordCurrentPosition();
		});
		PositionsGraphs.Add(new List<(Vector4, bool)>());
	}

	public void OnDestroy()
	{
		GameEventBus.OnGameEventReceived -= OnGameEventReceived;
	}

	private void OnGameEventReceived(GameplayTag tag, IGameEvent eventData)
	{
		if (tag == GameplayTags.Game_Restart)
		{
			PositionsGraphs.Clear();
			PositionsGraphs.Add(new List<(Vector4, bool)>());
			SpeedrunPositions.Clear();
			_currentDelay = 0f;
			_speedrunDelay = 0f;
			_totalTime = 0f;
		}
		if (tag == GameplayTags.Stats_Gameplay_Win)
		{
			RecordCurrentPosition();
		}
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		_currentDelay += (float)delta;
		_speedrunDelay += (float)delta;
		_totalTime += (float)delta;
		if (_speedrunDelay >= 1f && GameModeManager.Instance.IsValid())
		{
			_speedrunDelay--;
			if (GameModeManager.Instance.GetCurrentModeType() == GameModeType.Speedrun)
			{
				RigidBody3DEntity root = GetEntity<RigidBody3DEntity>();
				SpeedrunPositions.Add(new Vector4(root.GlobalPosition.X, root.GlobalPosition.Y, root.GlobalPosition.Z, _totalTime));
			}
		}
		if (_currentDelay >= RecordInterval)
		{
			_currentDelay -= RecordInterval;
			RecordCurrentPosition();
		}
	}

	private void RecordCurrentPosition()
	{
		if (PositionsGraphs.Count > 0)
		{
			List<(Vector4, bool)> list = PositionsGraphs[PositionsGraphs.Count - 1];
			RigidBody3DEntity root = GetEntity<RigidBody3DEntity>();
			(Vector4, bool) item = (new Vector4(root.GlobalPosition.X, root.GlobalPosition.Y, root.GlobalPosition.Z, _totalTime), root.DeathComponent.IsDead());
			list.Add(item);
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
		return ComponentType.PlayerJourneyRecordComponent;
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
