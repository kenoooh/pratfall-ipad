using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InverseExplosionSnakeComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public MaterialConfig Material;

	[Export(PropertyHint.None, "")]
	public int Branches = 3;

	[Export(PropertyHint.None, "")]
	public bool UseCustomGameSettingsForMaterial = true;

	[Export(PropertyHint.None, "")]
	public float BranchLength = 10f;

	[Export(PropertyHint.None, "")]
	public float BranchRadius = 0.5f;

	[Export(PropertyHint.None, "")]
	public float BranchSpawnStepLength = 1f;

	[Export(PropertyHint.None, "")]
	public float BranchSpawnDelay = 0.1f;

	[Export(PropertyHint.None, "")]
	public float BranchRandomness = 0.4f;

	[Export(PropertyHint.None, "")]
	public float GenerationDelay = 1f;

	[Export(PropertyHint.None, "")]
	public bool SpawnLights;

	[Export(PropertyHint.None, "")]
	public PackedScene LightPointScene;

	[Export(PropertyHint.None, "")]
	public bool GenerateInsideTerrain;

	[Export(PropertyHint.None, "")]
	public bool GenerateTerrain = true;

	[Export(PropertyHint.None, "")]
	public bool GenerateSmallBlob;

	[Export(PropertyHint.None, "")]
	public float SmallBlobRadius = 1f;

	[Export(PropertyHint.None, "")]
	public bool GrowLeafs = true;

	[Export(PropertyHint.None, "")]
	public Vector2I LeafAmountRange = new Vector2I(0, 3);

	[Export(PropertyHint.None, "")]
	public Mesh[] LeafMeshes;

	[Export(PropertyHint.None, "")]
	public float LeafLerpDuration = 0.2f;

	[Export(PropertyHint.None, "")]
	public Curve LeafScaleCurve;

	[Export(PropertyHint.None, "")]
	public float LeafBaseScale = 1f;

	[Export(PropertyHint.None, "")]
	public float LeafRadiusPercent = 0.7f;

	public Action OnBeforeSpawnBranches;

	private bool _isActivated;

	private bool _isGenerating;

	private List<(Mesh, Vector3, int)> _spawnedLeafs = new List<(Mesh, Vector3, int)>();

	private PlayerMonitorComponent _playerMonitor;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		InteractableComponent interactable = Interactable;
		interactable.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Combine(interactable.OnDropped, (Action<InteractableComponent, InteractableHolderComponent, bool>)delegate(InteractableComponent component, InteractableHolderComponent interactableComponent, bool wasThrown)
		{
			if (wasThrown)
			{
				if (Entity.NetworkComponent.HasAuthority())
				{
					_isActivated = true;
					Entity.NetworkComponent.CanChangeOwner = false;
				}
				Interactable.IsInteractable = false;
			}
		});
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Combine(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void OnNewContact(PhysicsContact obj)
	{
		if (!_isActivated || _isGenerating)
		{
			return;
		}
		_isGenerating = true;
		WaitJob.Create(delegate
		{
			MainThreadDispatcher.Instance.EnqueuePhysics(delegate
			{
				if (this.IsValid())
				{
					GenerateBranches();
				}
			});
		}, GenerationDelay);
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Remove(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		switch (eventId)
		{
		case 127:
		{
			NetworkGenerateBranchEvent e2 = eventData.GetEvent<NetworkGenerateBranchEvent>();
			GenerateBranch(e2.Pos, e2.Normal, e2.MatId);
			break;
		}
		case 162:
		{
			NetworkGenerateBranchEvent e = eventData.GetEvent<NetworkGenerateBranchEvent>();
			DoGenerateSmallBlob(e.Pos, ProceduralCaveComponent.Instance.GetMaterialForId(e.MatId));
			break;
		}
		}
	}

	private void DoGenerateSmallBlob(Vector3 pos, MaterialConfig material)
	{
		ProceduralCaveComponent.Instance.VoxelField.AddSphere(pos, SmallBlobRadius, material, cut: false, null, isSetup: false, null, UseCustomGameSettingsForMaterial);
	}

	private void GenerateBranches()
	{
		OnBeforeSpawnBranches?.Invoke();
		RigidBody3D root = GetEntity<RigidBody3D>();
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		Pcg32 random = new Pcg32(0uL);
		if (ProceduralCaveComponent.Instance.IsValid())
		{
			random = new Pcg32(ProceduralCaveComponent.Instance.GetPositionSeed(root.GlobalPosition.RoundToVector3I()));
		}
		if (GenerateSmallBlob)
		{
			DoGenerateSmallBlob(root.GlobalPosition, Material);
			Entity.NetworkComponent.SendEvent(162, new NetworkGenerateBranchEvent(root.GlobalPosition, Vector3.Up, Material.MaterialId), NetworkMessageSendOption.Reliable, "Constants.EventIdGenerateSmallBranchBlob");
		}
		for (int i = 0; i < Branches; i++)
		{
			Vector3 origin = root.GlobalPosition;
			(origin - ProceduralCaveComponent.Instance.VoxelField.WorldOffset).RoundToVector3I();
			Vector3 dir = ProceduralCaveComponent.Instance.VoxelField.VoxelNormalFunction(origin.X, origin.Y, origin.Z);
			if (dir.IsZeroApprox())
			{
				dir = Vector3.Up;
			}
			if (GenerateInsideTerrain)
			{
				dir *= -1f;
				origin += dir * BranchRadius * 0.5f;
			}
			Node3D lightNode = null;
			if (SpawnLights)
			{
				NetworkSpawnResult result = Network.ComponentManager.SpawnNetworkPrefab(LightPointScene);
				if (result.IsValid())
				{
					lightNode = result.RootNode as Node3D;
					if (lightNode.IsValid())
					{
						lightNode.GlobalPosition = origin;
						(lightNode as IEntity).AudioPlayerComponent.TargetTrackIndex = i;
					}
				}
			}
			for (int j = 0; (float)j < BranchLength; j++)
			{
				Vector3 target = origin;
				Vector3 branchNormal = dir;
				WaitJob.Create(delegate
				{
					if (Entity.IsEntityValid())
					{
						GenerateBranch(target, branchNormal, Material.MaterialId);
						Entity.NetworkComponent.SendEvent(127, new NetworkGenerateBranchEvent(target, branchNormal, Material.MaterialId), NetworkMessageSendOption.Reliable, "Constants.EventIdGenerateBranch");
					}
				}, BranchSpawnDelay * (float)(j + 1));
				dir = (dir + RandomDirection(ref random) * BranchRandomness).Normalized();
				Vector3 pos2;
				Vector3 normal2;
				Node obj2;
				if (GenerateInsideTerrain)
				{
					if (PhysicsHelper.RaycastGround(root.GetWorld3D().DirectSpaceState, origin + dir * BranchSpawnStepLength, origin, out var _, out var normal, out var _))
					{
						dir = dir.Bounce(normal);
					}
				}
				else if (PhysicsHelper.RaycastGround(root.GetWorld3D().DirectSpaceState, origin, origin + dir * BranchSpawnStepLength, out pos2, out normal2, out obj2))
				{
					dir = dir.Bounce(normal2);
				}
				origin += dir * BranchSpawnStepLength;
				if (!SpawnLights)
				{
					continue;
				}
				Vector3 from = target;
				Vector3 to = origin;
				WaitJob.Create(delegate
				{
					LerpJob.Create(delegate(LerpJob lerpJob, float p)
					{
						if (lightNode.IsValid())
						{
							lightNode.GlobalPosition = from.Lerp(to, p);
							lightNode.LookAtSafe(to, Vector3.Up);
						}
					}, delegate
					{
					}, BranchSpawnDelay);
				}, BranchSpawnDelay * (float)j);
			}
			if (!SpawnLights)
			{
				continue;
			}
			WaitJob.Create(delegate
			{
				if (lightNode.IsValid())
				{
					lightNode.QueueFree();
				}
			}, (BranchLength + 1f) * BranchSpawnDelay);
		}
		WaitJob.Create(delegate
		{
			if (root.IsValid())
			{
				root.QueueFree();
			}
		}, (BranchLength + 2f) * BranchSpawnDelay);
	}

	private void GenerateBranch(Vector3 pos, Vector3 normal, byte materialId)
	{
		MaterialConfig mat = ProceduralCaveComponent.Instance.GetMaterialForId(materialId);
		if (GenerateTerrain)
		{
			ProceduralCaveComponent.Instance.VoxelField.AddSphere(pos, BranchRadius, mat, cut: false, null, isSetup: false, null, UseCustomGameSettingsForMaterial);
		}
		else
		{
			ProceduralCaveComponent.Instance.VoxelField.ChangeMaterialInSphere(pos, BranchRadius, mat);
		}
		if (GrowLeafs)
		{
			LeafGrowerHelper.GrowLeafs(pos, normal, LeafMeshes, LeafAmountRange, BranchRadius * LeafRadiusPercent, LeafLerpDuration, LeafScaleCurve, ref _spawnedLeafs, ref _playerMonitor, LeafBaseScale);
		}
	}

	private Vector3 RandomDirection(ref Pcg32 random)
	{
		Vector3 dir = Vector3.Zero;
		dir.X = random.Next(-1f, 1f);
		dir.Y = random.Next(-1f, 1f);
		dir.Z = random.Next(-1f, 1f);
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
		return ComponentType.InverseExplosionSnakeComponent;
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
