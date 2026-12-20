using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerCheckpointComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public float MinVelocity = 0.5f;

	[Export(PropertyHint.None, "")]
	public float Delay = 1f;

	private NetworkVarNetworkComponent _networkComponent = new NetworkVarNetworkComponent();

	private JobHandle _reviveJob;

	private bool _isReviving;

	private IEntity __internalEntity;

	public bool HasCheckpoint => _networkComponent.Value.IsValid();

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_networkComponent);
	}

	public void OnStart()
	{
		GameEventBus.OnGameEventReceived += OnGameEventReceived;
	}

	public void OnDestroy()
	{
		GameEventBus.OnGameEventReceived -= OnGameEventReceived;
	}

	private void OnGameEventReceived(GameplayTag tag, IGameEvent eventData)
	{
		if (tag == GameplayTags.Game_Restart && this.IsValid())
		{
			Job.Cancel(ref _reviveJob);
		}
	}

	public override void _Process(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority() || _isReviving || !Entity.DeathComponent.IsDead() || !HasCheckpoint || !(GetEntity<RigidBody3D>().LinearVelocity.LengthSquared() <= MinVelocity * MinVelocity))
		{
			return;
		}
		_isReviving = true;
		_reviveJob = WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				_isReviving = false;
				if (HasCheckpoint)
				{
					_networkComponent.Value.Entity.CheckpointStatueComponent.TriggerRevive(Entity);
					SetCheckpointComponent(null);
				}
			}
		}, Delay);
	}

	public void SetCheckpointComponent(CheckpointStatueComponent cmp)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			if (_networkComponent.Value.IsValid())
			{
				_networkComponent.Value.Entity.CheckpointStatueComponent.Unmark();
			}
			if (cmp.IsValid())
			{
				_networkComponent.Value = cmp.Entity.NetworkComponent;
				cmp.Mark();
			}
			else
			{
				_networkComponent.Value = null;
			}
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
		return ComponentType.PlayerCheckpointComponent;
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
