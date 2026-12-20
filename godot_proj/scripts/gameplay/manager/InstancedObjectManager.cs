using System;
using System.Collections.Generic;
using Godot;

[GlobalClass]
public partial class InstancedObjectManager : Node3DEntity
{
	public static InstancedObjectManager Instance;

	private readonly Dictionary<ulong, InstancedObjectEntry> _byBody = new Dictionary<ulong, InstancedObjectEntry>();

	private readonly Dictionary<Vector3I, List<ulong>> _byVoxel = new Dictionary<Vector3I, List<ulong>>();

	private readonly Dictionary<Vector3I, List<ulong>> _byChunkId = new Dictionary<Vector3I, List<ulong>>();

	private readonly Dictionary<ulong, ulong> _entityIdToRid = new Dictionary<ulong, ulong>();

	public int CurrentNumInstances => _byBody.Count;

	public int CurrentVoxelNumInstances => _byVoxel.Count;

	public int CurrentVoxelRegistrations { get; private set; }

	public List<InstancedObjectEntry> Instances
	{
		get
		{
			List<InstancedObjectEntry> result = new List<InstancedObjectEntry>(_byBody.Count);
			foreach (InstancedObjectEntry entry in _byBody.Values)
			{
				result.Add(entry);
			}
			return result;
		}
	}

