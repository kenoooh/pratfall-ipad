using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableHitscanGunComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public int Ammo = 5;

	[Export(PropertyHint.None, "")]
	public Label3D AmmoLabel;

	[Export(PropertyHint.None, "")]
	public AudioClip ShootAudio;

	[Export(PropertyHint.None, "")]
	public AudioClip EmptyAudio;

	[Export(PropertyHint.None, "")]
	public AudioClip HitAudio;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D ShootParticles;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D GunParticles;

	[Export(PropertyHint.None, "")]
	public PackedScene HitLightScene;

	[Export(PropertyHint.None, "")]
	public float HitLightDuration = 0.5f;

	[Export(PropertyHint.None, "")]
	public float InfiniteAmmoCooldown = 0.75f;

	[Export(PropertyHint.None, "")]
	public float DigRadius = 2f;

	[Export(PropertyHint.None, "")]
	public ushort PlayerDamage = 20;

	[Export(PropertyHint.None, "")]
	public float Recoil = -0.03f;

	[Export(PropertyHint.None, "")]
	public int BurstAmount = 3;

	[Export(PropertyHint.None, "")]
	public float BurstDelay = 0.2f;

	[Export(PropertyHint.None, "")]
	public Node3D[] AmmoNodes;

	private readonly NetworkVarInt _currentAmmo = new NetworkVarInt();

	private readonly NetworkVarInt _visualAmmo = new NetworkVarInt();

	private double _lastShootTime;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_currentAmmo);
		Entity.NetworkComponent.RegisterVar(_visualAmmo);
		_currentAmmo.OnValueChanged += delegate(int newValue)
		{
			AmmoLabel.Text = $"{newValue}";
		};
		_visualAmmo.OnValueChanged += delegate(int i)
		{
			for (int j = 0; j < AmmoNodes.Length; j++)
			{
				AmmoNodes[j].Visible = j < i;
			}
		};
	}

	public void OnStart()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		if (Entity.NetworkComponent.HasAuthority())
		{
			_currentAmmo.Value = Ammo;
			_visualAmmo.Value = Ammo * BurstAmount;
		}
		InteractableComponent interactable = Interactable;
		interactable.OnPrimaryAction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable.OnPrimaryAction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			bool infiniteAmmo = CustomGameManager.GetGameSettings(CustomGameSettings.InfiniteAmmo, defaultValue: false);
			if (!((double)Time.GetTicksMsec() - _lastShootTime < (double)(InfiniteAmmoCooldown * 1000f)))
			{
				RigidBody3D entity = GetEntity<RigidBody3D>();
				if (_currentAmmo.Value > 0)
				{
					if (Interactable.CurrentInteractableHolder.IsValid() && Interactable.CurrentInteractableHolder.GetEntity<Node>() == Player.LocalPlayer)
					{
						VibrationHelper.Vibrate(0.3f, 0.6f, 0.12f);
					}
					if (Entity.NetworkComponent.HasAuthority())
					{
						MainThreadDispatcher.Instance.EnqueuePhysics(delegate
						{
							if (this.IsValid() && Shoot(BurstAmount))
							{
								_lastShootTime = Time.GetTicksMsec();
								if (!infiniteAmmo)
								{
									_currentAmmo.Value--;
								}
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

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 177)
		{
			NetworkHitscanHitEvent e = eventData.GetEvent<NetworkHitscanHitEvent>();
			HandleShot(e.Hit, e.Pos, e.Normal);
		}
		if (eventId != 178)
		{
			return;
		}
		NetworkHitscanImpulseEvent e2 = eventData.GetEvent<NetworkHitscanImpulseEvent>();
		NetworkComponent target = Network.ComponentManager.GetNetworkComponent(e2.NetId);
		if (target.IsValid() && target.HasAuthority())
		{
			RigidBody3D body = target.GetEntity<RigidBody3D>();
			if (body.IsValid())
			{
				body.ApplyCentralImpulse(e2.Impulse);
			}
		}
	}

	private bool Shoot(int burstsLeft)
	{
		if (!Interactable.IsValid() || !Interactable.CurrentInteractableHolder.IsValid())
		{
			return false;
		}
		Node3D transform = Interactable.CurrentInteractableHolder.HoldTransform;
		if (!transform.IsValid())
		{
			return false;
		}
		RigidBody3D entity = GetEntity<RigidBody3D>();
		if (!CustomGameManager.GetGameSettings(CustomGameSettings.InfiniteAmmo, defaultValue: false) && Entity.NetworkComponent.HasAuthority())
		{
			_visualAmmo.Value--;
		}
		burstsLeft--;
		if (burstsLeft > 0)
		{
			WaitJob.Create(delegate
			{
				MainThreadDispatcher.Instance.EnqueuePhysics(delegate
				{
					if (this.IsValid())
					{
						Shoot(burstsLeft);
					}
				});
			}, BurstDelay);
		}
		if (Interactable.CurrentInteractableHolder.Entity is Player shooter)
		{
			shooter.FirstPersonMovementComponent.ApplyLookDelta(new Vector2(0f, Recoil));
		}
		if (PhysicsHelper.RaycastGround(to: transform.GlobalPosition + transform.GlobalBasis.Z * 100f, spaceState: entity.GetWorld3D().DirectSpaceState, from: transform.GlobalPosition, pos: out var hitPoint, normal: out var hitNormal, obj: out var obj, collideEverything: false, collidePlayers: true))
		{
			HandleShot(hit: true, hitPoint, hitNormal);
			if (obj is Player player)
			{
				player.HitPointsComponent.RequestDamage(PlayerDamage);
				player.PlayerCollisionComponent.SimulateHit(-hitNormal);
			}
			else if (obj is IEntity entity2)
			{
				if (entity2.HitPointsComponent.IsValid())
				{
					entity2.HitPointsComponent.RequestDamage(PlayerDamage);
				}
				if (entity2 is RigidBody3D rigidBody3D)
				{
					Vector3 impulse = -hitNormal * rigidBody3D.Mass * 10f;
					if (!entity2.NetworkComponent.IsValid())
					{
						rigidBody3D.ApplyCentralImpulse(impulse);
					}
					else if (entity2.NetworkComponent.HasAuthority())
					{
						rigidBody3D.ApplyCentralImpulse(impulse);
					}
					else if (!entity2.NetworkComponent.HasAuthority())
					{
						Entity.NetworkComponent.SendEvent(178, new NetworkHitscanImpulseEvent(entity2.NetworkComponent.NetworkId, impulse), NetworkMessageSendOption.Reliable, "Constants.EventIdHitscanImpulse");
					}
				}
			}
			if (!ProceduralCaveComponent.Instance.VoxelField.RaycastMaterialId(hitPoint, -hitNormal, out var materialId))
			{
				int index = ProceduralCaveComponent.Instance.GetIndexForDepthPosition(hitPoint.RoundToVector3I());
				BiomeDepthMapping biome = ProceduralCaveComponent.Instance.GetBiomeMappingForDepthIndex(index);
				if (biome.IsValid())
				{
					materialId = biome.Biome.DefaultBiomeMaterial.MaterialId;
				}
			}
			ExplosionManager.Instance.DoShovel(hitPoint, hitNormal, materialId, DigRadius, spawnChunk: false);
			Entity.NetworkComponent.SendEvent(177, new NetworkHitscanHitEvent(hit: true, hitPoint, hitNormal), NetworkMessageSendOption.Reliable, "Constants.EventIdHitscanHit");
			return true;
		}
		HandleShot(hit: false, hitPoint, hitNormal);
		Entity.NetworkComponent.SendEvent(177, new NetworkHitscanHitEvent(hit: false, hitPoint, hitNormal), NetworkMessageSendOption.Reliable, "Constants.EventIdHitscanHit");
		return true;
	}

	private void HandleShot(bool hit, Vector3 pos, Vector3 normal)
	{
		HitAudio.Play(pos);
		RigidBody3D root = GetEntity<RigidBody3D>();
		ShootAudio.Play(root.GlobalPosition);
		if (ShootParticles.IsValid())
		{
			ShootParticles.Restart();
		}
		if (GunParticles.IsValid())
		{
			GunParticles.Restart();
		}
		if (!LevelManager.GetActiveWorldRoot(out var worldRoot))
		{
			return;
		}
		Node3D instance = HitLightScene.Instantiate<Node3D>(PackedScene.GenEditState.Disabled);
		worldRoot.AddChild(instance, forceReadableName: false, InternalMode.Disabled);
		instance.GlobalPosition = pos;
		WaitJob.Create(delegate
		{
			if (instance.IsValid())
			{
				instance.QueueFree();
			}
		}, HitLightDuration);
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
		return ComponentType.InteractableHitscanGunComponent;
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
