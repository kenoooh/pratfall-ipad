using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableGrappleHookComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public int Ammo = 1;

	[Export(PropertyHint.None, "")]
	public AudioClip ShootAudio;

	[Export(PropertyHint.None, "")]
	public AudioClip EmptyAudio;

	[Export(PropertyHint.None, "")]
	public AudioClip NoTargetAudio;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D ShootParticles;

	[Export(PropertyHint.None, "")]
	public Node3D Rope;

	[Export(PropertyHint.None, "")]
	public Node3D RopeSlack;

	[Export(PropertyHint.None, "")]
	public Node3D RopeStraight;

	[Export(PropertyHint.None, "")]
	public Node3D Claw;

	[Export(PropertyHint.None, "")]
	public Node3D LineOrigin;

	[Export(PropertyHint.None, "")]
	public Node3D AmmoVisuals;

	[Export(PropertyHint.None, "")]
	public Node3D RopeTargetPosition;

	[Export(PropertyHint.None, "")]
	public Node3D Barrel;

	[Export(PropertyHint.None, "")]
	public float InfiniteAmmoCooldown = 0.5f;

	[Export(PropertyHint.None, "")]
	public float ShootAnimationDuration = 1f;

	[Export(PropertyHint.None, "")]
	public Curve ShootCurve;

	[Export(PropertyHint.None, "")]
	public float RopePower = 1000f;

	[Export(PropertyHint.None, "")]
	public float MaxRopeLengthForce = 2f;

	[Export(PropertyHint.None, "")]
	public float PlayerStuckDelay = 30f;

	[Export(PropertyHint.None, "")]
	public Curve BarrelRotationCurve;

	[Export(PropertyHint.None, "")]
	public float BarrelRotationDuration = 0.5f;

	private NetworkVarInt _currentAmmo = new NetworkVarInt();

	private NetworkVarVector3 _currentTarget = new NetworkVarVector3();

	private NetworkVarBool _isAttached = new NetworkVarBool();

	private NetworkVarFloat _currentLength = new NetworkVarFloat();

	private NetworkVarNetworkComponent _stuckComponent = new NetworkVarNetworkComponent();

	private NetworkVarTransform3D _localStuckTransform = new NetworkVarTransform3D();

	private NetworkVarInt _stuckToPlayerDuration = new NetworkVarInt();

	private double _lastShootTime;

	private JobHandle _shootJob;

	private float _localTime;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_currentAmmo);
		Entity.NetworkComponent.RegisterVar(_currentTarget);
		Entity.NetworkComponent.RegisterVar(_currentLength);
		Entity.NetworkComponent.RegisterVar(_stuckComponent);
		Entity.NetworkComponent.RegisterVar(_localStuckTransform);
		Entity.NetworkComponent.RegisterVar(_isAttached);
		Entity.NetworkComponent.RegisterVar(_stuckToPlayerDuration);
		_isAttached.OnRemoteValueChanged += delegate
		{
			AnimateShot();
		};
		_currentAmmo.OnValueChanged += delegate(int newValue)
		{
			AmmoVisuals.Visible = newValue > 0;
		};
	}

	public void OnDestroy()
	{
		Rope.QueueFree();
		Claw.QueueFree();
	}

	public void OnStart()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_currentAmmo.Value = Ammo;
		}
		if (LevelManager.GetActiveWorldRoot(out var worldRoot))
		{
			Rope.Reparent(worldRoot);
		}
		InteractableComponent interactable = Interactable;
		interactable.OnPrimaryAction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable.OnPrimaryAction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			bool infiniteAmmo = CustomGameManager.GetGameSettings(CustomGameSettings.InfiniteAmmo, defaultValue: false);
			if (!infiniteAmmo || !((double)Time.GetTicksMsec() - _lastShootTime < (double)(InfiniteAmmoCooldown * 1000f)))
			{
				RigidBody3D root = GetEntity<RigidBody3D>();
				if (_currentAmmo.Value > 0)
				{
					MainThreadDispatcher.Instance.EnqueuePhysics(delegate
					{
						if (this.IsValid())
						{
							if (RaycastTarget(out var _, out var _))
							{
								if (Entity.NetworkComponent.HasAuthority() && Shoot())
								{
									_lastShootTime = Time.GetTicksMsec();
									if (!infiniteAmmo)
									{
										_currentAmmo.Value--;
									}
								}
							}
							else if (Entity.NetworkComponent.HasAuthority())
							{
								NoTargetAudio.Play(root.GlobalPosition);
							}
						}
					});
				}
				else
				{
					EmptyAudio.Play(root.GlobalPosition);
				}
			}
		});
	}

	private void PlayShootEffect()
	{
		RigidBody3D root = GetEntity<RigidBody3D>();
		ShootAudio.Play(root.GlobalPosition);
		if (ShootParticles.IsValid())
		{
			ShootParticles.Restart();
		}
		LerpJob.Create(delegate(LerpJob j, float p)
		{
			if (this.IsValid() && Barrel.IsValid() && BarrelRotationCurve.IsValid())
			{
				Barrel.RotateY(BarrelRotationCurve.Sample(p));
			}
		}, delegate
		{
		}, BarrelRotationDuration);
	}

	private bool RaycastTarget(out Vector3 pos, out Node hitObj)
	{
		pos = Vector3.Zero;
		hitObj = null;
		RigidBody3D root = GetEntity<RigidBody3D>();
		if (!root.IsValid() || !Interactable.IsValid() || !Interactable.CurrentInteractableHolder.IsValid())
		{
			return false;
		}
		Interactable.CurrentInteractableHolder.GetEntity<RigidBody3DEntity>();
		Node3D holdTransform = Interactable.CurrentInteractableHolder.HoldTransform;
		Vector3 from = holdTransform.GlobalPosition;
		Vector3 dir = holdTransform.GlobalBasis.Z;
		Vector3 to = from + dir * 100f;
		if (PhysicsHelper.RaycastGround(root.GetWorld3D().DirectSpaceState, from, to, out var hitPoint, out var _, out var obj, collideEverything: false, collidePlayers: true))
		{
			hitObj = obj;
			pos = hitPoint;
			return true;
		}
		return false;
	}

	private RigidBody3D GetAttachedRigidBody()
	{
		if (Interactable.GetIsCurrentlyBeeingHeld())
		{
			return Interactable.CurrentInteractableHolder.GetEntity<RigidBody3DEntity>();
		}
		return GetEntity<RigidBody3D>();
	}

	private Vector3 GetAttachedPosition()
	{
		if (Interactable.GetIsCurrentlyBeeingHeld())
		{
			return Interactable.CurrentInteractableHolder.GlobalPosition;
		}
		return LineOrigin.GlobalPosition;
	}

	private Vector3 GetTargetPosition()
	{
		if (_stuckComponent.Value.IsValid())
		{
			return (_stuckComponent.Value.GetEntity<Node3D>().GlobalTransform * _localStuckTransform).Origin;
		}
		return _currentTarget.Value;
	}

	public override void _PhysicsProcess(double delta)
	{
		base._PhysicsProcess(delta);
		if (Entity.NetworkComponent.HasAuthority() && _isAttached.Value && !_shootJob.IsInQueue())
		{
			if (Interactable.CurrentInteractableHolder.IsValid() && Interactable.CurrentInteractableHolder.CurrentlyHeldInteractable != Interactable)
			{
				InventoryComponent inventoryComponent = Interactable.CurrentInteractableHolder.Entity.InventoryComponent;
				int index = inventoryComponent.GetSlotIndex(GetEntity<Node3D>());
				inventoryComponent.DropSlot(index);
				return;
			}
			PullOnObject(GetAttachedRigidBody(), GetAttachedPosition(), GetTargetPosition());
			if (_stuckComponent.Value.IsValid() && _stuckComponent.Value.Entity is Player)
			{
				_localTime += (float)delta;
				if (_localTime >= 1f)
				{
					_localTime--;
					if (Interactable.GetIsCurrentlyBeeingHeld())
					{
						_stuckToPlayerDuration.Value = 0;
					}
					else
					{
						_stuckToPlayerDuration.Value++;
						if ((float)_stuckToPlayerDuration.Value >= PlayerStuckDelay)
						{
							GetEntity<Node3D>().QueueFree();
						}
					}
				}
			}
		}
		if (_isAttached.Value && !_shootJob.IsInQueue() && _stuckComponent.Value.IsValid() && _stuckComponent.Value.HasAuthority() && _stuckComponent.Value.Entity is RigidBody3D rigidBody3D)
		{
			PullOnObject(rigidBody3D, GetTargetPosition(), GetAttachedPosition());
		}
	}

	private void PullOnObject(RigidBody3D rigidBody3D, Vector3 positionFrom, Vector3 positionTo)
	{
		Vector3 diff = positionTo - positionFrom;
		float length = diff.Length();
		if (length > _currentLength.Value)
		{
			Vector3 localPos = positionFrom - rigidBody3D.GlobalPosition;
			float lengthDiff = length - _currentLength.Value;
			lengthDiff = Mathf.Min(MaxRopeLengthForce, lengthDiff);
			rigidBody3D.ApplyForce(diff.Normalized() * lengthDiff * 1000f, localPos);
		}
	}

	private bool Shoot()
	{
		if (RaycastTarget(out var hitPoint, out var hitObj))
		{
			_isAttached.Value = true;
			_currentTarget.Value = hitPoint;
			_currentLength.Value = (_currentTarget.Value - GetAttachedPosition()).Length();
			_stuckComponent.Value = null;
			if (hitObj is Node3D node3D && hitObj is IEntity entity && entity.NetworkComponent.IsValid())
			{
				_stuckComponent.Value = entity.NetworkComponent;
				_localStuckTransform.Value = node3D.GlobalTransform.AffineInverse() * new Transform3D(Basis.Identity, hitPoint);
			}
			AnimateShot();
			return true;
		}
		return false;
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		if (_isAttached.Value && !_shootJob.IsInQueue())
		{
			UpdateVisualRopeProgress(1f);
		}
	}

	private void AnimateShot()
	{
		PlayShootEffect();
		if (LevelManager.GetActiveWorldRoot(out var worldRoot))
		{
			Claw.Reparent(worldRoot);
		}
		Claw.Visible = true;
		Rope.Visible = true;
		RopeSlack.Visible = true;
		RopeStraight.Visible = false;
		UpdateVisualRopeProgress(0f);
		_shootJob = LerpJob.Create(delegate(LerpJob j, float p)
		{
			if (this.IsValid())
			{
				UpdateVisualRopeProgress(ShootCurve.Sample(p));
			}
		}, delegate
		{
			if (this.IsValid())
			{
				UpdateVisualRopeProgress(1f);
				RopeSlack.Visible = false;
				RopeStraight.Visible = true;
			}
		}, ShootAnimationDuration);
	}

	private void UpdateVisualRopeProgress(float progress)
	{
		Claw.GlobalPosition = LineOrigin.GlobalPosition.Lerp(GetTargetPosition(), progress);
		Claw.LookAtSafe(GetTargetPosition(), Vector3.Up);
		Rope.Scale = new Vector3(1f, 1f, (RopeTargetPosition.GlobalPosition - LineOrigin.GlobalPosition).Length() * progress);
		Rope.GlobalPosition = (LineOrigin.GlobalPosition + (LineOrigin.GlobalPosition + (RopeTargetPosition.GlobalPosition - LineOrigin.GlobalPosition) * progress)) / 2f;
		Rope.LookAtSafe(RopeTargetPosition.GlobalPosition, Vector3.Up);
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
		return ComponentType.InteractableGrappleHookComponent;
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
