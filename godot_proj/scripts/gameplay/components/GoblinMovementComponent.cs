using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class GoblinMovementComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Vector3 RandomMovementAxisMultiplier = new Vector3(1f, 0f, 1f);

	[Export(PropertyHint.None, "")]
	public float RandomDirectionFactor = 1f;

	[Export(PropertyHint.None, "")]
	public float AwayFromPlayersFactor = 1f;

	[Export(PropertyHint.None, "")]
	public float ForceIdle = 3f;

	[Export(PropertyHint.None, "")]
	public float ForceRandom = 5f;

	[Export(PropertyHint.None, "")]
	public float ForceRunAway = 5f;

	[Export(PropertyHint.None, "")]
	public float MaxSpeedIdle = 10f;

	[Export(PropertyHint.None, "")]
	public float LookAtLerp = 10f;

	[Export(PropertyHint.None, "")]
	public float HopCooldownIdle = 5f;

	[Export(PropertyHint.None, "")]
	public float HopCooldownRandom = 2f;

	[Export(PropertyHint.None, "")]
	public float HopCooldownRunAway = 1f;

	[Export(PropertyHint.None, "")]
	public float HopFactor = 0.5f;

	[Export(PropertyHint.None, "")]
	public float PlayerCheckRange = 5f;

	[Export(PropertyHint.None, "")]
	public float MovementCheckInterval = 0.5f;

	[Export(PropertyHint.None, "")]
	public Vector2 DurationRandomMovement = new Vector2(5f, 10f);

	[Export(PropertyHint.None, "")]
	public Vector2 DurationIdleMovement = new Vector2(5f, 10f);

	[Export(PropertyHint.None, "")]
	public AudioClip AlertSound;

	[Export(PropertyHint.None, "")]
	public float DigNoProgressDuration = 6f;

	[Export(PropertyHint.None, "")]
	public float DigDownRadius = 2f;

	[Export(PropertyHint.None, "")]
	public AudioClip DigSound;

	private GoblinMovementMode _mode;

	private float _hopTimer;

	private float _movementCheckTimer;

	private float _durationUntilNextMovement;

	private float _lastMaxDepth;

	private float _noProgressDuration;

	private NetworkVarBool _isAlerted = new NetworkVarBool();

	private IEntity __internalEntity;

	public GoblinMovementMode Mode => _mode;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_isAlerted);
		_isAlerted.OnValueChanged += delegate(bool b)
		{
			if (b)
			{
				Node3D entity = GetEntity<Node3D>();
				AlertSound.Play(entity.GlobalPosition);
				Entity.HudMarkerComponent.Enabled = true;
				PlayerHudController.Instance.BossHealthBar.SetTargetEntity(Entity);
				PlayerHudController.Instance.BossHealthBar.Visible = true;
				PlayerHudController.Instance.BossHealthBar.Label.Text = Localization.EnemyGoblin;
			}
		};
		DeathComponent deathComponent = Entity.DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, (Action)delegate
		{
			ToastUIController.Instance.Show("Killed a goblin!");
		});
	}

	public void OnStart()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		PlayerHudController.Instance.BossHealthBar.Visible = false;
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 140)
		{
			DigDown(eventData.GetEvent<NetworkEventVector3>().Value);
		}
	}

	public override void _Process(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		if (_mode == GoblinMovementMode.RunAway)
		{
			Node3D root = GetEntity<Node3D>();
			if (_lastMaxDepth < 0f - root.GlobalPosition.Y)
			{
				_lastMaxDepth = 0f - root.GlobalPosition.Y;
				_noProgressDuration = 0f;
			}
			else
			{
				_noProgressDuration += (float)delta;
				if (_noProgressDuration >= DigNoProgressDuration)
				{
					_noProgressDuration = 0f;
					DigDown(root.GlobalPosition);
				}
			}
		}
		_movementCheckTimer += (float)delta;
		if (_movementCheckTimer >= MovementCheckInterval)
		{
			_movementCheckTimer = 0f;
			if (_mode != GoblinMovementMode.RunAway && IsPlayerInRange())
			{
				_mode = GoblinMovementMode.RunAway;
				_isAlerted.Value = true;
			}
		}
		_durationUntilNextMovement -= (float)delta;
		if (_durationUntilNextMovement <= 0f && _mode != GoblinMovementMode.RunAway)
		{
			if (_mode == GoblinMovementMode.Idle)
			{
				_mode = GoblinMovementMode.Random;
				_durationUntilNextMovement = (float)GD.RandRange(DurationRandomMovement.X, DurationRandomMovement.Y);
			}
			else
			{
				_mode = GoblinMovementMode.Idle;
				_durationUntilNextMovement = (float)GD.RandRange(DurationIdleMovement.X, DurationIdleMovement.Y);
			}
		}
		_hopTimer -= (float)delta;
		if (_hopTimer <= 0f)
		{
			DoHop(delta);
		}
	}

	private void DoHop(double delta)
	{
		_hopTimer = GetHopCooldown();
		RigidBody3DEntity root = GetEntity<RigidBody3DEntity>();
		Vector3 randomDirection = default(Vector3);
		randomDirection.X = (float)GD.RandRange(-1.0, 1.0) * RandomMovementAxisMultiplier.X;
		randomDirection.Y = (float)GD.RandRange(-1.0, 1.0) * RandomMovementAxisMultiplier.Y;
		randomDirection.Z = (float)GD.RandRange(-1.0, 1.0) * RandomMovementAxisMultiplier.Z;
		randomDirection = randomDirection.Normalized();
		Vector3 force = root.LinearVelocity.Normalized();
		force += randomDirection * RandomDirectionFactor;
		if (_mode == GoblinMovementMode.RunAway)
		{
			force += GetAwayFromPlayersDirection() * AwayFromPlayersFactor;
		}
		force = force.Normalized();
		force.Y = HopFactor;
		force = force.Normalized();
		force *= GetForce();
		root.ApplyCentralImpulseSafe(force);
		float maxSpeed = MaxSpeedIdle;
		if (root.LinearVelocity.LengthSquared() > maxSpeed * maxSpeed)
		{
			root.LinearVelocity = root.LinearVelocity.Normalized() * maxSpeed;
		}
		if (root.LinearVelocity.Length() > 0.01f)
		{
			Transform3D transform = Transform3D.Identity;
			transform = transform.LookingAtSafe(-root.LinearVelocity.Normalized(), Vector3.Up);
			root.GlobalBasis = root.GlobalBasis.Slerp(transform.Basis, LookAtLerp * (float)delta);
		}
	}

	private float GetHopCooldown()
	{
		if (_mode == GoblinMovementMode.Idle)
		{
			return HopCooldownIdle;
		}
		if (_mode == GoblinMovementMode.Random)
		{
			return HopCooldownRandom;
		}
		return HopCooldownRunAway;
	}

	private float GetForce()
	{
		if (_mode == GoblinMovementMode.Idle)
		{
			return ForceIdle;
		}
		if (_mode == GoblinMovementMode.Random)
		{
			return ForceRandom;
		}
		return ForceRunAway;
	}

	private Vector3 GetAwayFromPlayersDirection()
	{
		Node3D root = GetEntity<Node3D>();
		Vector3 dir = Vector3.Zero;
		int playerCount = 0;
		foreach (Player player in PlayerManager.Instance.GetAllPlayer())
		{
			Vector3 diff = root.GlobalPosition - player.GlobalPosition;
			if (diff.LengthSquared() < PlayerCheckRange * PlayerCheckRange)
			{
				dir += diff.Normalized();
				playerCount++;
			}
		}
		if (playerCount > 0)
		{
			dir /= (float)playerCount;
		}
		return dir;
	}

	private bool IsPlayerInRange()
	{
		Node3D root = GetEntity<Node3D>();
		foreach (Player player in PlayerManager.Instance.GetAllPlayer())
		{
			if ((root.GlobalPosition - player.GlobalPosition).LengthSquared() < PlayerCheckRange * PlayerCheckRange)
			{
				return true;
			}
		}
		return false;
	}

	private void DigDown(Vector3 pos)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			Entity.NetworkComponent.SendEvent(140, new NetworkEventVector3(pos), NetworkMessageSendOption.Reliable, "Constants.EventIdBatEat");
		}
		ProceduralCaveComponent.Instance.VoxelField.RaycastMaterialId(pos, Vector3.Down, out var materialId);
		ExplosionManager.Instance.DoShovel(pos, Vector3.Up, materialId, DigDownRadius, spawnChunk: false);
		DigSound.Play(pos);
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
		return ComponentType.GoblinMovementComponent;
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