	public override void _EnterTree()
	{
		Instance = this;
		NetworkComponent networkComponent = base.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	public override void _ExitTree()
	{
		NetworkComponent networkComponent = base.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
		DespawnAll();
	}

	public void DespawnAll()
	{
		foreach (InstancedObjectEntry value in _byBody.Values)
		{
			Free(value);
		}
		_byBody.Clear();
		_byVoxel.Clear();
		_byChunkId.Clear();
		_entityIdToRid.Clear();
		CurrentVoxelRegistrations = 0;
	}

	public InstancedObjectEntry GetInstance(ulong rid)
	{
		if (_byBody.TryGetValue(rid, out var b))
		{
			return b;
		}
		return null;
	}

	public void AddInstance(InstancedObjectConfig config, Transform3D xform, ulong entityId)
	{
		World3D world = GetWorld3D();
		InstancedObjectEntry b = new InstancedObjectEntry
		{
			Xform = xform,
			Config = config,
			EntityId = entityId
		};
		b.MeshInstance = RenderingServer.InstanceCreate();
		RenderingServer.InstanceSetBase(b.MeshInstance, config.Mesh.GetRid());
		RenderingServer.InstanceSetScenario(b.MeshInstance, world.Scenario);
		RenderingServer.InstanceSetTransform(b.MeshInstance, xform);
		if (config.OverrideMaterial.IsValid())
		{
			RenderingServer.InstanceSetSurfaceOverrideMaterial(b.MeshInstance, 0, config.OverrideMaterial.GetRid());
		}
		b.Body = PhysicsServer3D.BodyCreate();
		PhysicsServer3D.BodySetMode(b.Body, PhysicsServer3D.BodyMode.Static);
		PhysicsServer3D.BodyAddShape(b.Body, config.Shape.GetRid());
		PhysicsServer3D.BodySetSpace(b.Body, world.Space);
		PhysicsServer3D.BodySetState(b.Body, PhysicsServer3D.BodyState.Transform, xform);
		PhysicsServer3D.BodyAttachObjectInstanceId(b.Body, GetInstanceId());
		if (config.ParticleDrawMesh != null)
		{
			b.Particles = RenderingServer.ParticlesCreate();
			RenderingServer.ParticlesSetMode(b.Particles, RenderingServer.ParticlesMode.Mode3D);
			RenderingServer.ParticlesSetAmount(b.Particles, config.ParticleAmount);
			RenderingServer.ParticlesSetLifetime(b.Particles, config.ParticleLifetime);
			RenderingServer.ParticlesSetSpeedScale(b.Particles, config.ParticleSpeedscale);
			RenderingServer.ParticlesSetProcessMaterial(b.Particles, config.ProcessMaterial.GetRid());
			RenderingServer.ParticlesSetDrawPasses(b.Particles, 1);
			RenderingServer.ParticlesSetDrawPassMesh(b.Particles, 0, config.ParticleDrawMesh.GetRid());
			RenderingServer.ParticlesSetCustomAabb(b.Particles, config.ParticleAabb);
			RenderingServer.ParticlesSetEmissionTransform(b.Particles, xform);
			RenderingServer.ParticlesSetEmitting(b.Particles, emitting: true);
			b.ParticlesInstance = RenderingServer.InstanceCreate();
			RenderingServer.InstanceSetBase(b.ParticlesInstance, b.Particles);
			RenderingServer.InstanceSetScenario(b.ParticlesInstance, world.Scenario);
			RenderingServer.InstanceSetTransform(b.ParticlesInstance, xform);
		}
		_byBody[b.Body.Id] = b;
		_entityIdToRid[entityId] = b.Body.Id;
		if (config.IsChest)
		{
			Vector3I pos = xform.Origin.RoundToVector3I();
			b.VoxelPosition = pos;
			if (base.NetworkComponent.HasAuthority() && ProceduralCaveComponent.Instance.IsValid() && ProceduralCaveComponent.Instance.VoxelField != null)
			{
				CurrentVoxelRegistrations++;
				ProceduralCaveComponent.Instance.VoxelField.AddVoxelChangedNotification(b.VoxelPosition, 1, OnVoxelChanged);
			}
			for (int x = -1; x <= 1; x++)
			{
				for (int y = -1; y <= 1; y++)
				{
					for (int z = -1; z <= 1; z++)
					{
						RegisterToVoxel(b.VoxelPosition + new Vector3I(x, y, z), b.Body);
					}
				}
			}
		}
		if (ProceduralCaveComponent.Instance.IsValid() && ProceduralCaveComponent.Instance.VoxelField != null)
		{
			Vector3I chunkId = ProceduralCaveComponent.Instance.VoxelField.GetChunkIdFromWorldPosition(xform.Origin);
			if (_byChunkId.TryGetValue(chunkId, out var rids))
			{
				rids.Add(b.Body.Id);
				return;
			}
			_byChunkId[chunkId] = new List<ulong> { b.Body.Id };
		}
	}

	private void RegisterToVoxel(Vector3I pos, Rid rid)
	{
		if (_byVoxel.TryGetValue(pos, out var list))
		{
			list.Add(rid.Id);
			return;
		}
		_byVoxel[pos] = new List<ulong> { rid.Id };
	}

	private void UnregisterFromVoxel(Vector3I pos, Rid rid)
	{
		if (_byVoxel.TryGetValue(pos, out var list))
		{
			list.Remove(rid.Id);
			if (list.Count == 0)
			{
				_byVoxel.Remove(pos);
			}
		}
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId != 182)
		{
			return;
		}
		NetworkDigOutEvent e = eventData.GetEvent<NetworkDigOutEvent>();
		bool num = _entityIdToRid.TryGetValue(e.EntityId, out var rid);
		ProceduralCaveComponent cave = ProceduralCaveComponent.Instance;
		bool alreadyDead = cave.IsValid() && cave.IsObjectMarkedAsDead(e.EntityId);
		if (cave.IsValid())
		{
			cave.MarkObjectAsDead(e.EntityId);
		}
		if (num)
		{
			DigOut(rid, skipNetwork: true);
		}
		else if (!alreadyDead && e.PrefabIndex >= 0 && LevelManager.Instance.IsValid() && LevelManager.Instance.NetworkComponent.HasAuthority())
		{
			Node3D real = Network.ComponentManager.InternalSpawnNetworkPrefab(e.PrefabIndex, Network.ComponentManager.GenerateNetworkId(), Network.LobbyManager.LocalLobbyMember.Index).RootNode as Node3D;
			if (real.IsValid())
			{
				real.GlobalTransform = new Transform3D(new Basis(e.Rotation), e.Position);
			}
			AddChunkPhysics(real);
		}
	}

	public void NotifyChunkUnloadedEntities(Vector3I chunkId)
	{
		if (_byChunkId.TryGetValue(chunkId, out var rids))
		{
			for (int i = rids.Count - 1; i >= 0; i--)
			{
				DespawnInstance(rids[i]);
			}
		}
	}

	private void OnVoxelChanged(Vector3 pos, VoxelData value)
	{
		Vector3 worldPos = pos + ProceduralCaveComponent.Instance.VoxelField.WorldOffset;
		if (!_byVoxel.TryGetValue(worldPos.RoundToVector3I(), out var list))
		{
			return;
		}
		for (int i = list.Count - 1; i >= 0; i--)
		{
			InstancedObjectEntry b = _byBody[list[i]];
			if (IsDugOut(b.VoxelPosition))
			{
				DigOut(b.Body.Id, skipNetwork: false, fromVoxelChange: true);
			}
		}
	}

	private bool IsDugOut(Vector3I pos)
	{
		return ProceduralCaveComponent.Instance.VoxelField.GetVoxelAtWorldPosition(pos).density > 0f;
	}

	public void DespawnInstance(ulong rid)
	{
		if (_byBody.Remove(rid, out var b))
		{
			UnregisterRid(b);
			Free(b);
		}
	}

