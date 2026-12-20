using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class BatFlyingMovementComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public float Force = 1f;

	[Export(PropertyHint.None, "")]
	public bool MovementEnabled = true;

	[Export(PropertyHint.None, "")]
	public bool CanLooseTarget = true;

	[Export(PropertyHint.None, "")]
	public float MaxSpeedIdle = 1f;

	[Export(PropertyHint.None, "")]
	public float MaxSpeedAggro = 2f;

	[Export(PropertyHint.None, "")]
	public Vector3 RandomMovementAxisMultiplier = new Vector3(1f, 0.2f, 1f);

	[Export(PropertyHint.None, "")]
	public float RandomDirectionFactor = 2f;

	[Export(PropertyHint.None, "")]
	public float TargetingFactor = 2f;

	[Export(PropertyHint.None, "")]
	public float LooseTargetDistance = 10f;

	[Export(PropertyHint.None, "")]
	public float AggroDistance = 4f;

	[Export(PropertyHint.None, "")]
	public float AggroCheckInterval = 1f;

	[Export(PropertyHint.None, "")]
	public float HitKnockbackForce = 20f;

	[Export(PropertyHint.None, "")]
	public float KnockbackStunDuration = 0.5f;

	[Export(PropertyHint.None, "")]
	public float HitWithObjectStunDuration = 1f;

	[Export(PropertyHint.None, "")]
	public AudioClip BarkSound;

	[Export(PropertyHint.None, "")]
	public AudioClip AggroSound;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D AggroParticles;

	[Export(PropertyHint.None, "")]
	public Vector2 BarkDelay = new Vector2(3f, 8f);

	[Export(PropertyHint.None, "")]
	public AnimationPlayer AnimationPlayer;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D FlyingAudioPlayer;

	[Export(PropertyHint.None, "")]
	public float AnimationScaleIdle = 2f;

	[Export(PropertyHint.None, "")]
	public float AnimationScaleAggro = 3f;

	[Export(PropertyHint.None, "")]
	public float LookAtLerp = 10f;

	[Export(PropertyHint.None, "")]
	public BatFlyingMode FlyingMode;

	[Export(PropertyHint.None, "")]
	public AudioClip HitWithPickaxeSound;

	[Export(PropertyHint.None, "")]
	public PackedScene HitParticleScene;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D[] Meshes;

	[Export(PropertyHint.None, "")]
	public Material Material;

	[Export(PropertyHint.None, "")]
	public float HitFlashDuration = 0.2f;

	[Export(PropertyHint.None, "")]
	public ushort DamageOnHitWithObject = 20;

	[Export(PropertyHint.None, "")]
	public StringName FlyingAnimationName = new StringName("Flying");

	[Export(PropertyHint.None, "")]
	public float DamageFallCloseRange = 60f;

	[Export(PropertyHint.None, "")]
	public float DistanceToEnableMovement = 20f;

	public Action<Node3D> OnTargetChange;

	public Func<Node3D, bool> IsValidTarget;

	public Func<Node3D, Vector3> OnGetTargetPosition;

	public Func<bool> ShouldFollowTarget;

	public bool AllowMoreDamageCloseRange = true;

	public Node3D TargetNode;

	private float _aggroCheckTimer;

	private float _barkTimer;

	private bool _movementWasEnabled;

	private bool _isStunned;

	private JobHandle _stunJob;

	private static StringName HitFlashMixShaderParam = new StringName("hit_flash_mix");

	private static StringName HangAnimation = new StringName("Hang");

	private readonly NetworkVarBool _hasTarget = new NetworkVarBool();

	private readonly NetworkVarBool _playFlyingAnimation = new NetworkVarBool();

	private ShaderMaterial _instancedMaterial;

	private double _lastHitTime = -100.0;

	private float _playerDistanceCheckTimer;

	private bool _isTooFarAwayFromPlayers;

	private IEntity __internalEntity;

	public bool HasTarget => _hasTarget.Value;

	public Node3D Target => TargetNode;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		_instancedMaterial = (ShaderMaterial)Material.Duplicate();
		MeshInstance3D[] meshes = Meshes;
		for (int i = 0; i < meshes.Length; i++)
		{
			meshes[i].SetMaterialOverlay(_instancedMaterial);
		}
		Entity.NetworkComponent.RegisterVar(_hasTarget);
		Entity.NetworkComponent.RegisterVar(_playFlyingAnimation);
		_hasTarget.OnValueChanged += delegate(bool b)
		{
			AnimationPlayer.SpeedScale = (b ? AnimationScaleAggro : AnimationScaleIdle);
			if (b)
			{
				Node3D entity = GetEntity<Node3D>();
				AggroSound.Play(entity.GlobalPosition);
				AggroParticles.Emitting = true;
			}
		};
		PickaxeHittableComponent pickaxeHittableComponent = Entity.PickaxeHittableComponent;
		pickaxeHittableComponent.OnHit = (Action<Vector3, IEntity>)Delegate.Combine(pickaxeHittableComponent.OnHit, (Action<Vector3, IEntity>)delegate(Vector3 hitPoint, IEntity player)
		{
			if (player.NetworkComponent.HasAuthority())
			{
				Vector3 z = player.InteractableHolderComponent.HoldTransform.GlobalTransform.Basis.Z;
				Entity.NetworkComponent.SendEvent(143, new NetworkBatKnockbackEvent(z, player.NetworkComponent.NetworkId), NetworkMessageSendOption.Reliable, "Constants.EventIdKnockBat");
				HandlePickaxeHit(z, player.NetworkComponent, kill: false);
			}
		});
		DeathComponent deathComponent = Entity.DeathComponent;
		deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, (Action)delegate
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				DisableMovement();
			}
			AnimationPlayer.Play(HangAnimation);
		});
		HitPointsComponent hitPointsComponent = Entity.HitPointsComponent;
		hitPointsComponent.OnHitPointsChange = (Action<ushort, NetworkComponent>)Delegate.Combine(hitPointsComponent.OnHitPointsChange, (Action<ushort, NetworkComponent>)delegate
		{
			_lastHitTime = Time.GetTicksMsec();
		});
		_playFlyingAnimation.OnValueChanged += delegate(bool b)
		{
			if (b)
			{
				AnimationPlayer.Play(FlyingAnimationName);
			}
			else if (Entity.DeathComponent.IsDead())
			{
				AnimationPlayer.Play(HangAnimation);
			}
			else
			{
				AnimationPlayer.Stop();
			}
			if (b && !FlyingAudioPlayer.IsPlaying())
			{
				FlyingAudioPlayer.Play();
			}
			else if (!b && FlyingAudioPlayer.IsPlaying())
			{
				FlyingAudioPlayer.Stop();
			}
		};
		_barkTimer = (float)GD.RandRange(BarkDelay.X, BarkDelay.Y);
	}

	public void OnStart()
	{
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Combine(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		NodeInstanceRegistry.Instance.RegisterNode(this);
	}

	public void OnDestroy()
	{
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Remove(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		NodeInstanceRegistry.Instance.UnregisterNode(this);
	}

	public void KnockbackAndKillFrom(Vector3 pos)
	{
		Vector3 dir = (GetEntity<RigidBody3DEntity>().GlobalPosition - pos).Normalized();
		HandlePickaxeHit(dir, null, kill: true);
		Entity.NetworkComponent.SendEvent(159, new NetworkEventVector3(dir), NetworkMessageSendOption.Reliable, "Constants.EventIdKnockbackAndKillBat");
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 143)
		{
			NetworkBatKnockbackEvent e = eventData.GetEvent<NetworkBatKnockbackEvent>();
			HandlePickaxeHit(e.Dir, Network.ComponentManager.GetNetworkComponent(e.NetId), kill: false);
		}
		if (eventId == 159)
		{
			HandlePickaxeHit(eventData.GetEvent<NetworkEventVector3>().Value, null, kill: true);
		}
		if (eventId == 150)
		{
			HandleBatHitWithObject(eventData.GetEvent<NetworkEventVector3>().Value, sendEvent: false);
		}
	}

	private void HandlePickaxeHit(Vector3 dir, NetworkComponent origin, bool kill)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			if (AllowMoreDamageCloseRange && origin.IsValid())
			{
				Node3D node = origin.GetEntity<Node3D>();
				if (node.IsValid())
				{
					Entity.HitPointsComponent.TakeDamage(GetAdditionalDamageBasedOnDistance(node.GlobalPosition));
				}
			}
			if (kill)
			{
				Entity.HitPointsComponent.TakeDamage(100);
			}
			KnockbackAndStun(dir, KnockbackStunDuration);
			if (!HasTarget && origin.IsValid())
			{
				SetTarget(origin.Entity as Node3D);
			}
		}
		Node3D root = GetEntity<Node3D>();
		HitWithPickaxeSound.Play(root.GlobalPosition);
		if (LevelManager.GetActiveWorldRoot(out var worldRoot))
		{
			Node3D particles = HitParticleScene.Instantiate(PackedScene.GenEditState.Disabled) as Node3D;
			worldRoot.AddChild(particles, forceReadableName: false, InternalMode.Disabled);
			particles.GlobalPosition = root.GlobalPosition;
		}
	}

	private void KnockbackAndStun(Vector3 dir, float duration)
	{
		GetEntity<RigidBody3DEntity>().ApplyCentralImpulseSafe(dir * HitKnockbackForce);
		_isStunned = true;
		Job.Cancel(ref _stunJob);
		_stunJob = WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				_isStunned = false;
			}
		}, duration);
	}

	public void DisableMovement()
	{
		MovementEnabled = false;
		GetEntity<RigidBody3DEntity>().GravityScale = 1f;
		_playFlyingAnimation.Value = false;
	}

	private void OnNewContact(PhysicsContact obj)
	{
		GetEntity<RigidBody3DEntity>();
		if (obj.Body is RigidBody3DEntity body && body.NetworkComponent.IsValid() && body.NetworkComponent.HasAuthority() && body.ProjectileRagdollComponent.IsValid() && !body.ProjectileRagdollComponent.IsRested && body.ProjectileRagdollComponent.IsEnabled)
		{
			HandleBatHitWithObject(obj.Normal, sendEvent: true);
			GameEventBus.Instance.SendEvent(GameplayTags.Stats_Gameplay_Bat_Hit, new GameEvent());
		}
	}

	private ushort GetAdditionalDamageBasedOnDistance(Vector3 to)
	{
		float distance = GetEntity<Node3D>().GlobalPosition.DistanceTo(to);
		if (Mathf.IsZeroApprox(distance))
		{
			return (ushort)DamageFallCloseRange;
		}
		return (ushort)Mathf.Clamp(Mathf.Pow(1f - (distance - 1f) / 3f, 1.7f) * DamageFallCloseRange, 0f, DamageFallCloseRange);
	}

	private void HandleBatHitWithObject(Vector3 normal, bool sendEvent)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			Entity.HitPointsComponent.TakeDamage(DamageOnHitWithObject);
		}
		else if (sendEvent)
		{
			Entity.NetworkComponent.SendEvent(150, new NetworkEventVector3(normal), NetworkMessageSendOption.Reliable, "Constants.EventIdBatHitWithObject");
		}
		HandlePickaxeHit(normal, null, kill: false);
	}

	public override void _PhysicsProcess(double delta)
	{
		if (PlayerManager.Instance.AreAllPlayersPaused)
		{
			return;
		}
		RigidBody3DEntity root = GetEntity<RigidBody3DEntity>();
		if (!Entity.DeathComponent.IsDead())
		{
			_barkTimer -= (float)delta;
			if (_barkTimer <= 0f)
			{
				_barkTimer = (float)GD.RandRange(BarkDelay.X, BarkDelay.Y);
				BarkSound.Play(root.GlobalPosition);
			}
		}
		if ((double)Time.GetTicksMsec() - _lastHitTime < (double)(HitFlashDuration * 1000f))
		{
			float mix = (float)((double)Time.GetTicksMsec() - _lastHitTime) / 1000f / HitFlashDuration;
			mix = 1f - Mathf.Clamp(mix, 0f, 1f);
			_instancedMaterial.SetShaderParameter(HitFlashMixShaderParam, mix);
		}
		else if (!Mathf.IsEqualApprox(_lastHitTime, -100.0))
		{
			_lastHitTime = -100.0;
			_instancedMaterial.SetShaderParameter(HitFlashMixShaderParam, 0);
		}
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		bool playAnimation = MovementEnabled && !Entity.DeathComponent.IsDead();
		if (_playFlyingAnimation.Value != playAnimation)
		{
			_playFlyingAnimation.Value = playAnimation;
		}
		if (!MovementEnabled)
		{
			return;
		}
		if (HasTarget && TargetNode is IEntity entity && entity.IsEntityValid() && entity.DeathComponent.IsValid() && entity.DeathComponent.IsDead())
		{
			SetTarget(null);
		}
		if (!HasTarget)
		{
			_aggroCheckTimer += (float)delta;
			if (_aggroCheckTimer >= AggroCheckInterval)
			{
				_aggroCheckTimer = 0f;
				CheckForTarget();
			}
		}
		if (!HasTarget)
		{
			_playerDistanceCheckTimer += (float)delta;
			if (_playerDistanceCheckTimer >= 1f)
			{
				_playerDistanceCheckTimer--;
				_isTooFarAwayFromPlayers = IsTooFarAwayFromPlayers();
			}
		}
		else
		{
			_isTooFarAwayFromPlayers = false;
		}
		if (_isTooFarAwayFromPlayers)
		{
			if (root.LinearVelocity != Vector3.Zero)
			{
				root.LinearVelocity = Vector3.Zero;
			}
			if (root.AngularVelocity != Vector3.Zero)
			{
				root.AngularVelocity = Vector3.Zero;
			}
			return;
		}
		Vector3 randomDirection = default(Vector3);
		randomDirection.X = (float)GD.RandRange(-1.0, 1.0) * RandomMovementAxisMultiplier.X;
		randomDirection.Y = (float)GD.RandRange(-1.0, 1.0) * RandomMovementAxisMultiplier.Y;
		randomDirection.Z = (float)GD.RandRange(-1.0, 1.0) * RandomMovementAxisMultiplier.Z;
		randomDirection = randomDirection.Normalized();
		Vector3 force = root.LinearVelocity.Normalized();
		if (FlyingMode == BatFlyingMode.Random)
		{
			force += randomDirection * RandomDirectionFactor;
		}
		if (TargetNode.IsValid() && (ShouldFollowTarget == null || ShouldFollowTarget()))
		{
			Vector3 targetPos = TargetNode.GlobalPosition;
			if (OnGetTargetPosition != null)
			{
				targetPos = OnGetTargetPosition(TargetNode);
			}
			Vector3 diff = targetPos - root.GlobalPosition;
			if (CanLooseTarget && diff.LengthSquared() > LooseTargetDistance * LooseTargetDistance)
			{
				SetTarget(null);
			}
			else
			{
				force += diff.Normalized() * TargetingFactor;
			}
		}
		force = force.Normalized();
		force *= Force;
		if (_isStunned)
		{
			return;
		}
		root.ApplyCentralForceSafe(force);
		float maxSpeed = (HasTarget ? MaxSpeedAggro : MaxSpeedIdle);
		if (root.LinearVelocity.LengthSquared() > maxSpeed * maxSpeed)
		{
			root.LinearVelocity = root.LinearVelocity.Normalized() * maxSpeed;
		}
		if (root.LinearVelocity.Length() > 0.01f)
		{
			Basis targetBasis = Basis.Identity.LookingAtSafe(Vector3.Zero, -root.LinearVelocity.Normalized(), Vector3.Up);
			Basis newBasis = root.GlobalBasis.Slerp(targetBasis, LookAtLerp * (float)delta);
			if (newBasis.IsFinite())
			{
				root.GlobalBasis = newBasis;
			}
		}
	}

	private void CheckForTarget()
	{
		Player targetPlayer = PhysicsHelper.GetClosestPlayer(GetEntity<RigidBody3DEntity>().GlobalPosition, AggroDistance, out var _, delegate(Player player)
		{
			if (IsValidTarget != null && !IsValidTarget(player))
			{
				return false;
			}
			return !player.DeathComponent.IsDead();
		});
		if (targetPlayer.IsValid())
		{
			SetTarget(targetPlayer);
		}
	}

	public void SetTarget(Node3D target)
	{
		TargetNode = target;
		_hasTarget.Value = target.IsValid();
		OnTargetChange?.Invoke(target);
	}

	private bool IsTooFarAwayFromPlayers()
	{
		RigidBody3DEntity root = GetEntity<RigidBody3DEntity>();
		if (!root.IsValid())
		{
			return false;
		}
		if (!PlayerManager.Instance.IsValid())
		{
			return false;
		}
		if (HasTarget)
		{
			return false;
		}
		foreach (Player player in PlayerManager.Instance.GetAllPlayer())
		{
			if (player.IsValid() && player.GlobalPosition.DistanceSquaredTo(root.GlobalPosition) <= DistanceToEnableMovement * DistanceToEnableMovement)
			{
				return false;
			}
		}
		return true;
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
		return ComponentType.BatFlyingMovementComponent;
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
