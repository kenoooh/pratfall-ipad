using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableFireworksComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public PackedScene FireworksProjectileScene;

	[Export(PropertyHint.None, "")]
	public int ShootDelay = 2;

	[Export(PropertyHint.None, "")]
	public int Amount = 3;

	[Export(PropertyHint.None, "")]
	public float Power = 10f;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D ShootParticles;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D ActiveParticles;

	[Export(PropertyHint.None, "")]
	public AudioClip ShootSound;

	[Export(PropertyHint.None, "")]
	public AudioClip AlreadyIgnitedSound;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D IgnitedAudio;

	[Export(PropertyHint.None, "")]
	public Node3D Origin;

	[Export(PropertyHint.None, "")]
	public Node3D CapNode;

	private NetworkVarBool _isActive = new NetworkVarBool();

	private NetworkVarBool _isIgnited = new NetworkVarBool();

	private NetworkVarInt _ammo = new NetworkVarInt();

	private float _timer;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_isActive);
		Entity.NetworkComponent.RegisterVar(_isIgnited);
		Entity.NetworkComponent.RegisterVar(_ammo);
		_isActive.OnValueChanged += delegate(bool b)
		{
			if (b && !IgnitedAudio.IsPlaying())
			{
				IgnitedAudio.Play();
			}
			else if (!b && IgnitedAudio.IsPlaying())
			{
				IgnitedAudio.Stop();
			}
			ActiveParticles.Emitting = b;
		};
		_ammo.OnValueChanged += delegate(int i)
		{
			if (i == 0 && LevelManager.Instance.IsValid() && LevelManager.Instance.NetworkComponent.HasAuthority())
			{
				HubItemManager.Instance.UnregisterHubItem(GetEntity<RigidBody3DEntity>());
			}
		};
	}

	public void OnStart()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_ammo.Value = Amount;
		}
		InteractableComponent interactable = Interactable;
		interactable.OnPrimaryAction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable.OnPrimaryAction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			Node3D entity = GetEntity<Node3D>();
			if (_isIgnited.Value)
			{
				AlreadyIgnitedSound.Play(entity.GlobalPosition);
			}
			else if (Entity.NetworkComponent.HasAuthority())
			{
				_isIgnited.Value = true;
				_isActive.Value = true;
				_ammo.Value--;
				Shoot();
			}
		});
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 109)
		{
			ShootEffect();
		}
	}

	public override void _Process(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority() || !_isActive.Value)
		{
			return;
		}
		_timer += (float)delta;
		if (_timer >= (float)ShootDelay)
		{
			_timer -= ShootDelay;
			_ammo.Value--;
			Shoot();
			if (_ammo.Value == 0)
			{
				_isActive.Value = false;
			}
		}
	}

	private void ShootEffect()
	{
		Node3D root = GetEntity<Node3D>();
		ShootParticles.Restart();
		ShootSound.Play(root.GlobalPosition);
		CapNode.SetVisible(visible: false);
	}

	private void Shoot()
	{
		ShootEffect();
		Entity.NetworkComponent.SendEvent(109, default(NetworkEvent), NetworkMessageSendOption.Reliable, "Constants.EventIdShootCannon");
		RigidBody3DEntity entity = Network.ComponentManager.SpawnNetworkPrefab(FireworksProjectileScene).RootNode as RigidBody3DEntity;
		entity.GlobalPosition = Origin.GlobalPosition;
		entity.LookAtSafe(entity.GlobalPosition - Origin.GlobalBasis.Z, Vector3.Up);
		entity.LinearVelocity = Origin.GlobalBasis.Z * Power;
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
		return ComponentType.InteractableFireworksComponent;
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
