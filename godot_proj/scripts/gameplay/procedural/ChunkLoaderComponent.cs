using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class ChunkLoaderComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Vector2I ChunksToLoadLeft = new Vector2I(2, 3);

	[Export(PropertyHint.None, "")]
	public Vector2I ChunksToLoadRight = new Vector2I(2, 3);

	[Export(PropertyHint.None, "")]
	public Vector2I ChunksToLoadBack = new Vector2I(2, 3);

	[Export(PropertyHint.None, "")]
	public Vector2I ChunksToLoadForward = new Vector2I(2, 3);

	[Export(PropertyHint.None, "")]
	public Vector2I ChunksToLoadUp = new Vector2I(1, 3);

	[Export(PropertyHint.None, "")]
	public Vector2I ChunksToLoadDown = new Vector2I(3, 4);

	[Export(PropertyHint.None, "")]
	public float ChunkLoad2DDistance = 2.3f;

	[Export(PropertyHint.None, "")]
	public Vector2I ImposterChunksToLoadLeftRight = new Vector2I(2, 2);

	[Export(PropertyHint.None, "")]
	public Vector2I ImposterChunksToLoadBackForward = new Vector2I(2, 2);

	[Export(PropertyHint.None, "")]
	public Vector2I ImposterChunksToLoadUpDown = new Vector2I(2, 2);

	[Export(PropertyHint.None, "")]
	public bool DontShowMeshesForOtherClients = true;

	public bool VisuallyLoadMeshes = true;

	private static readonly List<Vector3I> ChunksToUnload = new List<Vector3I>(128);

	private Vector3I _oldChunkPosition = new Vector3I(-10, -10, -10);

	private readonly List<Vector3I> _loadedChunks = new List<Vector3I>();

	private readonly HashSet<Vector3I> _loadedChunkSet = new HashSet<Vector3I>();

	private HashSet<Vector3I> _imposterChunks = new HashSet<Vector3I>();

	private HashSet<Vector3I> _nextImposterChunks = new HashSet<Vector3I>();

	private readonly HashSet<Vector3I> _chunksToLoadSet = new HashSet<Vector3I>();

	private IEntity __internalEntity;

	public List<Vector3I> LoadedChunks => _loadedChunks;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		GameEventBus.OnGameEventReceived += OnGameEventReceived;
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Combine(instance.OnPostLevelLoad, new Action(ResetChunks));
		if (!Entity.NetworkComponent.HasAuthority() && DontShowMeshesForOtherClients)
		{
			SetVisuallyLoadMesh(load: false);
		}
	}

	public void OnDestroy()
	{
		if (ProceduralCaveComponent.Instance.IsValid() && ProceduralCaveComponent.Instance.VoxelField != null)
		{
			foreach (Vector3I chunk in _loadedChunks)
			{
				ProceduralCaveComponent.Instance.VoxelField.RemoveChunkLoader(chunk, this);
			}
		}
		_loadedChunks.Clear();
		_loadedChunkSet.Clear();
		_imposterChunks.Clear();
		GameEventBus.OnGameEventReceived -= OnGameEventReceived;
		LevelManager instance = LevelManager.Instance;
		instance.OnPostLevelLoad = (Action)Delegate.Remove(instance.OnPostLevelLoad, new Action(ResetChunks));
	}

	public void SetVisuallyLoadMesh(bool load)
	{
		VisuallyLoadMeshes = load;
		if (!ProceduralCaveComponent.Instance.IsValid() || ProceduralCaveComponent.Instance.VoxelField == null)
		{
			return;
		}
		foreach (Vector3I loadedChunk in LoadedChunks)
		{
			ProceduralCaveComponent.Instance.VoxelField.GetChunkWithId(loadedChunk)?.UpdateShouldShowVisually();
		}
	}

	public void ResetChunks()
	{
		if (ProceduralCaveComponent.Instance.IsValid() && ProceduralCaveComponent.Instance.VoxelField != null)
		{
			foreach (Vector3I chunk in _loadedChunks)
			{
				ProceduralCaveComponent.Instance.VoxelField.RemoveChunkLoader(chunk, this);
			}
		}
		_loadedChunks.Clear();
		_loadedChunkSet.Clear();
		_imposterChunks.Clear();
		_oldChunkPosition += new Vector3I(-10, -10, -10);
		if (Entity.ChunkPhysicsObjectComponent.IsValid())
		{
			Entity.ChunkPhysicsObjectComponent.Reset();
		}
	}

	private void OnGameEventReceived(GameplayTag tag, IGameEvent eventData)
	{
		if (tag == GameplayTags.Game_Restart)
		{
			ResetChunks();
		}
	}

	private List<Vector3I> GetLoadedChunksAround(Vector3I pos)
	{
		List<Vector3I> chunks = new List<Vector3I>();
		for (int x = -ChunksToLoadLeft.X; x <= ChunksToLoadRight.X; x++)
		{
			for (int y = -ChunksToLoadDown.X; y <= ChunksToLoadUp.X; y++)
			{
				for (int z = -ChunksToLoadBack.X; z <= ChunksToLoadForward.X; z++)
				{
					if (!((float)(x * x + z * z) > ChunkLoad2DDistance * ChunkLoad2DDistance))
					{
						chunks.Add(new Vector3I(pos.X + x, pos.Y + y, pos.Z + z));
					}
				}
			}
		}
		return chunks;
	}

	private bool IsOutsideOfUnloadBounds(Vector3I chunkPos, Vector3I pos)
	{
		chunkPos -= pos;
		if (chunkPos.X < -ChunksToLoadLeft.Y || chunkPos.X > ChunksToLoadRight.Y)
		{
			return true;
		}
		if (chunkPos.Y < -ChunksToLoadDown.Y || chunkPos.Y > ChunksToLoadUp.Y)
		{
			return true;
		}
		if (chunkPos.Z < -ChunksToLoadBack.Y || chunkPos.Z > ChunksToLoadForward.Y)
		{
			return true;
		}
		return false;
	}

	private void UpdateChunksAround(Vector3 pos)
	{
		if (!ProceduralCaveComponent.Instance.IsValid() || ProceduralCaveComponent.Instance.VoxelField == null)
		{
			return;
		}
		VoxelField3D field = ProceduralCaveComponent.Instance.VoxelField;
		Vector3I currentChunk = field.GetChunkIdFromWorldPosition(pos);
		if (!(currentChunk != _oldChunkPosition))
		{
			return;
		}
		ChunksToUnload.Clear();
		List<Vector3I> chunksToLoad = GetLoadedChunksAround(currentChunk);
		_chunksToLoadSet.Clear();
		foreach (Vector3I chunk in chunksToLoad)
		{
			_chunksToLoadSet.Add(chunk);
		}
		foreach (Vector3I chunk2 in _loadedChunks)
		{
			if (!_chunksToLoadSet.Contains(chunk2) && IsOutsideOfUnloadBounds(chunk2, currentChunk))
			{
				ChunksToUnload.Add(chunk2);
			}
		}
		foreach (Vector3I chunk3 in ChunksToUnload)
		{
			_loadedChunks.Remove(chunk3);
			_loadedChunkSet.Remove(chunk3);
			field.RemoveChunkLoader(chunk3, this);
		}
		_nextImposterChunks.Clear();
		foreach (Vector3I chunk4 in chunksToLoad)
		{
			if (_loadedChunkSet.Add(chunk4))
			{
				field.AddChunkLoader(chunk4, this);
				_loadedChunks.Add(chunk4);
			}
			HandleImposterLoad(chunk4, currentChunk);
		}
		HashSet<Vector3I> nextImposterChunks = _nextImposterChunks;
		HashSet<Vector3I> imposterChunks = _imposterChunks;
		_imposterChunks = nextImposterChunks;
		_nextImposterChunks = imposterChunks;
		_oldChunkPosition = currentChunk;
	}

	private void HandleImposterLoad(Vector3I chunkPos, Vector3I pos)
	{
		Vector3I initialChunkId = chunkPos;
		chunkPos -= pos;
		if (chunkPos.X >= -ImposterChunksToLoadLeftRight.X && chunkPos.X <= ImposterChunksToLoadLeftRight.Y && chunkPos.Y >= -ImposterChunksToLoadUpDown.Y && chunkPos.Y <= ImposterChunksToLoadUpDown.X && chunkPos.Z >= -ImposterChunksToLoadBackForward.X && chunkPos.Z <= ImposterChunksToLoadBackForward.Y)
		{
			_nextImposterChunks.Add(initialChunkId);
			if (!_imposterChunks.Contains(initialChunkId))
			{
				ProceduralCaveComponent.Instance.VoxelField.AddChunkImposterLoader(initialChunkId, this);
			}
		}
	}

	public override void _Process(double delta)
	{
		VoxelChunk3DComponent.ApplyPendingColliders();
		UpdateChunksAround(base.GlobalPosition);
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
		return ComponentType.ChunkLoaderComponent;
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