	public Node3D DigOut(ulong body, bool skipNetwork = false, bool fromVoxelChange = false)
	{
		if (!_byBody.Remove(body, out var b))
		{
			return null;
		}
		Node3D real = null;
		if (LevelManager.Instance.IsValid() && LevelManager.Instance.NetworkComponent.HasAuthority())
		{
			real = Network.ComponentManager.SpawnNetworkPrefab(b.Config.RealScene).RootNode as Node3D;
			if (real.IsValid())
			{
				real.GlobalTransform = b.Xform;
			}
			AddChunkPhysics(real);
		}
		if (!skipNetwork)
		{
			base.NetworkComponent.SendEvent(182, new NetworkDigOutEvent(b.EntityId, b.Xform.Origin, b.Xform.Basis.GetRotationQuaternion(), Network.PrefabManager.GetPrefabIndex(b.Config.RealScene)), NetworkMessageSendOption.Reliable, "Constants.EventIdDigOutInstancedObject");
		}
		UnregisterRid(b);
		if (ProceduralCaveComponent.Instance.IsValid())
		{
			ProceduralCaveComponent.Instance.MarkObjectAsDead(b.EntityId);
		}
		if (b.Config.IsChest)
		{
			bool isHost = LevelManager.Instance.IsValid() && LevelManager.Instance.NetworkComponent.HasAuthority();
			if (fromVoxelChange ? isHost : (!skipNetwork))
			{
				DigOutTerrainAt(b.Xform.Origin);
			}
			b.Config.DigOutSound.Play(b.Xform.Origin);
		}
		Free(b);
		return real;
	}

	private static void AddChunkPhysics(Node3D real)
	{
		if (real is RigidBody3D && real is IEntity entity && !entity.ChunkPhysicsObjectComponent.IsValid())
		{
			real.AddChild(new ChunkPhysicsObjectComponent
			{
				Name = new StringName("ChunkPhysicsObjectComponent"),
				UnfreezeAfterTimeout = false,
				CheckInterval = 10
			}, forceReadableName: false, InternalMode.Disabled);
		}
	}

	private void UnregisterRid(InstancedObjectEntry b)
	{
		_entityIdToRid.Remove(b.EntityId);
		if (b.Config.IsChest)
		{
			for (int x = -1; x <= 1; x++)
			{
				for (int y = -1; y <= 1; y++)
				{
					for (int z = -1; z <= 1; z++)
					{
						UnregisterFromVoxel(b.VoxelPosition + new Vector3I(x, y, z), b.Body);
					}
				}
			}
			if (base.NetworkComponent.HasAuthority() && ProceduralCaveComponent.Instance.IsValid() && ProceduralCaveComponent.Instance.VoxelField != null)
			{
				CurrentVoxelRegistrations--;
				ProceduralCaveComponent.Instance.VoxelField.RemoveVoxelChangedNotification(b.VoxelPosition, OnVoxelChanged);
			}
		}
		if (!ProceduralCaveComponent.Instance.IsValid() || ProceduralCaveComponent.Instance.VoxelField == null)
		{
			return;
		}
		ProceduralCaveComponent.Instance.MarkObjectAsDespawned(b.EntityId);
		Vector3I chunkId = ProceduralCaveComponent.Instance.VoxelField.GetChunkIdFromWorldPosition(b.Xform.Origin);
		if (_byChunkId.TryGetValue(chunkId, out var rids))
		{
			rids.Remove(b.Body.Id);
			if (rids.Count == 0)
			{
				_byChunkId.Remove(chunkId);
			}
		}
	}

	private void DigOutTerrainAt(Vector3 pos)
	{
		VoxelData voxel = ProceduralCaveComponent.Instance.VoxelField.GetVoxelAtWorldPosition(pos);
		Vector3 normal = ProceduralCaveComponent.Instance.VoxelField.VoxelNormalFunction(pos.X, pos.Y, pos.Z);
		if (normal.IsZeroApprox())
		{
			normal = Vector3.Up;
		}
		ExplosionManager.Instance.DoShovel(pos, normal, voxel.materialId, 1f, spawnChunk: false);
	}

	private static void Free(InstancedObjectEntry b)
	{
		RenderingServer.FreeRid(b.MeshInstance);
		PhysicsServer3D.FreeRid(b.Body);
		if (b.ParticlesInstance.IsValid)
		{
			RenderingServer.FreeRid(b.ParticlesInstance);
		}
		if (b.Particles.IsValid)
		{
			RenderingServer.FreeRid(b.Particles);
		}
	}
}
