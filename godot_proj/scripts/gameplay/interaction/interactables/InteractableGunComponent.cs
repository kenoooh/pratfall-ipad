using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableGunComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public int Ammo = 3;

	[Export(PropertyHint.None, "")]
	public PackedScene ProjectileScene;

	[Export(PropertyHint.None, "")]
	public float Power = 10f;

	[Export(PropertyHint.None, "")]
	public Label3D AmmoLabel;

	[Export(PropertyHint.None, "")]
	public Node3D[] AmmoNodes;

	[Export(PropertyHint.None, "")]
	public Node3D Origin;

	[Export(PropertyHint.None, "")]
	public AudioClip ShootAudio;

	[Export(PropertyHint.None, "")]
	public AudioClip EmptyAudio;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D ShootParticles;

	[Export(PropertyHint.None, "")]
	public float InfiniteAmmoCooldown = 0.5f;

	private readonly NetworkVarInt _currentAmmo = new NetworkVarInt();

	private double _lastShootTime;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_currentAmmo);
		_currentAmmo.OnValueChanged += delegate(int newValue)
		{
			AmmoLabel.Text = $"{newValue}";
			if (AmmoNodes != null)
			{
				for (int i = 0; i < AmmoNodes.Length; i++)
				{
					AmmoNodes[i].Visible = i < newValue;
				}
			}
		};
	}

	public void OnStart()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_currentAmmo.Value = Ammo;
		}
		InteractableComponent interactable = Interactable;
		interactable.OnPrimaryAction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable.OnPrimaryAction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			bool gameSettings = CustomGameManager.GetGameSettings(CustomGameSettings.InfiniteAmmo, defaultValue: false);
			if (!gameSettings || !((double)Time.GetTicksMsec() - _lastShootTime < (double)(InfiniteAmmoCooldown * 1000f)))
			{
				RigidBody3D entity = GetEntity<RigidBody3D>();
				if (_currentAmmo.Value > 0)
				{
					if (Interactable.CurrentInteractableHolder.IsValid() && Interactable.CurrentInteractableHolder.GetEntity<Node>() == Player.LocalPlayer)
					{
						VibrationHelper.Vibrate(0.3f, 0.6f, 0.12f);
					}
					ShootAudio.Play(entity.GlobalPosition);
					ShootParticles.Emitting = true;
					if (Entity.NetworkComponent.HasAuthority())
					{
						if (!gameSettings)
						{
							_currentAmmo.Value--;
						}
						_lastShootTime = Time.GetTicksMsec();
						MainThreadDispatcher.Instance.EnqueuePhysics(delegate
						{
							if (this.IsValid())
							{
								Shoot();
							}
						});
					}
				}
				else
				{
					EmptyAudio.Play(entity.GlobalPosition);
				}
			}
		});
	}

	private void Shoot()
	{
		if (!Interactable.IsValid() || !Interactable.CurrentInteractableHolder.IsValid())
		{
			return;
		}
		RigidBody3D root = GetEntity<RigidBody3D>();
		RigidBody3DEntity entity = Network.ComponentManager.SpawnNetworkPrefab(ProjectileScene).RootNode as RigidBody3DEntity;
		RigidBody3DEntity holderRigidBody = Interactable.CurrentInteractableHolder.GetEntity<RigidBody3DEntity>();
		Node3D transform = Interactable.CurrentInteractableHolder.HoldTransform;
		entity.GlobalPosition = transform.GlobalPosition;
		entity.AddCollisionExceptionWith(root);
		entity.AddCollisionExceptionWith(holderRigidBody);
		entity.LookAtSafe(entity.GlobalPosition - transform.GlobalBasis.Z, Vector3.Up);
		entity.LinearVelocity = transform.GlobalBasis.Z * Power + holderRigidBody.LinearVelocity;
		if (Origin.IsValid())
		{
			if (!PhysicsHelper.RaycastGround(root.GetWorld3D().DirectSpaceState, transform.GlobalPosition, transform.GlobalPosition + transform.GlobalBasis.Z * 100f, out var hitPoint, out var _, out var _, collideEverything: true))
			{
				hitPoint = transform.GlobalPosition + transform.GlobalBasis.Z * 50f;
			}
			entity.GlobalPosition = Origin.GlobalPosition;
			entity.AddCollisionExceptionWith(root);
			entity.AddCollisionExceptionWith(holderRigidBody);
			entity.LookAtSafe(entity.GlobalPosition - hitPoint, Vector3.Up);
			Vector3 dir = (hitPoint - entity.GlobalPosition).Normalized();
			entity.LinearVelocity = dir * Power + holderRigidBody.LinearVelocity;
		}
		if (entity.ExplosionComponent.IsValid())
		{
			entity.ExplosionComponent.StartDetonation();
		}
		if (entity.GenerateSpikeOnBounceComponent.IsValid())
		{
			entity.GenerateSpikeOnBounceComponent.Activate();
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
		return ComponentType.InteractableGunComponent;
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
