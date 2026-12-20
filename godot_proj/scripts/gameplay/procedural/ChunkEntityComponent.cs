using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class ChunkEntityComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public bool SkipChunkCheck;

	[Export(PropertyHint.None, "")]
	public bool ForceNoNetwork;

	public bool IsPooled;

	public NetworkVarBool SkipChunkCheckOnStart = new NetworkVarBool();

	private NetworkVarULong _entityId = new NetworkVarULong(0uL);

	private NetworkVarVector3I _chunkId = new NetworkVarVector3I();

	private ulong _offlineEntityId;

	private Vector3I _offlineChunkId;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public Vector3I GetChunkId()
	{
		if (!ForceNoNetwork && Entity.NetworkComponent.IsValid())
		{
			return _chunkId.Value;
		}
		return _offlineChunkId;
	}

	public void SetChunkId(Vector3I id)
	{
		if (!ForceNoNetwork && Entity.NetworkComponent.IsValid())
		{
			_chunkId.Value = id;
		}
		else
		{
			_offlineChunkId = id;
		}
	}

	public ulong GetEntityId()
	{
		if (!ForceNoNetwork && Entity.NetworkComponent.IsValid())
		{
			return _entityId.Value;
		}
		return _offlineEntityId;
	}

	public void SetEntityId(ulong id)
	{
		if (!ForceNoNetwork && Entity.NetworkComponent.IsValid())
		{
			_entityId.Value = id;
		}
		else
		{
			_offlineEntityId = id;
		}
	}

	public void OnReady()
	{
		if (!ForceNoNetwork && Entity.NetworkComponent.IsValid())
		{
			Entity.NetworkComponent.RegisterVar(_chunkId);
			Entity.NetworkComponent.RegisterVar(_entityId);
			Entity.NetworkComponent.RegisterVar(SkipChunkCheckOnStart);
			SkipChunkCheckOnStart.OnValueChanged += delegate(bool b)
			{
				if (b)
				{
					SkipChunkCheck = true;
				}
			};
		}
		else
		{
			_chunkId.EmitNetworkComponentError = false;
			_entityId.EmitNetworkComponentError = false;
			SkipChunkCheckOnStart.EmitNetworkComponentError = false;
		}
	}

	public void OnStart()
	{
		if (!SkipChunkCheck && ProceduralCaveComponent.Instance.IsValid() && (ForceNoNetwork || !Entity.NetworkComponent.IsValid() || Entity.NetworkComponent.HasAuthority()))
		{
			Register();
		}
		if (Entity.HitPointsComponent.IsValid())
		{
			DeathComponent deathComponent = Entity.DeathComponent;
			deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, new Action(MarkDead));
		}
	}

	public void Register()
	{
		if (ProceduralCaveComponent.Instance.IsValid() && ProceduralCaveComponent.Instance.VoxelField.IsChunkLoadedAndShouldRender(GetChunkId()) && ProceduralCaveComponent.Instance.VoxelField != null)
		{
			ProceduralCaveComponent.Instance.VoxelField.RegisterEntityOnChunk(GetChunkId(), Entity);
		}
		else
		{
			GetEntity<Node3D>().QueueFree();
		}
	}

	public void UnRegister()
	{
		if (ProceduralCaveComponent.Instance.IsValid() && ProceduralCaveComponent.Instance.VoxelField != null)
		{
			ProceduralCaveComponent.Instance.VoxelField.UnregisterEntityOnChunk(GetChunkId(), Entity);
		}
	}

	public void OnDestroy()
	{
		if (ProceduralCaveComponent.Instance.IsValid())
		{
			ProceduralCaveComponent.Instance.MarkObjectAsDespawned(GetEntityId());
			if (ProceduralCaveComponent.Instance.VoxelField != null)
			{
				ProceduralCaveComponent.Instance.VoxelField.UnregisterEntityOnChunk(GetChunkId(), Entity);
			}
		}
	}

	public void MarkDead()
	{
		if (ProceduralCaveComponent.Instance.IsValid())
		{
			ProceduralCaveComponent.Instance.MarkObjectAsDead(GetEntityId());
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
		return ComponentType.ChunkEntityComponent;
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
