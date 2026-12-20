using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerMaterialBootComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public bool Enabled;

	[Export(PropertyHint.None, "")]
	public MaterialConfig Material;

	[Export(PropertyHint.None, "")]
	public MaterialConfig OnlyChangeMaterial;

	[Export(PropertyHint.None, "")]
	public float Radius = 1f;

	[Export(PropertyHint.None, "")]
	public GameplayTag GameplayTag;

	[Export(PropertyHint.None, "")]
	public byte Identifier;

	[Export(PropertyHint.None, "")]
	public bool DisableOnGameRestart;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D Particles;

	[Export(PropertyHint.None, "")]
	public AudioClip OnEnabledClip;

	[Export(PropertyHint.None, "")]
	public AudioClip OnDisabledClip;

	private Vector3 _lastPosition;

	private bool _wasGrounded;

	private JobHandle _jobHandle;

	private NetworkVarBool _enabled = new NetworkVarBool();

	private IEntity __internalEntity;

	public bool IsEnabled => _enabled.Value;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_enabled);
		_enabled.OnValueChanged += delegate(bool b)
		{
			RigidBody3D entity = GetEntity<RigidBody3D>();
			if (b)
			{
				OnEnabledClip.Play(entity.GlobalPosition);
			}
			else
			{
				OnDisabledClip.Play(entity.GlobalPosition);
			}
			if (b && !Particles.IsEmitting())
			{
				Particles.Emitting = true;
			}
			else if (!b && Particles.IsEmitting())
			{
				Particles.Emitting = false;
			}
		};
	}

	public void OnStart()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		GameEventBus.OnGameEventReceived += OnGameEventReceived;
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		GameEventBus.OnGameEventReceived -= OnGameEventReceived;
	}

	private void OnGameEventReceived(GameplayTag tag, IGameEvent eventData)
	{
		if (tag == GameplayTags.Game_Restart && DisableOnGameRestart)
		{
			Job.Cancel(ref _jobHandle);
			Enabled = false;
			if (Entity.NetworkComponent.HasAuthority())
			{
				_enabled.Value = false;
			}
		}
	}

	public void RequestEnableForSeconds(float seconds)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			EnableForSeconds(seconds);
		}
		else
		{
			Entity.NetworkComponent.SendEvent(137, new NetworkMaterialBootStartEvent(Identifier, seconds), NetworkMessageSendOption.Reliable, "Constants.EventIdBootApplyStart");
		}
	}

	public void EnableForSeconds(float seconds)
	{
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		Enabled = true;
		_enabled.Value = true;
		Job.Cancel(ref _jobHandle);
		_jobHandle = WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				Enabled = false;
				_enabled.Value = false;
			}
		}, seconds);
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 130)
		{
			NetworkMaterialBootApplyEvent e = eventData.GetEvent<NetworkMaterialBootApplyEvent>();
			if (e.Id == Identifier)
			{
				ApplyGround(e.Pos);
			}
		}
		if (eventId == 137)
		{
			NetworkMaterialBootStartEvent e2 = eventData.GetEvent<NetworkMaterialBootStartEvent>();
			if (e2.Id == Identifier)
			{
				EnableForSeconds(e2.Duration);
			}
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		RigidBody3DEntity root = GetEntity<RigidBody3DEntity>();
		if (Entity.NetworkComponent.HasAuthority() && Enabled)
		{
			if (_wasGrounded != Entity.FirstPersonMovementComponent.IsGrounded)
			{
				_wasGrounded = Entity.FirstPersonMovementComponent.IsGrounded;
				ApplyGround(root.GlobalPosition);
			}
			if (Entity.FirstPersonMovementComponent.IsGrounded && _lastPosition.DistanceSquaredTo(root.GlobalPosition) > Radius * Radius / 4f)
			{
				_lastPosition = root.GlobalPosition;
				ApplyGround(root.GlobalPosition);
			}
		}
	}

	private void ApplyGround(Vector3 pos)
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			Entity.NetworkComponent.SendEvent(130, new NetworkMaterialBootApplyEvent(Identifier, pos), NetworkMessageSendOption.Reliable, "Constants.EventIdBootApply");
		}
		if (ProceduralCaveComponent.Instance.IsValid() && ProceduralCaveComponent.Instance.VoxelField != null)
		{
			ProceduralCaveComponent.Instance.VoxelField.ChangeMaterialInSphere(pos, Radius, Material, (VoxelData voxel) => !OnlyChangeMaterial.IsValid() || voxel.materialId == OnlyChangeMaterial.MaterialId);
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
		return ComponentType.PlayerMaterialBootComponent;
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
