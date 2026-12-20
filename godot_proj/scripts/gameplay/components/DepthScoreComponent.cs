using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class DepthScoreComponent : Node3D, IComponent, ILifecycleHandler
{
	private float _startingDepth;

	private float _maxDepth;

	private int _lastDepth = int.MinValue;

	private int _lastRecordedDepth;

	private IEntity __internalEntity;

	public float MaxDepth => _maxDepth;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		RigidBody3D root = GetEntity<RigidBody3D>();
		_startingDepth = root.GlobalPosition.Y;
		GameEventBus.OnGameEventReceived += OnGameEventReceived;
	}

	private void OnGameEventReceived(GameplayTag tag, IGameEvent eventData)
	{
		if (tag == GameplayTags.Game_Restart)
		{
			_maxDepth = _startingDepth;
			_lastRecordedDepth = 0;
		}
	}

	public void OnDestroy()
	{
		GameEventBus.OnGameEventReceived -= OnGameEventReceived;
	}

	public override void _Process(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		RigidBody3D root = GetEntity<RigidBody3D>();
		if (root.LinearVelocity.Y > -1f && !Entity.PlayerUnconsciousComponent.IsUnconscious)
		{
			float depth = _startingDepth - root.GlobalPosition.Y;
			if (depth > _maxDepth)
			{
				_maxDepth = depth;
				GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Depth_Reached, new GameEvent<IEntity, float>(Entity, depth));
			}
		}
		int currentDepth = (int)_maxDepth;
		if (currentDepth != _lastDepth)
		{
			if (currentDepth / 50 != _lastDepth / 50)
			{
				Game.Platform.SetRichPresence("depth", $"{currentDepth / 50 * 50}");
			}
			_lastDepth = currentDepth;
		}
		if (!WorldEntity.Instance.GameHasEnded && !WorldEntity.Instance.IsHub && !Entity.PlayerUnconsciousComponent.IsUnconscious && currentDepth - _lastRecordedDepth >= 10)
		{
			GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_New_Depth, new GameEvent<IEntity, int>(Entity, currentDepth - _lastRecordedDepth));
			_lastRecordedDepth = currentDepth;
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
		return ComponentType.DepthScoreComponent;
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
