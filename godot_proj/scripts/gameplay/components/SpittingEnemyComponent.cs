using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class SpittingEnemyComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Node3D LookParent;

	[Export(PropertyHint.None, "")]
	public float AggroRadius = 15f;

	[Export(PropertyHint.None, "")]
	public float AggroCheckInterval = 1f;

	[Export(PropertyHint.None, "")]
	public float ShootInterval = 1f;

	[Export(PropertyHint.None, "")]
	public float ShootPower = 10f;

	[Export(PropertyHint.None, "")]
	public float ShootDelay = 3f;

	[Export(PropertyHint.None, "")]
	public PackedScene ProjectileScene;

	[Export(PropertyHint.None, "")]
	public Node3D ProjectileOrigin;

	[Export(PropertyHint.None, "")]
	public AudioClip ShootAudio;

	[Export(PropertyHint.None, "")]
	public AudioClip AlertAudio;

	[Export(PropertyHint.None, "")]
	public Node3D AggroVisual;

	private float _aggroTimer;

	private float _shootTimer;

	private Player _target;

	private NetworkVarBool _hasTarget = new NetworkVarBool();

	private NetworkVarVector3 _rotation = new NetworkVarVector3();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		Entity.NetworkComponent.RegisterVar(_hasTarget);
		Entity.NetworkComponent.RegisterVar(_rotation);
		_hasTarget.OnValueChanged += delegate(bool b)
		{
			AggroVisual.Visible = b;
		};
		_rotation.OnRemoteValueChanged += delegate(Vector3 rotation)
		{
			LookParent.GlobalRotation = rotation;
		};
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 126)
		{
			Shoot();
		}
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public override void _Process(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		_aggroTimer += (float)delta;
		if (_aggroTimer >= AggroCheckInterval)
		{
			_aggroTimer = 0f;
			UpdateTarget();
		}
		bool hasValidTarget = IsValidPlayer(_target);
		_hasTarget.Value = hasValidTarget;
		if (hasValidTarget)
		{
			LookAtTarget();
			_shootTimer += (float)delta;
			if (_shootTimer >= ShootInterval)
			{
				_shootTimer -= ShootInterval;
				Shoot();
			}
		}
		else
		{
			_shootTimer = 0f - ShootDelay;
		}
	}

	private bool CanSeeTarget(Player player)
	{
		Node3D root = GetEntity<Node3D>();
		Vector3 targetPos = player.GlobalPosition + Vector3.Up * player.PlayerHeight * 0.5f;
		if (root.GlobalBasis.Y.Dot((targetPos - ProjectileOrigin.GlobalPosition).Normalized()) < 0f)
		{
			return false;
		}
		if (PhysicsHelper.RaycastGround(root.GetWorld3D().DirectSpaceState, ProjectileOrigin.GlobalPosition, targetPos, out var _, out var _, out var _))
		{
			return false;
		}
		return true;
	}

	private void Shoot()
	{
		Node3D root = GetEntity<Node3D>();
		if (!Entity.NetworkComponent.HasAuthority() || CanSeeTarget(_target))
		{
			ShootAudio.Play(ProjectileOrigin.GlobalPosition);
			if (Entity.NetworkComponent.HasAuthority())
			{
				Entity.NetworkComponent.SendEvent(126, default(NetworkEvent), NetworkMessageSendOption.Reliable, "Constants.EventIdEnemySpit");
				RigidBody3DEntity obj = Network.ComponentManager.SpawnNetworkPrefab(ProjectileScene).RootNode as RigidBody3DEntity;
				obj.GlobalPosition = ProjectileOrigin.GlobalPosition;
				obj.AddCollisionExceptionWith(root);
				obj.LookAtSafe(GetTargetPosition(), Vector3.Up);
				obj.LinearVelocity = -obj.GlobalBasis.Z * ShootPower;
			}
		}
	}

	private void LookAtTarget()
	{
		LookParent.LookAtSafe(GetTargetPosition(), Vector3.Up);
		_rotation.Value = LookParent.GlobalRotation;
	}

	private bool IsValidPlayer(Player player, bool lineOfSight = false)
	{
		if (!player.IsValid())
		{
			return false;
		}
		if (player.DeathComponent.IsDead())
		{
			return false;
		}
		if (lineOfSight && !CanSeeTarget(player))
		{
			return false;
		}
		return true;
	}

	private Vector3 GetTargetPosition()
	{
		if (_target.IsValid())
		{
			return _target.GlobalPosition + Vector3.Up * _target.PlayerHeight * 0.5f;
		}
		return Vector3.Zero;
	}

	private void UpdateTarget()
	{
		bool wasValid = IsValidPlayer(_target);
		Player newTarget = GetClosestPlayer(out var sqrDistance);
		if (newTarget != null && sqrDistance < AggroRadius * AggroRadius)
		{
			_target = newTarget;
			if (IsValidPlayer(_target) && !wasValid)
			{
				AlertAudio.Play(ProjectileOrigin.GlobalPosition);
			}
		}
		else
		{
			_target = null;
		}
	}

	private Player GetClosestPlayer(out float sqrDistance)
	{
		Node3D root = GetEntity<Node3D>();
		float dist = float.MaxValue;
		Player closest = null;
		foreach (Player player in PlayerManager.Instance.GetAllPlayer())
		{
			if (IsValidPlayer(player, lineOfSight: true))
			{
				float d = player.GlobalPosition.DistanceSquaredTo(root.GlobalPosition);
				if (d < dist)
				{
					dist = d;
					closest = player;
				}
			}
		}
		sqrDistance = dist;
		return closest;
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
		return ComponentType.SpittingEnemyComponent;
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
