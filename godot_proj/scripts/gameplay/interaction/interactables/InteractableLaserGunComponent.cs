using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableLaserGunComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public int Ammo = 3;

	[Export(PropertyHint.None, "")]
	public Label3D AmmoLabel;

	[Export(PropertyHint.None, "")]
	public AudioClip ShootAudio;

	[Export(PropertyHint.None, "")]
	public AudioClip LaserAudio;

	[Export(PropertyHint.None, "")]
	public AudioClip EmptyAudio;

	[Export(PropertyHint.None, "")]
	public AudioClip HitAudio;

	[Export(PropertyHint.None, "")]
	public PackedScene LaserLineScene;

	[Export(PropertyHint.None, "")]
	public Node3D LaserBeamOrigin;

	[Export(PropertyHint.None, "")]
	public Node3D[] AmmoNodes;

	[Export(PropertyHint.None, "")]
	public int Bounces = 3;

	[Export(PropertyHint.None, "")]
	public float BeamDelay = 0.2f;

	[Export(PropertyHint.None, "")]
	public float BeamLifetime = 0.3f;

	[Export(PropertyHint.None, "")]
	public float ExplosionDelay = 1f;

	[Export(PropertyHint.None, "")]
	public float ExplosionRadius = 2f;

	[Export(PropertyHint.None, "")]
	public float ExplosionDamage = 300f;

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
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		if (Entity.NetworkComponent.HasAuthority())
		{
			_currentAmmo.Value = Ammo;
		}
		InteractableComponent interactable = Interactable;
		interactable.OnPrimaryAction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable.OnPrimaryAction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			bool infiniteAmmo = CustomGameManager.GetGameSettings(CustomGameSettings.InfiniteAmmo, defaultValue: false);
			if (!infiniteAmmo || !((double)Time.GetTicksMsec() - _lastShootTime < (double)(InfiniteAmmoCooldown * 1000f)))
			{
				RigidBody3D entity = GetEntity<RigidBody3D>();
				if (_currentAmmo.Value > 0)
				{
					if (Interactable.CurrentInteractableHolder.IsValid() && Interactable.CurrentInteractableHolder.GetEntity<Node>() == Player.LocalPlayer)
					{
						VibrationHelper.Vibrate(0.3f, 0.6f, 0.12f);
					}
					ShootAudio.Play(entity.GlobalPosition);
					if (Entity.NetworkComponent.HasAuthority())
					{
						MainThreadDispatcher.Instance.EnqueuePhysics(delegate
						{
							if (this.IsValid() && Shoot())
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
		if (eventId == 124)
		{
			NetworkLaserEvent e = eventData.GetEvent<NetworkLaserEvent>();
			LaserAudio.Play((e.From + e.To) / 2f);
		}
	}

	private bool Shoot()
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
		if (!ShootBeam(transform.GlobalPosition, transform.GlobalBasis.Z, Bounces))
		{
			return false;
		}
		return true;
	}

	private bool ShootBeam(Vector3 from, Vector3 dir, int beams)
	{
		bool isFirstBeam = beams == Bounces;
		beams--;
		if (beams < 0)
		{
			return true;
		}
		RigidBody3D entity = GetEntity<RigidBody3D>();
		Vector3 to = from + dir * 100f;
		if (PhysicsHelper.RaycastGround(entity.GetWorld3D().DirectSpaceState, from, to, out var hitPoint, out var hitNormal, out var _, collideEverything: false, collidePlayers: true))
		{
			if (isFirstBeam)
			{
				from = LaserBeamOrigin.GlobalPosition;
			}
			SpawnLaserLine(from, hitPoint);
			HitAudio.Play(hitPoint);
			WaitJob.Create(delegate
			{
				if (this.IsValid() && ExplosionManager.Instance.IsValid())
				{
					ExplosionManager.Instance.SpawnExplosionInNetwork(hitPoint, ExplosionRadius, ExplosionDamage, 1f);
				}
			}, ExplosionDelay);
			Vector3 newNormal = dir.Bounce(hitNormal);
			WaitJob.Create(delegate
			{
				MainThreadDispatcher.Instance.EnqueuePhysics(delegate
				{
					if (this.IsValid())
					{
						ShootBeam(hitPoint, newNormal, beams);
					}
				});
			}, BeamDelay);
			return true;
		}
		SpawnLaserLine(from, to);
		return false;
	}

	private void SpawnLaserLine(Vector3 from, Vector3 to)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			Entity.NetworkComponent.SendEvent(124, new NetworkLaserEvent(from, to), NetworkMessageSendOption.Reliable, "Constants.EventIdLaserBeamSpawn");
		}
		NetworkSpawnResult result = Network.ComponentManager.SpawnNetworkPrefab(LaserLineScene);
		Node3D node = result.RootNode as Node3D;
		IEntity obj = result.RootNode as IEntity;
		obj.LineComponent.StartPosition.Value = from;
		obj.LineComponent.EndPosition.Value = to;
		LaserAudio.Play((from + to) / 2f);
		WaitJob.Create(delegate
		{
			if (node.IsValid())
			{
				node.QueueFree();
			}
		}, BeamLifetime);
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
		return ComponentType.InteractableLaserGunComponent;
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
