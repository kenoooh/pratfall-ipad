using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class GenerateBridgeTrajectoryComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public MaterialConfig Material;

	[Export(PropertyHint.None, "")]
	public float BridgeRadius = 1f;

	[Export(PropertyHint.None, "")]
	public float Velocity = 10f;

	[Export(PropertyHint.None, "")]
	public float MinTravelDistance = 1f;

	[Export(PropertyHint.None, "")]
	public float MaxTravelDistance = 20f;

	[Export(PropertyHint.None, "")]
	public float MaxDuration = 6f;

	[Export(PropertyHint.None, "")]
	public float SpawnDelay = 0.1f;

	[Export(PropertyHint.None, "")]
	public float StartGrowDelay = 1f;

	[Export(PropertyHint.None, "")]
	public float GrowYOffset;

	[Export(PropertyHint.None, "")]
	public PackedScene LightPointScene;

	[Export(PropertyHint.None, "")]
	public float MinDistanceToStart = 1f;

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

	private List<Vector3> _bridgePositions = new List<Vector3>();

	private Vector3 _lastPosition;

	private float _currentTravelDistance;

	private NetworkVarBool _isActive = new NetworkVarBool();

	private List<(Mesh, Vector3, int)> _spawnedLeafs = new List<(Mesh, Vector3, int)>();

	private PlayerMonitorComponent _playerMonitor;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_isActive);
	}

	public void OnStart()
	{
		ContactListenerComponent contactListenerComponent = Entity.ContactListenerComponent;
		contactListenerComponent.OnNewContact = (Action<PhysicsContact>)Delegate.Combine(contactListenerComponent.OnNewContact, new Action<PhysicsContact>(OnNewContact));
		InteractableComponent interactable = Interactable;
		interactable.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Combine(interactable.OnDropped, (Action<InteractableComponent, InteractableHolderComponent, bool>)delegate(InteractableComponent component, InteractableHolderComponent interactableComponent, bool wasThrown)
		{
			if (wasThrown)
			{
				if (Entity.NetworkComponent.HasAuthority())
				{
					_isActive.Value = true;
					Entity.NetworkComponent.CanChangeOwner = false;
				}
				Interactable.IsInteractable = false;
				RigidBody3D entity = GetEntity<RigidBody3D>();
				_lastPosition = entity.GlobalPosition;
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
		if (eventId == 127)
		{
			NetworkBranchGenerationEvent e = eventData.GetEvent<NetworkBranchGenerationEvent>();
			GenerateBridge(e.Pos, e.Normal);
		}
	}

	private void OnNewContact(PhysicsContact contact)
	{
		if (!_isActive)
		{
			return;
		}
		_isActive.Value = false;
		WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				GenerateBridge();
			}
		}, StartGrowDelay);
	}

	public override void _PhysicsProcess(double delta)
	{
		RigidBody3D root = GetEntity<RigidBody3D>();
		if (Entity.NetworkComponent.HasAuthority() && (bool)_isActive && root.GlobalPosition.DistanceSquaredTo(_lastPosition) >= MinTravelDistance * MinTravelDistance)
		{
			float distance = root.GlobalPosition.DistanceTo(_lastPosition);
			_currentTravelDistance += distance;
			if (_currentTravelDistance >= MinTravelDistance)
			{
				_bridgePositions.Add(_lastPosition + Vector3.Up * GrowYOffset);
			}
			if (_currentTravelDistance >= MaxTravelDistance)
			{
				GenerateBridge();
				_isActive.Value = false;
			}
			else
			{
				_lastPosition = root.GlobalPosition;
			}
		}
	}

	private void GenerateBridge()
	{
		if (!Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		Node3D lightNode = Network.ComponentManager.SpawnNetworkPrefab(LightPointScene).RootNode as Node3D;
		int index = 0;
		if (_bridgePositions.Count > 0)
		{
			lightNode.GlobalPosition = _bridgePositions[0];
			Vector3 lastPos = _bridgePositions[0];
			for (int i = _bridgePositions.Count - 1; i >= 0; i--)
			{
				Vector3 pos = _bridgePositions[i];
				if (!(pos.DistanceSquaredTo(lastPos) < MinDistanceToStart * MinDistanceToStart))
				{
					Vector3 nextPos = _bridgePositions[Mathf.Max(0, i - 1)];
					Vector3 normal = (nextPos - pos).Normalized();
					if (normal.IsZeroApprox() && _bridgePositions.Count > 1)
					{
						List<Vector3> bridgePositions = _bridgePositions;
						Vector3 vector = bridgePositions[bridgePositions.Count - 1];
						List<Vector3> bridgePositions2 = _bridgePositions;
						normal = (vector - bridgePositions2[bridgePositions2.Count - 2]).Normalized();
					}
					WaitJob.Create(delegate
					{
						if (this.IsValid())
						{
							if (!normal.IsZeroApprox())
							{
								GenerateBridge(pos, normal);
								Entity.NetworkComponent.SendEvent(127, new NetworkBranchGenerationEvent(pos, normal), NetworkMessageSendOption.Reliable, "Constants.EventIdGenerateBranch");
							}
							LerpJob.Create(delegate(LerpJob lerpJob, float p)
							{
								if (lightNode.IsValid())
								{
									lightNode.GlobalPosition = pos.Lerp(nextPos, p);
									if (lightNode.GlobalPosition.DistanceSquaredTo(nextPos) > 0.0001f)
									{
										lightNode.LookAtSafe(nextPos, Vector3.Up);
									}
								}
							}, delegate
							{
							}, SpawnDelay);
						}
					}, (float)index * SpawnDelay);
					index++;
				}
			}
		}
		RigidBody3D root = GetEntity<RigidBody3D>();
		WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				root.QueueFree();
			}
			if (lightNode.IsValid())
			{
				lightNode.QueueFree();
			}
		}, (float)index * SpawnDelay);
	}

	private void GenerateBridge(Vector3 pos, Vector3 normal)
	{
		if (ProceduralCaveComponent.Instance.IsValid() && ProceduralCaveComponent.Instance.VoxelField != null)
		{
			ProceduralCaveComponent.Instance.VoxelField.AddSphere(pos, BridgeRadius, Material);
		}
		LeafGrowerHelper.GrowLeafs(pos, normal, LeafMeshes, LeafAmountRange, BridgeRadius * LeafRadiusPercent, LeafLerpDuration, LeafScaleCurve, ref _spawnedLeafs, ref _playerMonitor, LeafBaseScale);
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
		return ComponentType.GenerateBridgeTrajectoryComponent;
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
