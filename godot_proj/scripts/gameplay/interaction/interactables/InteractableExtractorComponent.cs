using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableExtractorComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public int ClodAmount = 3;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D ThrowParticles;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D DisappearParticles;

	[Export(PropertyHint.None, "")]
	public Node3D SpawnTransform;

	[Export(PropertyHint.None, "")]
	public AudioClip ThrowClip;

	[Export(PropertyHint.None, "")]
	public float ThrowDelay = 0.2f;

	[Export(PropertyHint.None, "")]
	public float ThrowPower = 10f;

	[Export(PropertyHint.None, "")]
	public Vector3 Spin = new Vector3(5f, 5f, 5f);

	[Export(PropertyHint.None, "")]
	public Vector3 RandomSpin = new Vector3(3f, 3f, 3f);

	[Export(PropertyHint.None, "")]
	public float InitialDelay = 1f;

	[Export(PropertyHint.None, "")]
	public float DisappearDelay = 1f;

	private bool _isSpawningClods;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		StickyComponent stickyComponent = Entity.StickyComponent;
		stickyComponent.OnStuck = (Action<StickyComponent, PhysicsContact>)Delegate.Combine(stickyComponent.OnStuck, (Action<StickyComponent, PhysicsContact>)delegate(StickyComponent stickyComponent2, PhysicsContact stuckTo)
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				Entity.NetworkComponent.CanChangeOwner = false;
				Interactable.IsInteractable = false;
				SpawnClods(stuckTo);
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
		if (eventId == 146)
		{
			if (_isSpawningClods)
			{
				return;
			}
			_isSpawningClods = true;
			NetworkEventInt e = eventData.GetEvent<NetworkEventInt>();
			if (e.Value != -1)
			{
				MaterialConfig material = ProceduralCaveComponent.Instance.GetMaterialForId((byte)e.Value);
				SpawnClodsWithMaterial(material);
			}
			else
			{
				SpawnClodsWithMaterial(null);
			}
		}
		if (eventId == 179 && !_isSpawningClods)
		{
			_isSpawningClods = true;
			SpawnScene(null, eventData.GetEvent<NetworkEventInt>().Value);
		}
	}

	private void SpawnClods(PhysicsContact contact)
	{
		if (_isSpawningClods)
		{
			return;
		}
		_isSpawningClods = true;
		PhysicsBody3D stuckTo = contact.Body;
		if (Entity.NetworkComponent.HasAuthority())
		{
			if (!stuckTo.IsValid())
			{
				InstancedObjectEntry instanceObject = InstancedObjectManager.Instance.GetInstance(contact.Rid);
				if (instanceObject != null)
				{
					SpawnScene(instanceObject.Config.RealScene, 1, delegate(IEntity obj)
					{
						if (obj.InteractableTreasureChestComponent.IsValid())
						{
							obj.InteractableTreasureChestComponent.MakeInteractableImmediately.Value = true;
						}
					});
					Entity.NetworkComponent.SendEvent(179, new NetworkEventInt(1), NetworkMessageSendOption.Reliable, "Constants.EventIdTriggerExtractorGeneric");
					return;
				}
			}
			if (stuckTo.IsValid())
			{
				IEntity entity = stuckTo as IEntity;
				if (entity != null && entity.ExtractableComponent.IsValid())
				{
					ExtractableComponent extractable = entity.ExtractableComponent;
					if (extractable.MaterialOverride.IsValid())
					{
						HandleMaterialClodSpawn();
						return;
					}
					PackedScene scene = extractable.Scene;
					if (!scene.IsValid() && extractable.IsSelfNetworkComponent)
					{
						scene = Network.PrefabManager.GetPrefab(entity.NetworkComponent.PrefabIndex)?.GetOrLoadPrefab();
					}
					SpawnScene(scene, extractable.Amount, delegate(IEntity obj)
					{
						if (obj.InteractableTreasureChestComponent.IsValid())
						{
							obj.InteractableTreasureChestComponent.MakeInteractableImmediately.Value = true;
						}
						if (obj.GenerateBlobOnContactComponent.IsValid() && entity.GenerateBlobOnContactComponent.IsValid())
						{
							obj.GenerateBlobOnContactComponent.MaterialId.Value = entity.GenerateBlobOnContactComponent.MaterialId.Value;
						}
					});
					Entity.NetworkComponent.SendEvent(179, new NetworkEventInt(extractable.Amount), NetworkMessageSendOption.Reliable, "Constants.EventIdTriggerExtractorGeneric");
					return;
				}
			}
			HandleMaterialClodSpawn();
		}
		else
		{
			SpawnClodsWithMaterial(null);
		}
	}

	private void HandleMaterialClodSpawn(MaterialConfig materialOverride = null)
	{
		Entity.NetworkComponent.SendEvent(146, new NetworkEventInt(materialOverride.IsValid() ? materialOverride.MaterialId : (-1)), NetworkMessageSendOption.Reliable, "Constants.EventIdTriggerExtractorMaterial");
		if (materialOverride.IsValid())
		{
			SpawnClodsWithMaterial(materialOverride);
			return;
		}
		Vector3 pos = GetEntity<Node3D>().GlobalPosition;
		Vector3 dir = ProceduralCaveComponent.Instance.VoxelField.VoxelNormalFunction(pos.X, pos.Y, pos.Z);
		if (dir.IsZeroApprox())
		{
			dir = Vector3.Down;
		}
		ProceduralCaveComponent.Instance.VoxelField.RaycastMaterialId(pos - dir * 0.1f, dir * 0.2f, out var materialId);
		MaterialConfig material = ProceduralCaveComponent.Instance.GetMaterialForId(materialId);
		SpawnClodsWithMaterial(material);
	}

	private void SpawnScene(PackedScene scene, int amount, Action<IEntity> onSpawn = null)
	{
		for (int i = 0; i < amount; i++)
		{
			int index = i;
			WaitJob.Create(delegate
			{
				if (ThrowParticles.IsValid())
				{
					ThrowParticles.Restart();
				}
				if (SpawnTransform.IsValid())
				{
					if (ThrowClip.IsValid())
					{
						ThrowClip.Play(SpawnTransform.GlobalPosition);
					}
					if (Entity.IsEntityValid() && Entity.NetworkComponent.HasAuthority())
					{
						if (scene.IsValid())
						{
							RigidBody3D rigidBody3D = Network.ComponentManager.SpawnNetworkPrefab(scene).RootNode as RigidBody3D;
							IEntity obj = rigidBody3D as IEntity;
							rigidBody3D.GlobalPosition = SpawnTransform.GlobalPosition;
							rigidBody3D.GlobalRotation = SpawnTransform.GlobalRotation;
							rigidBody3D.Freeze = false;
							rigidBody3D.LookAtSafe(rigidBody3D.GlobalPosition - rigidBody3D.GlobalBasis.Z, Vector3.Up);
							rigidBody3D.LinearVelocity = rigidBody3D.GlobalBasis.Z * ThrowPower;
							Vector3 zero = Vector3.Zero;
							zero.X = (float)GD.RandRange(0f - RandomSpin.X, RandomSpin.X) + (float)((GD.RandRange(0, 100) >= 50) ? 1 : (-1)) * Spin.X;
							zero.Y = (float)GD.RandRange(0f - RandomSpin.Y, RandomSpin.Y) + (float)((GD.RandRange(0, 100) >= 50) ? 1 : (-1)) * Spin.Y;
							zero.Z = (float)GD.RandRange(0f - RandomSpin.Z, RandomSpin.Z) + (float)((GD.RandRange(0, 100) >= 50) ? 1 : (-1)) * Spin.Z;
							rigidBody3D.AngularVelocity = zero;
							onSpawn?.Invoke(obj);
						}
						Node3D root = GetEntity<Node3D>();
						if (root.IsValid() && index == amount - 1)
						{
							WaitJob.Create(delegate
							{
								if (root.IsValid())
								{
									if (DisappearParticles.IsValid())
									{
										DisappearParticles.Reparent(root.GetParentNode3D());
										DisappearParticles.Restart();
									}
									root.Visible = false;
									WaitJob.Create(delegate
									{
										if (DisappearParticles.IsValid())
										{
											DisappearParticles.QueueFree();
										}
										if (Entity.IsEntityValid() && Entity.NetworkComponent.HasAuthority() && root.IsValid())
										{
											root.QueueFree();
										}
									}, 1.0);
								}
							}, DisappearDelay);
						}
					}
				}
			}, ThrowDelay * (float)i + InitialDelay);
		}
	}

	private void SpawnClodsWithMaterial(MaterialConfig material)
	{
		SpawnScene(material.IsValid() ? material.ExtractorChunkScene : null, ClodAmount, delegate(IEntity entity)
		{
			if (entity.GenerateBlobOnContactComponent.IsValid() && material.IsValid())
			{
				entity.GenerateBlobOnContactComponent.MaterialId.Value = material.MaterialId;
			}
		});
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
		return ComponentType.InteractableExtractorComponent;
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
