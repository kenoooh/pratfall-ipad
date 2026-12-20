using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableDrillerComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public MaterialConfig Material;

	[Export(PropertyHint.None, "")]
	public bool AutoStart;

	[Export(PropertyHint.None, "")]
	public float RotationLerpSpeed = 1f;

	[Export(PropertyHint.None, "")]
	public float DrillSpeed = 4f;

	[Export(PropertyHint.None, "")]
	public float FlySpeed = 10f;

	[Export(PropertyHint.None, "")]
	public float DrillDuration = 10f;

	[Export(PropertyHint.None, "")]
	public float DrillRadius = 1.5f;

	[Export(PropertyHint.None, "")]
	public float DrillDistance = 0.5f;

	[Export(PropertyHint.None, "")]
	public float DrillHitWallDelay = 1f;

	[Export(PropertyHint.None, "")]
	public ushort DrillDamage = 50;

	[Export(PropertyHint.None, "")]
	public bool LimitDistance;

	[Export(PropertyHint.None, "")]
	public float MaxDistance = 20f;

	[Export(PropertyHint.None, "")]
	public RayCast3D DrillTipCast;

	[Export(PropertyHint.None, "")]
	public RayCast3D FlyCheckCast;

	[Export(PropertyHint.None, "")]
	public Node3D DrillPosition;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D DrillAudio;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D DrillWallAudio;

	[Export(PropertyHint.None, "")]
	public AudioClip HitWallAudio;

	[Export(PropertyHint.None, "")]
	public SpotLight3D Light;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D HittingWallParticles;

	[Export(PropertyHint.None, "")]
	public DynamicParticleSystem DynamicParticles;

	[Export(PropertyHint.None, "")]
	public int NumParticlesWall = 2;

	[Export(PropertyHint.None, "")]
	public int NumParticlesDrilling = 5;

	[Export(PropertyHint.None, "")]
	public int NumParticlesBreakThrough = 20;

	[Export(PropertyHint.None, "")]
	public float SpawnDynamicParticleInterval = 0.1f;

	[Export(PropertyHint.None, "")]
	public AudioClip BreakThroughSound;

	private NetworkVarBool _isDrilling = new NetworkVarBool();

	private NetworkVarBool _isFlying = new NetworkVarBool();

	private NetworkVarBool _isHittingWall = new NetworkVarBool();

	private NetworkVarVector3 _drillDirection = new NetworkVarVector3();

	private JobHandle _hitWallDelayJob;

	private Vector3 _lastDrillPosition;

	private float _currentDrillTime;

	private float _dynamicParticleTime;

	private Vector3 _startPosition;

	private bool _hasStarted;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_isDrilling);
		Entity.NetworkComponent.RegisterVar(_drillDirection);
		Entity.NetworkComponent.RegisterVar(_isFlying);
		Entity.NetworkComponent.RegisterVar(_isHittingWall);
		Node3D root = GetEntity<Node3D>();
		_startPosition = root.GlobalPosition;
		_isDrilling.OnValueChanged += delegate(bool b)
		{
			if (b)
			{
				Light.Visible = true;
			}
		};
		_isHittingWall.OnValueChanged += delegate(bool b)
		{
			HittingWallParticles.Emitting = b;
			if (b)
			{
				DrillWallAudio.Play();
				HitWallAudio.Play(DrillPosition.GlobalPosition);
			}
			else
			{
				DrillWallAudio.Stop();
			}
		};
		_isFlying.OnValueChanged += delegate(bool b)
		{
			Entity.ShakeComponent.Enabled = !b;
		};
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
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 113)
		{
			Drill(eventData.GetEvent<NetworkEventVector3>().Value);
		}
	}

	public void StartDrilling()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			RigidBody3D root = GetEntity<RigidBody3D>();
			_lastDrillPosition = root.GlobalPosition;
			_isDrilling.Value = true;
			_drillDirection.Value = root.GlobalBasis.Z;
			CheckInitialFlying();
		}
		DrillAudio.Play();
	}

	private void CheckInitialFlying()
	{
		_isFlying.Value = true;
		RigidBody3D root = GetEntity<RigidBody3D>();
		Vector3 from = root.GlobalPosition - root.GlobalBasis.Z;
		Vector3 to = root.GlobalPosition + root.GlobalBasis.Z;
		if (PhysicsHelper.RaycastGround(root.GetWorld3D().DirectSpaceState, from, to, out var _, out var _, out var _))
		{
			_isFlying.Value = false;
			Drill(root.GlobalPosition);
			Entity.NetworkComponent.SendEvent(113, new NetworkEventVector3(root.GlobalPosition), NetworkMessageSendOption.Reliable, "Constants.EventIdExplode");
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		if (AutoStart && !_hasStarted)
		{
			_hasStarted = true;
			StartDrilling();
		}
		RigidBody3D root = GetEntity<RigidBody3D>();
		if (!_isDrilling)
		{
			return;
		}
		if (!_isFlying)
		{
			_dynamicParticleTime += (float)delta;
			if (_dynamicParticleTime >= SpawnDynamicParticleInterval)
			{
				_dynamicParticleTime -= SpawnDynamicParticleInterval;
				DynamicParticles.NumParticles = (_isHittingWall ? NumParticlesWall : NumParticlesDrilling);
				SpawnRandomParticle(root.GlobalPosition);
			}
		}
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		if (!_isFlying && !FlyCheckCast.IsColliding())
		{
			_isFlying.Value = true;
			Job.Cancel(ref _hitWallDelayJob);
			_isHittingWall.Value = false;
		}
		if (DrillTipCast.IsColliding() && (bool)_isFlying)
		{
			_isFlying.Value = false;
			if (!_hitWallDelayJob.IsValid())
			{
				_isHittingWall.Value = true;
				RigidBody3D drillRoot = root;
				_hitWallDelayJob = WaitJob.Create(delegate
				{
					if (this.IsValid())
					{
						_isHittingWall.Value = false;
						DynamicParticles.NumParticles = NumParticlesBreakThrough;
						SpawnRandomParticle(drillRoot.GlobalPosition);
						BreakThroughSound.Play(drillRoot.GlobalPosition);
					}
				}, DrillHitWallDelay);
			}
		}
		float speed = (_isFlying ? FlySpeed : DrillSpeed);
		if ((bool)_isHittingWall)
		{
			speed = 0f;
		}
		root.GlobalPosition += _drillDirection.Value * speed * (float)delta;
		_currentDrillTime += (float)delta;
		if (!_isHittingWall && _lastDrillPosition.DistanceSquaredTo(root.GlobalPosition) >= DrillDistance * DrillDistance)
		{
			Drill(_lastDrillPosition);
			Entity.NetworkComponent.SendEvent(113, new NetworkEventVector3(_lastDrillPosition), NetworkMessageSendOption.Reliable, "Constants.EventIdExplode");
			DealDamageToObjects(_lastDrillPosition);
			_lastDrillPosition = root.GlobalPosition;
		}
		if (LimitDistance)
		{
			if (_startPosition.DistanceSquaredTo(root.GlobalPosition) >= MaxDistance * MaxDistance)
			{
				root.QueueFree();
			}
		}
		else if (_currentDrillTime >= DrillDuration)
		{
			root.QueueFree();
		}
	}

	private void DealDamageToObjects(Vector3 pos)
	{
		ExplosionManager.Instance.IterateEntitiesInRadius(pos, DrillRadius, delegate(IEntity entity)
		{
			if (this.IsValid() && !(entity is Player) && entity.HitPointsComponent.IsValid())
			{
				entity.HitPointsComponent.RequestDamage(DrillDamage);
			}
		});
	}

	private void SpawnRandomParticle(Vector3 pos)
	{
		MaterialConfig material = GetBiomeMaterialAt(pos);
		if (material.IsValid() && DynamicParticleManager.Instance.IsValid())
		{
			DynamicParticleManager.Instance.SpawnParticleSystem(DynamicParticles, pos, material.ParticleColor);
		}
	}

	private MaterialConfig GetBiomeMaterialAt(Vector3 pos)
	{
		if (!ProceduralCaveComponent.Instance.IsValid() || ProceduralCaveComponent.Instance.VoxelField == null)
		{
			return null;
		}
		int index = ProceduralCaveComponent.Instance.VoxelField.GetVoxelAtWorldPosition(pos).materialId;
		return ProceduralCaveComponent.Instance.GetMaterialForId(index);
	}

	private void Drill(Vector3 pos)
	{
		if (ProceduralCaveComponent.Instance.IsValid() && ProceduralCaveComponent.Instance.VoxelField != null)
		{
			ProceduralCaveComponent.Instance.VoxelField.AddSphere(pos, DrillRadius, Material, cut: true);
			ProceduralCaveComponent.Instance.VoxelField.ClearInstancedMeshesAtPosition(pos, DrillRadius + 1f);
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
		return ComponentType.InteractableDrillerComponent;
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
