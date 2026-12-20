using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class BatEatComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public AudioClip EatSound;

	[Export(PropertyHint.None, "")]
	public AudioClip BreakSound;

	[Export(PropertyHint.None, "")]
	public float EatDelay = 1f;

	[Export(PropertyHint.None, "")]
	public float EatRadius = 1.5f;

	[Export(PropertyHint.None, "")]
	public float MinDistanceToTarget = 0.6f;

	[Export(PropertyHint.None, "")]
	public float EatCooldown = 2f;

	private double _lastEatTime;

	private Vector3 targetEatPosition;

	private NetworkVarBool _isEating = new NetworkVarBool();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_isEating);
		_isEating.OnValueChanged += delegate(bool b)
		{
			if (b)
			{
				RigidBody3DEntity entity = GetEntity<RigidBody3DEntity>();
				EatSound.Play(entity.GlobalPosition);
			}
			Entity.BatFlyingMovementComponent.AllowMoreDamageCloseRange = !b;
		};
		DeathComponent deathComponent = Entity.DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, (Action)delegate
		{
			GetEntity<RigidBody3DEntity>().Freeze = false;
		});
		BatFlyingMovementComponent batFlyingMovementComponent = Entity.BatFlyingMovementComponent;
		batFlyingMovementComponent.ShouldFollowTarget = (Func<bool>)Delegate.Combine(batFlyingMovementComponent.ShouldFollowTarget, (Func<bool>)(() => CanBite()));
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private bool CanBite()
	{
		return (double)Time.GetTicksMsec() - _lastEatTime > (double)(EatCooldown * 1000f);
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 140)
		{
			RigidBody3DEntity root = GetEntity<RigidBody3DEntity>();
			BreakSound.Play(root.GlobalPosition);
		}
	}

	public void OnStart()
	{
		BatFlyingMovementComponent batFlyingMovementComponent = Entity.BatFlyingMovementComponent;
		batFlyingMovementComponent.OnTargetChange = (Action<Node3D>)Delegate.Combine(batFlyingMovementComponent.OnTargetChange, new Action<Node3D>(OnTargetChange));
		BatFlyingMovementComponent batFlyingMovementComponent2 = Entity.BatFlyingMovementComponent;
		batFlyingMovementComponent2.IsValidTarget = (Func<Node3D, bool>)Delegate.Combine(batFlyingMovementComponent2.IsValidTarget, (Func<Node3D, bool>)((Node3D node3D) => node3D is Player player && player.FirstPersonMovementComponent.IsGrounded));
		BatFlyingMovementComponent batFlyingMovementComponent3 = Entity.BatFlyingMovementComponent;
		batFlyingMovementComponent3.OnGetTargetPosition = (Func<Node3D, Vector3>)Delegate.Combine(batFlyingMovementComponent3.OnGetTargetPosition, (Func<Node3D, Vector3>)((Node3D node) => targetEatPosition));
	}

	public override void _Process(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority() || PlayerManager.Instance.AreAllPlayersPaused)
		{
			return;
		}
		if (Entity.BatFlyingMovementComponent.HasTarget && Entity.BatFlyingMovementComponent.Target is Player player && player.IsValid() && player.FirstPersonMovementComponent.IsValid() && player.FirstPersonMovementComponent.IsGrounded)
		{
			targetEatPosition = player.GlobalPosition;
		}
		RigidBody3DEntity root = GetEntity<RigidBody3DEntity>();
		if (!Entity.BatFlyingMovementComponent.HasTarget || _isEating.Value || !CanBite() || !(root.GlobalPosition.DistanceSquaredTo(targetEatPosition) < MinDistanceToTarget * MinDistanceToTarget))
		{
			return;
		}
		_isEating.Value = true;
		Entity.BatFlyingMovementComponent.MovementEnabled = false;
		root.Freeze = true;
		RigidBody3DEntity eatingRoot = root;
		WaitJob.Create(delegate
		{
			if (eatingRoot.IsValid() && !Entity.DeathComponent.IsDead())
			{
				Eat();
			}
		}, EatDelay);
	}

	private void Eat()
	{
		RigidBody3DEntity root = GetEntity<RigidBody3DEntity>();
		_isEating.Value = false;
		Entity.BatFlyingMovementComponent.MovementEnabled = true;
		root.Freeze = false;
		_lastEatTime = Time.GetTicksMsec();
		Entity.NetworkComponent.SendEvent(140, default(NetworkEvent), NetworkMessageSendOption.Reliable, "Constants.EventIdBatEat");
		BreakSound.Play(root.GlobalPosition);
		ProceduralCaveComponent.Instance.VoxelField.RaycastMaterialId(root.GlobalPosition, Vector3.Down, out var materialId);
		ExplosionManager.Instance.DoShovel(root.GlobalPosition, Vector3.Up, materialId, EatRadius, spawnChunk: false);
	}

	private void OnTargetChange(Node3D obj)
	{
		if (obj.IsValid())
		{
			targetEatPosition = obj.GlobalPosition;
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
		return ComponentType.BatEatComponent;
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
