using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class DiggingMineComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Area3D Trigger;

	[Export(PropertyHint.None, "")]
	public bool BounceFromWalls;

	[Export(PropertyHint.None, "")]
	public bool DisableVisualsOnTrigger = true;

	[Export(PropertyHint.None, "")]
	public bool TriggerOnDeath;

	[Export(PropertyHint.None, "")]
	public bool StartDirIsNormal;

	[Export(PropertyHint.None, "")]
	public Vector3 StartDirModifier = Vector3.Zero;

	[Export(PropertyHint.None, "")]
	public float StartDirMultiplier = 1f;

	[Export(PropertyHint.None, "")]
	public bool DetonateOnVoxelChange;

	[Export(PropertyHint.None, "")]
	public float BranchLength = 10f;

	[Export(PropertyHint.None, "")]
	public float BranchRadius = 0.5f;

	[Export(PropertyHint.None, "")]
	public float BranchSpawnDelay = 0.1f;

	[Export(PropertyHint.None, "")]
	public float BranchRandomness = 0.4f;

	[Export(PropertyHint.None, "")]
	public float TriggerDelay = -1f;

	[Export(PropertyHint.None, "")]
	public Vector3 DirectionModifier = new Vector3(0f, -0.2f, 0f);

	[Export(PropertyHint.None, "")]
	public float HorizontalAdjust = -1f;

	[Export(PropertyHint.None, "")]
	public bool Cut = true;

	[Export(PropertyHint.None, "")]
	public MaterialConfig BranchMaterial;

	[Export(PropertyHint.None, "")]
	public bool SetMaterialAround;

	[Export(PropertyHint.None, "")]
	public float SetMaterialAroundRadius;

	[Export(PropertyHint.None, "")]
	public PackedScene LightPointScene;

	[Export(PropertyHint.None, "")]
	public AudioClip BreakAudio;

	[Export(PropertyHint.None, "")]
	public AudioClip TriggerAudio;

	[Export(PropertyHint.None, "")]
	public PackedScene BubbleScene;

	[Export(PropertyHint.None, "")]
	public bool BubbleSceneIsSelf;

	[Export(PropertyHint.None, "")]
	public float BubbleChance = -1f;

	[Export(PropertyHint.None, "")]
	public bool UseGroundMaterialForFirstVoxel;

	[Export(PropertyHint.None, "")]
	public MaterialConfig GroundMaterialToUseOnFirstVoxel;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D ParticlesOnTrigger;

	[Export(PropertyHint.None, "")]
	public DynamicParticleSystem DynamicParticles;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D DiggingPlayer;

	private float _currentDensity;

	private bool _isActivated;

	private Pcg32 _random;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		if (ProceduralCaveComponent.Instance.IsValid())
		{
			Node3D root = GetEntity<Node3D>();
			_random = new Pcg32(ProceduralCaveComponent.Instance.GetPositionSeed(root.GlobalPosition.RoundToVector3I()));
		}
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		if (Trigger.IsValid())
		{
			Trigger.BodyEntered += OnBodyEntered;
		}
		if (TriggerOnDeath)
		{
			DeathComponent deathComponent = Entity.DeathComponent;
			deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, (Action)delegate
			{
				_isActivated = true;
				TriggerBranch();
			});
		}
		if (DetonateOnVoxelChange && ProceduralCaveComponent.Instance.IsValid() && ProceduralCaveComponent.Instance.VoxelField != null)
		{
			Vector3I pos = GetEntity<Node3D>().GlobalPosition.RoundToVector3I();
			ProceduralCaveComponent.Instance.VoxelField.AddVoxelChangedNotification(pos, 1, OnVoxelChanged);
			_currentDensity = ProceduralCaveComponent.Instance.VoxelField.GetVoxelAtWorldPosition(pos).density;
		}
		if (!Entity.PickaxeHittableComponent.IsValid())
		{
			return;
		}
		PickaxeHittableComponent pickaxeHittableComponent = Entity.PickaxeHittableComponent;
		pickaxeHittableComponent.OnHit = (Action<Vector3, IEntity>)Delegate.Combine(pickaxeHittableComponent.OnHit, (Action<Vector3, IEntity>)delegate
		{
			if (!_isActivated)
			{
				_isActivated = true;
				TriggerBranch();
			}
		});
	}

	private void OnBodyEntered(Node3D body)
	{
		if (body is RigidBody3D { Freeze: false } && !_isActivated)
		{
			_isActivated = true;
			TriggerBranch();
		}
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		if (DetonateOnVoxelChange && ProceduralCaveComponent.Instance.IsValid() && ProceduralCaveComponent.Instance.VoxelField != null)
		{
			ProceduralCaveComponent.Instance.VoxelField.RemoveVoxelChangedNotification(OnVoxelChanged);
		}
	}

	private void OnVoxelChanged(Vector3 pos, VoxelData value)
	{
		if (value.density > 0f && value.density > _currentDensity && !_isActivated)
		{
			_isActivated = true;
			TriggerBranch();
		}
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 113)
		{
			NetworkDiggingMineExplodeEvent e = eventData.GetEvent<NetworkDiggingMineExplodeEvent>();
			GenerateBranch(e.Pos, e.Normal, e.Index);
			GetEntity<Node3D>().Visible = false;
		}
	}

	private void TriggerBranch()
	{
		Entity.NetworkTransformComponent.IsStatic = false;
		if (TriggerDelay <= 0f)
		{
			ScheduleGenerateBranchOnPhysicsTick();
			return;
		}
		if (Entity.LightBlinkComponent.IsValid())
		{
			Entity.LightBlinkComponent.StartBlinking();
		}
		WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				if (Entity.LightBlinkComponent.IsValid())
				{
					Entity.LightBlinkComponent.StopBlinking();
				}
				ScheduleGenerateBranchOnPhysicsTick();
			}
		}, TriggerDelay);
	}

	private void ScheduleGenerateBranchOnPhysicsTick()
	{
		MainThreadDispatcher.Instance.EnqueuePhysics(delegate
		{
			if (this.IsValid())
			{
				GenerateBranch();
			}
		});
	}

	private void GenerateBranch()
	{
		Node3D root = GetEntity<Node3D>();
		if (ParticlesOnTrigger.IsValid())
		{
			ParticlesOnTrigger.Reparent(root.GetParent());
			ParticlesOnTrigger.Emitting = true;
			WaitJob.Create(delegate
			{
				if (ParticlesOnTrigger.IsValid())
				{
					ParticlesOnTrigger.QueueFree();
				}
			}, 1.0);
		}
		if (DisableVisualsOnTrigger)
		{
			root.Visible = false;
		}
		TriggerAudio.Play(root.GlobalPosition);
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		Vector3 origin = root.GlobalPosition;
		(origin - ProceduralCaveComponent.Instance.VoxelField.WorldOffset).RoundToVector3I();
		Vector3 dir = RandomDirection();
		if (StartDirIsNormal)
		{
			dir = -root.GlobalBasis.Y * StartDirMultiplier;
		}
		if (!StartDirModifier.IsZeroApprox())
		{
			dir = (dir + StartDirModifier).Normalized();
		}
		Node3D lightNode = null;
		lightNode = Network.ComponentManager.SpawnNetworkPrefab(LightPointScene).RootNode as Node3D;
		lightNode.GlobalPosition = origin;
		for (int j = 0; (float)j < BranchLength; j++)
		{
			int index = j;
			dir += RandomDirection() * BranchRandomness;
			if (BounceFromWalls && PhysicsHelper.RaycastGround(root.GetWorld3D().DirectSpaceState, origin, origin + dir, out var _, out var normal, out var _))
			{
				dir = dir.Bounce(normal);
			}
			dir = (dir + DirectionModifier).Normalized();
			if (HorizontalAdjust > 0f)
			{
				dir.Y *= HorizontalAdjust;
				dir = dir.Normalized();
			}
			Vector3 target = origin;
			Vector3 branchNormal = dir;
			WaitJob.Create(delegate
			{
				if (Entity.IsEntityValid())
				{
					GenerateBranch(target, branchNormal, index);
					Entity.NetworkComponent.SendEvent(113, new NetworkDiggingMineExplodeEvent(target, branchNormal, index), NetworkMessageSendOption.Reliable, "Constants.EventIdExplode");
				}
			}, BranchSpawnDelay * (float)(j + 1));
			origin += dir;
			Vector3 from = target;
			Vector3 to = origin;
			WaitJob.Create(delegate
			{
				LerpJob.Create(delegate(LerpJob lerpJob, float p)
				{
					if (lightNode.IsValid() && root.IsValid())
					{
						lightNode.GlobalPosition = from.Lerp(to, p);
						if (!DisableVisualsOnTrigger && root.IsValid())
						{
							root.GlobalPosition = lightNode.GlobalPosition;
							Vector3 up = (from - to).Normalized();
							root.LookAtSafe(root.GlobalPosition - up.Cross(root.GlobalBasis.X).Normalized(), up);
						}
					}
				}, delegate
				{
				}, BranchSpawnDelay);
			}, BranchSpawnDelay * (float)j);
		}
		WaitJob.Create(delegate
		{
			if (lightNode.IsValid())
			{
				lightNode.QueueFree();
			}
			if (Entity.IsEntityValid() && Entity.NetworkComponent.HasAuthority())
			{
				GetEntity<Node3D>().QueueFree();
			}
		}, (BranchLength + 1f) * BranchSpawnDelay);
	}

	private void SpawnBubble(Vector3 pos, Vector3 normal, float radius)
	{
		float angle = _random.Next(0, 360);
		Vector3 leafPosition = new Basis(normal, angle) * normal.Cross(Vector3.Up).Normalized() * radius;
		Vector3 rotation = default(Transform3D).LookingAtSafe(leafPosition + normal, leafPosition).Basis.GetEuler(EulerOrder.Yxz);
		rotation.X = Mathf.RadToDeg(rotation.X);
		rotation.Y = Mathf.RadToDeg(rotation.Y);
		rotation.Z = Mathf.RadToDeg(rotation.Z);
		PackedScene scene = BubbleScene;
		if (BubbleSceneIsSelf)
		{
			NetworkPrefabsConfigItem prefabItem = Network.PrefabManager.GetPrefab(Entity.NetworkComponent.PrefabIndex);
			if (prefabItem.IsValid())
			{
				scene = prefabItem.GetOrLoadPrefab();
			}
		}
		ProceduralCaveComponent.Instance.SpawnProceduralEntity(pos + leafPosition, networked: true, scene, rotation, null);
	}

	private void GenerateBranch(Vector3 pos, Vector3 normal, int index)
	{
		if (!ProceduralCaveComponent.Instance.IsValid() || ProceduralCaveComponent.Instance.VoxelField == null)
		{
			return;
		}
		if (Entity.NetworkComponent.HasAuthority() && BubbleChance > 0f)
		{
			ulong seed = ProceduralCaveComponent.Instance.GetPositionSeed(pos.RoundToVector3I());
			if ((float)new Pcg32(seed).Next(0, 100) < BubbleChance)
			{
				SpawnBubble(pos, normal, BranchRadius + 0.2f);
			}
		}
		if (DiggingPlayer.IsValid() && !DiggingPlayer.IsPlaying())
		{
			DiggingPlayer.Play();
		}
		BreakAudio.Play(pos);
		MaterialConfig material = BranchMaterial;
		if (UseGroundMaterialForFirstVoxel && index <= 2 && ProceduralCaveComponent.Instance.VoxelField.GetVoxelAtWorldPosition(pos).materialId == GroundMaterialToUseOnFirstVoxel.MaterialId)
		{
			material = GroundMaterialToUseOnFirstVoxel;
		}
		if (DynamicParticles.IsValid() && Player.LocalPlayer.IsValid() && Player.LocalPlayer.CameraShakeComponent.GetCurrentCameraPosition().DistanceSquaredTo(pos) < 20f)
		{
			SpawnRandomParticle(pos);
		}
		ProceduralCaveComponent.Instance.VoxelField.AddSphere(pos, BranchRadius, material, Cut);
		ProceduralCaveComponent.Instance.VoxelField.ClearInstancedMeshesAtPosition(pos, BranchRadius + 1f);
		if (SetMaterialAround)
		{
			ProceduralCaveComponent.Instance.VoxelField.ChangeMaterialInSphere(pos, SetMaterialAroundRadius, material);
		}
	}

	private void SpawnRandomParticle(Vector3 pos)
	{
		MaterialConfig material = GetBiomeMaterialAt(pos);
		DynamicParticleManager.Instance.SpawnParticleSystem(DynamicParticles, pos, material.ParticleColor);
	}

	private MaterialConfig GetBiomeMaterialAt(Vector3 pos)
	{
		int index = ProceduralCaveComponent.Instance.VoxelField.GetVoxelAtWorldPosition(pos).materialId;
		return ProceduralCaveComponent.Instance.GetMaterialForId(index);
	}

	private Vector3 RandomDirection()
	{
		Vector3 dir = Vector3.Zero;
		dir.X = _random.Next(-1f, 1f);
		dir.Y = _random.Next(-1f, 1f);
		dir.Z = _random.Next(-1f, 1f);
		return dir.Normalized();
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
		return ComponentType.DiggingMineComponent;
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
