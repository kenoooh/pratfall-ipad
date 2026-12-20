using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class GenerateSpikeOnBounceComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public MaterialConfig Material;

	[Export(PropertyHint.None, "")]
	public int MaxBounceCount = 5;

	[Export(PropertyHint.None, "")]
	public float SpikeLength = 5f;

	[Export(PropertyHint.None, "")]
	public float SpikeRadius = 1f;

	[Export(PropertyHint.None, "")]
	public float Velocity = 6f;

	[Export(PropertyHint.None, "")]
	public float SpikeDelay = 2f;

	[Export(PropertyHint.None, "")]
	public float MinContactDistance = 1f;

	[Export(PropertyHint.None, "")]
	public bool AutoActivate;

	[Export(PropertyHint.None, "")]
	public bool ChangeMaterialOnly;

	[Export(PropertyHint.None, "")]
	public float SpawnAfterSeconds = -1f;

	[Export(PropertyHint.None, "")]
	public MaterialConfig OnlyChangeMaterial;

	[Export(PropertyHint.None, "")]
	public bool CheckForPlayerFoamExplosion = true;

	private int _bounceCount;

	private NetworkVarBool _isActive = new NetworkVarBool();

	private Vector3 _lastContactPosition;

	private float _activationSpawnTimer;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_isActive);
		_isActive.OnValueChanged += delegate
		{
			Interactable.IsInteractable = false;
		};
	}

	public void OnStart()
	{
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Combine(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
		if (AutoActivate && Entity.NetworkComponent.HasAuthority())
		{
			Activate();
		}
		InteractableComponent interactable = Interactable;
		interactable.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Combine(interactable.OnDropped, (Action<InteractableComponent, InteractableHolderComponent, bool>)delegate(InteractableComponent component, InteractableHolderComponent interactableComponent, bool wasThrown)
		{
			if (wasThrown)
			{
				Activate();
			}
		});
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public void Activate()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			_isActive.Value = true;
		}
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 113)
		{
			NetworkBranchGenerationEvent e = eventData.GetEvent<NetworkBranchGenerationEvent>();
			GenerateSpike(e.Pos, e.Normal);
		}
	}

	private void OnNewContact(PhysicsContact contact)
	{
		if ((bool)_isActive && !(_lastContactPosition.DistanceSquaredTo(contact.Position) < MinContactDistance * MinContactDistance))
		{
			_lastContactPosition = contact.Position;
			SpawnNextSpike(contact.Position, contact.Normal);
		}
	}

	private void SpawnNextSpike(Vector3 pos, Vector3 normal)
	{
		_bounceCount++;
		RigidBody3D entity = GetEntity<RigidBody3D>();
		entity.LinearVelocity = entity.LinearVelocity.Normalized() * Velocity;
		if (_bounceCount > MaxBounceCount || !LevelManager.GetActiveWorldRoot(out var worldRoot))
		{
			return;
		}
		OmniLight3D light = new OmniLight3D();
		light.OmniRange = 4f;
		light.LightColor = Colors.Green;
		worldRoot.AddChild(light, forceReadableName: false, InternalMode.Disabled);
		light.GlobalPosition = pos;
		bool isFinalBounce = _bounceCount == MaxBounceCount;
		WaitJob.Create(delegate
		{
			if (light.IsValid())
			{
				light.QueueFree();
			}
			if (this.IsValid() && Entity.NetworkComponent.HasAuthority())
			{
				GenerateSpike(pos, normal);
				Entity.NetworkComponent.SendEvent(113, new NetworkBranchGenerationEvent(pos, normal), NetworkMessageSendOption.Reliable, "Constants.EventIdExplode");
				if (isFinalBounce)
				{
					GetEntity<Node3D>().QueueFree();
				}
			}
		}, SpikeDelay);
	}

	private void GenerateSpike(Vector3 pos, Vector3 normal)
	{
		if (CheckForPlayerFoamExplosion && Player.LocalPlayer.IsValid())
		{
			Player.LocalPlayer.PlayerFallDamageComponent.CheckFoamExplosionAt(pos);
		}
		for (float i = 0f; i < SpikeLength; i += SpikeRadius)
		{
			if (ChangeMaterialOnly)
			{
				ProceduralCaveComponent.Instance.VoxelField.ChangeMaterialInSphere(pos, SpikeRadius, Material, (VoxelData voxel) => OnlyChangeMaterial == null || voxel.materialId == OnlyChangeMaterial.MaterialId);
			}
			else
			{
				ProceduralCaveComponent.Instance.VoxelField.AddSphere(pos, SpikeRadius, Material);
			}
			pos += normal * SpikeRadius;
		}
	}

	public override void _Process(double delta)
	{
		if (!Entity.NetworkComponent.HasAuthority() || !_isActive.Value || !(SpawnAfterSeconds > 0f) || !(_activationSpawnTimer < SpawnAfterSeconds))
		{
			return;
		}
		_activationSpawnTimer += (float)delta;
		if (_activationSpawnTimer >= SpawnAfterSeconds)
		{
			RigidBody3DEntity root = GetEntity<RigidBody3DEntity>();
			PhysicsContact contact = default(PhysicsContact);
			contact.Position = root.GlobalPosition;
			contact.Normal = root.LinearVelocity.Normalized();
			contact.Body = null;
			contact.Velocity = root.LinearVelocity;
			contact.IsConfirmed = true;
			contact.Rid = 0uL;
			if (Entity.ContactListenerComponent.GetIsConfirmed != null)
			{
				contact.IsConfirmed = Entity.ContactListenerComponent.GetIsConfirmed(contact);
			}
			Entity.ContactListenerComponent.TriggerNewContact(contact);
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
		return ComponentType.GenerateSpikeOnBounceComponent;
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
