#define INCLUDE_LOGGING
#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Godot;

public class VoxelField3D
{
	private struct VoxelChangedRegion
	{
		public Vector3I Center;

		public int Radius;

		public Action<Vector3, VoxelData> Callback;

		public bool Contains(Vector3I pos)
		{
			if (Math.Abs(pos.X - Center.X) <= Radius && Math.Abs(pos.Y - Center.Y) <= Radius)
			{
				return Math.Abs(pos.Z - Center.Z) <= Radius;
			}
			return false;
		}
	}

	private sealed class UnloadedVoxelCache
	{
		public bool Active;

		public Vector3I Min;

		public int Size;

		public int Stamp;

		public VoxelData[] Values;

		public int[] Stamps;
	}

	public static double ActionBudgetInFrameTimeScale = 0.20000000298023224;

	public int ChunkSize;

	public float MinDistanceToPlayers = 1f;

	public Vector3 WorldOffset;

	public Func<float, float, float, VoxelData> VoxelFunction;

	public Func<float, float, float, Vector3> VoxelNormalFunction;

	public Action<Vector3I> OnChunkImposterLoaded;

	public static Action<Vector3> OnGoldMined;

	public readonly bool[] MaterialsThatCannotBeReplaced = new bool[256];

	public ConcurrentDictionary<Vector3I, VoxelChunk3DComponent> Chunks = new ConcurrentDictionary<Vector3I, VoxelChunk3DComponent>();

	public Dictionary<Vector3I, VoxelChunk3DComponent> ChunksInLoading = new Dictionary<Vector3I, VoxelChunk3DComponent>();

	public ConcurrentDictionary<Vector3I, VoxelChunk3DComponent> CustomChunks = new ConcurrentDictionary<Vector3I, VoxelChunk3DComponent>();

	public ConcurrentDictionary<int, VoxelChunk3DComponent> ChunkNumberMapping = new ConcurrentDictionary<int, VoxelChunk3DComponent>();

	public ConcurrentDictionary<Vector3I, ConcurrentDictionary<Vector3I, VoxelData>> PreLoadModifiedVoxels = new ConcurrentDictionary<Vector3I, ConcurrentDictionary<Vector3I, VoxelData>>();

	public Dictionary<Vector3I, List<IEntity>> EntityChunkMapping = new Dictionary<Vector3I, List<IEntity>>();

	public Dictionary<Vector3I, List<ChunkInstanceMeshMapping>> InstancedMeshChunkMapping = new Dictionary<Vector3I, List<ChunkInstanceMeshMapping>>();

	public Func<Vector3, Vector3I, VoxelChunk3DComponent> CreateChunk;

	public ConcurrentQueue<VoxelChunk3DComponent> ChunksNeedingUpdate = new ConcurrentQueue<VoxelChunk3DComponent>();

	public ConcurrentDictionary<int, ConcurrentQueue<VoxelChunk3DComponent>> ChunksNeedingThreadUpdate = new ConcurrentDictionary<int, ConcurrentQueue<VoxelChunk3DComponent>>();

	private Dictionary<Vector3I, List<VoxelChangedRegion>> VoxelChangedNotifications = new Dictionary<Vector3I, List<VoxelChangedRegion>>();

	private Dictionary<Action<Vector3, VoxelData>, List<VoxelChangedRegion>> VoxelChangedRegistrations = new Dictionary<Action<Vector3, VoxelData>, List<VoxelChangedRegion>>();

	private int _threadCount = 4;

	private List<ReusableThread> _updateThreads = new List<ReusableThread>();

	private bool _hasWriteLock;

	private bool _writeRequested;

	private int _threadWriteLock;

	private Queue<Action> _updateActions = new Queue<Action>();

	private Queue<Action> _loaderActions = new Queue<Action>();

	private int _chunkNumber;

	private bool _shutdown;

	private List<Vector3I> _voxelChangedList = new List<Vector3I>();

	private bool _notifyVoxelChanges = true;

	private List<VoxelChunk3DComponent> _chunksToRequeue = new List<VoxelChunk3DComponent>();

	private readonly Vector3ISet _cachedMaterialChanges = new Vector3ISet();

	private bool _notifyGoldCallback = true;

	private const int UnloadedCacheMargin = 3;

	[ThreadStatic]
	private static UnloadedVoxelCache _unloadedCache;

	public float DebugDurationThreadLock;

	public int GetActionsCount()
	{
		return _updateActions.Count + _loaderActions.Count;
	}

	public VoxelField3D(int size)
	{
		ChunkSize = size;
		_threadCount = Mathf.Max(1, System.Environment.ProcessorCount - 1);
		for (int i = 0; i < _threadCount; i++)
		{
			ChunksNeedingThreadUpdate.AddOrUpdate(i, (int key) => new ConcurrentQueue<VoxelChunk3DComponent>(), (int key, ConcurrentQueue<VoxelChunk3DComponent> old) => new ConcurrentQueue<VoxelChunk3DComponent>());
			ReusableThread thread = new ReusableThread($"VoxelUpdate{i}", ThreadPriority.Lowest);
			int offset = i;
			thread.Start(delegate
			{
				UpdateChunksInThread(offset);
			});
			_updateThreads.Add(thread);
		}
		VoxelFunction = (float x, float y, float z) => SampleField(x, y, z);
		VoxelNormalFunction = delegate(float x, float y, float z)
		{
			float num = 0.01f;
			float x2 = SampleField(x + num, y, z).density - SampleField(x - num, y, z).density;
			float y2 = SampleField(x, y + num, z).density - SampleField(x, y - num, z).density;
			float z2 = SampleField(x, y, z + num).density - SampleField(x, y, z - num).density;
			return new Vector3(x2, y2, z2).Normalized();
		};
	}

	public void AddVoxelChangedNotification(Vector3I pos, int radius, Action<Vector3, VoxelData> callback)
	{
		VoxelChangedRegion region = new VoxelChangedRegion
		{
			Center = pos - (Vector3I)WorldOffset,
			Radius = Math.Max(0, radius),
			Callback = callback
		};
		Vector3I minChunk = GetChunkIdFromLocalPosition(region.Center - Vector3I.One * region.Radius);
		Vector3I maxChunk = GetChunkIdFromLocalPosition(region.Center + Vector3I.One * region.Radius);
		for (int x = minChunk.X; x <= maxChunk.X; x++)
		{
			for (int y = minChunk.Y; y <= maxChunk.Y; y++)
			{
				for (int z = minChunk.Z; z <= maxChunk.Z; z++)
				{
					Vector3I chunkId = new Vector3I(x, y, z);
					if (!VoxelChangedNotifications.TryGetValue(chunkId, out var list))
					{
						list = new List<VoxelChangedRegion>();
						VoxelChangedNotifications[chunkId] = list;
					}
					list.Add(region);
				}
			}
		}
		if (!VoxelChangedRegistrations.TryGetValue(callback, out var registrations))
		{
			registrations = new List<VoxelChangedRegion>();
			VoxelChangedRegistrations[callback] = registrations;
		}
		registrations.Add(region);
	}

	public void AddVoxelChangedNotification(Vector3I pos, Action<Vector3, VoxelData> callback)
	{
		AddVoxelChangedNotification(pos, 0, callback);
	}

	public void RemoveVoxelChangedNotification(Vector3I pos, Action<Vector3, VoxelData> callback)
	{
		if (!VoxelChangedRegistrations.TryGetValue(callback, out var registrations))
		{
			return;
		}
		Vector3I center = pos - (Vector3I)WorldOffset;
		for (int i = 0; i < registrations.Count; i++)
		{
			if (!(registrations[i].Center != center))
			{
				RemoveRegion(registrations[i]);
				registrations.RemoveAt(i);
				if (registrations.Count == 0)
				{
					VoxelChangedRegistrations.Remove(callback);
				}
				break;
			}
		}
	}

	public void RemoveVoxelChangedNotification(Action<Vector3, VoxelData> callback)
	{
		if (!VoxelChangedRegistrations.TryGetValue(callback, out var registrations))
		{
			return;
		}
		foreach (VoxelChangedRegion region in registrations)
		{
			RemoveRegion(region);
		}
		VoxelChangedRegistrations.Remove(callback);
	}

	private void RemoveRegion(VoxelChangedRegion region)
	{
		Vector3I minChunk = GetChunkIdFromLocalPosition(region.Center - Vector3I.One * region.Radius);
		Vector3I maxChunk = GetChunkIdFromLocalPosition(region.Center + Vector3I.One * region.Radius);
		for (int x = minChunk.X; x <= maxChunk.X; x++)
		{
			for (int y = minChunk.Y; y <= maxChunk.Y; y++)
			{
				for (int z = minChunk.Z; z <= maxChunk.Z; z++)
				{
					Vector3I chunkId = new Vector3I(x, y, z);
					if (!VoxelChangedNotifications.TryGetValue(chunkId, out var list))
					{
						continue;
					}
					for (int i = 0; i < list.Count; i++)
					{
						if (list[i].Center == region.Center && list[i].Radius == region.Radius && list[i].Callback.Equals(region.Callback))
						{
							list.RemoveAt(i);
							break;
						}
					}
					if (list.Count == 0)
					{
						VoxelChangedNotifications.Remove(chunkId);
					}
				}
			}
		}
	}

	public void ScheduleThreadUpdate(VoxelChunk3DComponent chunk)
	{
		ChunksNeedingThreadUpdate[chunk.ChunkNumber % _threadCount].Enqueue(chunk);
	}

	public int GetChunksNeedingUpdate()
	{
		int amount = 0;
		foreach (KeyValuePair<int, ConcurrentQueue<VoxelChunk3DComponent>> item2 in ChunksNeedingThreadUpdate)
		{
			amount += item2.Value.Count;
		}
		return amount;
	}

	private void UpdateChunksInThread(object offset)
	{
		BudgetWorker.SetGenerationThreadPriority();
		List<VoxelChunk3DComponent> chunksToRequeue = new List<VoxelChunk3DComponent>();
		while (!_shutdown)
		{
			if (!TryEnterReadLock())
			{
				Thread.Sleep(1);
				continue;
			}
			int chunks = 0;
			chunksToRequeue.Clear();
			ConcurrentQueue<VoxelChunk3DComponent> queue = ChunksNeedingThreadUpdate[(int)offset];
			try
			{
				VoxelChunk3DComponent voxelChunk3DComponent;
				while (!Volatile.Read(in _writeRequested) && queue.TryDequeue(out voxelChunk3DComponent))
				{
					if (voxelChunk3DComponent.ChunkNumber % _threadCount == (int)offset)
					{
						if (voxelChunk3DComponent.IsRunningThread)
						{
							chunks++;
						}
						if (!voxelChunk3DComponent.IsAlive || !voxelChunk3DComponent.UpdateMeshInThread())
						{
							chunksToRequeue.Add(voxelChunk3DComponent);
						}
					}
				}
				if (!CustomChunks.IsEmpty)
				{
					foreach (KeyValuePair<Vector3I, VoxelChunk3DComponent> voxelChunk3DComponent2 in CustomChunks)
					{
						if (voxelChunk3DComponent2.Value.ChunkNumber % _threadCount == (int)offset)
						{
							if (voxelChunk3DComponent2.Value.IsRunningThread)
							{
								chunks++;
							}
							voxelChunk3DComponent2.Value.UpdateMeshInThread();
						}
					}
				}
			}
			catch (Exception ex)
			{
				Log.Error($"Chunk mesh update failed: {ex}", null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\procedural\\VoxelField3D.cs", 326);
				CrashReporter.CaptureException(ex);
			}
			finally
			{
				foreach (VoxelChunk3DComponent voxelChunk3DComponent3 in chunksToRequeue)
				{
					queue.Enqueue(voxelChunk3DComponent3);
				}
				ExitReadLock();
			}
			_ = 0;
			Thread.Sleep(Volatile.Read(in _writeRequested) ? 1 : 10);
		}
	}

	public void Destroy()
	{
		_shutdown = true;
		for (int i = 0; i < _updateThreads.Count; i++)
		{
			_updateThreads[i].Join();
		}
		foreach (KeyValuePair<Vector3I, VoxelChunk3DComponent> chunk in Chunks)
		{
			chunk.Value.Destroy();
		}
		foreach (VoxelChunk3DComponent value in CustomChunks.Values)
		{
			value.Destroy();
		}
		foreach (VoxelChunk3DComponent value2 in ChunksInLoading.Values)
		{
			value2.Destroy();
		}
		Chunks.Clear();
		CustomChunks.Clear();
		ChunkNumberMapping.Clear();
		ChunksNeedingThreadUpdate.Clear();
		ChunksNeedingUpdate.Clear();
		ChunksInLoading.Clear();
		_updateThreads.Clear();
		_updateActions.Clear();
		_loaderActions.Clear();
		VoxelChangedNotifications.Clear();
		VoxelChangedRegistrations.Clear();
		CreateChunk = null;
		PreLoadModifiedVoxels.Clear();
		EntityChunkMapping.Clear();
		InstancedMeshChunkMapping.Clear();
		_voxelChangedList.Clear();
		_chunksToRequeue.Clear();
		OnChunkImposterLoaded = null;
	}

	public void Regenerate()
	{
		foreach (KeyValuePair<Vector3I, VoxelChunk3DComponent> chunk in Chunks)
		{
			for (int x = 0; x < ChunkSize; x++)
			{
				for (int y = 0; y < ChunkSize; y++)
				{
					for (int z = 0; z < ChunkSize; z++)
					{
						Vector3I worldPos = chunk.Value.ChunkID * ChunkSize + new Vector3I(x, y, z);
						chunk.Value.Voxels[x, y, z] = ProceduralCaveComponent.Instance.InitVoxels(worldPos, ChunkSpawnType.Spawn);
					}
				}
			}
			chunk.Value.SetDirty();
		}
	}

	private void BeginUnloadedCache(Vector3I chunkId)
	{
		UnloadedVoxelCache cache = _unloadedCache ?? (_unloadedCache = new UnloadedVoxelCache());
		int size = ChunkSize + 6;
		if (cache.Size != size)
		{
			cache.Size = size;
			cache.Values = new VoxelData[size * size * size];
			cache.Stamps = new int[size * size * size];
		}
		cache.Min = chunkId * ChunkSize - Vector3I.One * 3;
		cache.Stamp++;
		cache.Active = true;
	}

	private static void EndUnloadedCache()
	{
		if (_unloadedCache != null)
		{
			_unloadedCache.Active = false;
		}
	}

	public bool HasNeighbourInLoading(Vector3I chunkId)
	{
		if (ChunksInLoading.Count == 0)
		{
			return false;
		}
		for (int x = -1; x <= 1; x++)
		{
			for (int y = -1; y <= 1; y++)
			{
				for (int z = -1; z <= 1; z++)
				{
					if ((x != 0 || y != 0 || z != 0) && ChunksInLoading.ContainsKey(chunkId + new Vector3I(x, y, z)))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public VoxelChunk3DComponent GetChunkWithNumber(int number)
	{
		if (ChunkNumberMapping.TryGetValue(number, out var chunk))
		{
			return chunk;
		}
		return null;
	}

	public bool HasWriteLock()
	{
		return _hasWriteLock;
	}

	public int GetThreadWriteLock()
	{
		return _threadWriteLock;
	}

	public void Update(double delta)
	{
		long profileStart = ProcgenProfiler.Begin();
		UpdateInternal(delta);
		ProcgenProfiler.End(ProcgenProfiler.Stage.FieldUpdate, profileStart);
	}

	private void UpdateInternal(double delta)
	{
		_chunksToRequeue.Clear();
		VoxelChunk3DComponent chunk;
		while (ChunksNeedingUpdate.TryDequeue(out chunk))
		{
			if (chunk.IsAlive && !chunk.Update(delta))
			{
				_chunksToRequeue.Add(chunk);
			}
		}
		foreach (VoxelChunk3DComponent voxelChunk3DComponent in _chunksToRequeue)
		{
			ChunksNeedingUpdate.Enqueue(voxelChunk3DComponent);
		}
		double actionBudgetInMs = ActionBudgetInFrameTimeScale * BudgetWorker.Instance.CurrentTargetDeltaTime * 1000.0;
		ulong time = Time.GetTicksMsec();
		if (_updateActions.Count > 0)
		{
			if (_threadWriteLock != 0)
			{
				DebugDurationThreadLock += (float)delta;
			}
			else
			{
				DebugDurationThreadLock = 0f;
			}
			Volatile.Write(ref _writeRequested, value: true);
			if (TryEnterWriteLock())
			{
				while (_updateActions.Count > 0)
				{
					_updateActions.Dequeue()();
					if ((double)(Time.GetTicksMsec() - time) > actionBudgetInMs)
					{
						break;
					}
				}
				ExitWriteLock();
				Volatile.Write(ref _writeRequested, value: false);
			}
		}
		bool first = true;
		while (_loaderActions.Count > 0 && (first || (double)(Time.GetTicksMsec() - time) <= actionBudgetInMs))
		{
			first = false;
			_loaderActions.Dequeue()();
		}
	}

	private bool TryEnterWriteLock()
	{
		if (Volatile.Read(in _threadWriteLock) != 0)
		{
			return false;
		}
		Volatile.Write(ref _hasWriteLock, value: true);
		Interlocked.MemoryBarrier();
		if (Volatile.Read(in _threadWriteLock) != 0)
		{
			Volatile.Write(ref _hasWriteLock, value: false);
			return false;
		}
		return true;
	}

	private void ExitWriteLock()
	{
		Volatile.Write(ref _hasWriteLock, value: false);
	}

	private bool TryEnterReadLock()
	{
		if (Volatile.Read(in _writeRequested) || Volatile.Read(in _hasWriteLock))
		{
			return false;
		}
		Interlocked.Increment(ref _threadWriteLock);
		if (Volatile.Read(in _hasWriteLock))
		{
			Interlocked.Decrement(ref _threadWriteLock);
			return false;
		}
		return true;
	}

	private void ExitReadLock()
	{
		Interlocked.Decrement(ref _threadWriteLock);
	}

	private void QueueVoxelChanged(Vector3I pos)
	{
		if (_notifyVoxelChanges)
		{
			HandleVoxelChanged(pos);
		}
	}

	public void DebugNotifyVoxelChanged(Vector3I worldPos)
	{
		HandleVoxelChanged(worldPos - (Vector3I)WorldOffset);
	}

	private void HandleVoxelChanged(Vector3I pos)
	{
		if (!VoxelChangedNotifications.TryGetValue(GetChunkIdFromLocalPosition(pos), out var list))
		{
			return;
		}
		for (int j = 0; j < list.Count; j++)
		{
			if (list[j].Contains(pos))
			{
				list[j].Callback(pos, GetVoxelAt(pos));
			}
		}
	}

	public VoxelChunk3DComponent AddCustomChunk(VoxelChunk3DComponent chunk, Vector3 worldPos, int size, Func<Vector3I, VoxelData> initVoxels, VoxelData defaultData)
	{
		chunk.HasBorder = true;
		chunk.HasChunkIDAsOffset = false;
		chunk.ChunkID = GetChunkIdFromWorldPosition(worldPos);
		chunk.IsCustomChunk = true;
		chunk.VoxelFunction = (float x, float y, float z) => SampleCustomChunk(chunk, x, y, z, defaultData);
		chunk.VoxelNormalFunction = delegate(float x, float y, float z)
		{
			float num = 0.01f;
			float x2 = SampleCustomChunk(chunk, x + num, y, z, defaultData).density - SampleCustomChunk(chunk, x - num, y, z, defaultData).density;
			float y2 = SampleCustomChunk(chunk, x, y + num, z, defaultData).density - SampleCustomChunk(chunk, x, y - num, z, defaultData).density;
			float z2 = SampleCustomChunk(chunk, x, y, z + num, defaultData).density - SampleCustomChunk(chunk, x, y, z - num, defaultData).density;
			return new Vector3(x2, y2, z2).Normalized();
		};
		chunk.GlobalPosition = worldPos;
		chunk.ChunkNumber = _chunkNumber++;
		_updateActions.Enqueue(delegate
		{
			CustomChunks.AddOrUpdate(chunk.ChunkID, (Vector3I key) => chunk, (Vector3I key, VoxelChunk3DComponent old) => chunk);
			ChunkNumberMapping.AddOrUpdate(chunk.ChunkNumber, (int key) => chunk, (int key, VoxelChunk3DComponent old) => chunk);
			for (int num = 0; num < size; num++)
			{
				for (int num2 = 0; num2 < size; num2++)
				{
					for (int num3 = 0; num3 < size; num3++)
					{
						chunk.Voxels[num, num2, num3] = initVoxels(new Vector3I(num, num2, num3));
					}
				}
			}
			chunk.SetDirty();
		});
		return chunk;
	}

	public VoxelChunk3DComponent LoadChunk(Vector3I pos, bool immediately = false, Action onLoaded = null)
	{
		if (Chunks.TryGetValue(pos, out var existingChunk))
		{
			onLoaded?.Invoke();
			return existingChunk;
		}
		if (ChunksInLoading.TryGetValue(pos, out existingChunk))
		{
			VoxelChunk3DComponent voxelChunk3DComponent = existingChunk;
			voxelChunk3DComponent.OnLoadQueue = (Action)Delegate.Combine(voxelChunk3DComponent.OnLoadQueue, onLoaded);
			return existingChunk;
		}
		VoxelChunk3DComponent chunk = CreateChunk(WorldOffset + pos * ChunkSize, pos);
		chunk.ChunkSize = ChunkSize;
		chunk.ChunkID = pos;
		chunk.VoxelFunction = VoxelFunction;
		chunk.VoxelNormalFunction = VoxelNormalFunction;
		chunk.ChunkNumber = _chunkNumber++;
		ChunksInLoading[pos] = chunk;
		Action createChunk = delegate
		{
			BudgetWorker.Instance.EnqueueParallel(delegate
			{
				long start = ProcgenProfiler.Begin();
				ProceduralCaveComponent.BeginGenerationScope();
				try
				{
					BeginUnloadedCache(chunk.ChunkID);
					int num = ChunkSize * ChunkSize * ChunkSize;
					for (int i = 0; i < num; i++)
					{
						int num2 = i % ChunkSize;
						int num3 = i / ChunkSize % ChunkSize;
						int num4 = i / (ChunkSize * ChunkSize);
						Vector3I pos2 = chunk.ChunkID * ChunkSize + new Vector3I(num2, num3, num4);
						chunk.Voxels[num2, num3, num4] = ProceduralCaveComponent.Instance.InitVoxels(pos2, ChunkSpawnType.Spawn);
					}
				}
				catch (Exception ex)
				{
					Log.Error($"Chunk generation failed at {chunk.ChunkID}: {ex}", null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\procedural\\VoxelField3D.cs", 729);
					CrashReporter.CaptureException(ex);
				}
				finally
				{
					EndUnloadedCache();
					ProceduralCaveComponent.EndGenerationScope();
				}
				ProcgenProfiler.End(ProcgenProfiler.Stage.VoxelInit, start);
				DeferredManager.Instance.Schedule(delegate
				{
					if (PreLoadModifiedVoxels.TryGetValue(pos, out var value))
					{
						foreach (KeyValuePair<Vector3I, VoxelData> current in value)
						{
							chunk.Voxels[current.Key.X, current.Key.Y, current.Key.Z] = current.Value;
						}
						PreLoadModifiedVoxels.Remove(pos, out value);
					}
					if (_shutdown)
					{
						chunk.Destroy();
					}
					else
					{
						ChunksInLoading.Remove(pos);
						if (Chunks.TryGetValue(chunk.ChunkID, out var value2) && value2 != chunk)
						{
							value2.Destroy();
						}
						Chunks.AddOrUpdate(chunk.ChunkID, (Vector3I key) => chunk, (Vector3I key, VoxelChunk3DComponent old) => chunk);
						ChunkNumberMapping.AddOrUpdate(chunk.ChunkNumber, (int key) => chunk, (int key, VoxelChunk3DComponent old) => chunk);
						chunk.SetDirty();
						chunk.SetShouldRender(chunk.ChunkLoaders.Count > 0);
						chunk.UpdateShouldShowVisually();
						chunk.OnLoadQueue?.Invoke();
						onLoaded?.Invoke();
						chunk.OnLoadQueue = null;
						if (chunk.IsImposterLoaded)
						{
							OnChunkImposterLoaded?.Invoke(pos);
						}
						if (chunk.ChunkLoaders.Count == 0)
						{
							SetChunkShouldRender(chunk, shouldRender: false);
						}
					}
				});
			});
		};
		if (immediately)
		{
			createChunk();
		}
		else
		{
			_loaderActions.Enqueue(createChunk);
		}
		return chunk;
	}

	public void UpdateRenderInstancedMeshesOnChunk(Vector3I chunkId)
	{
		VoxelChunk3DComponent chunk = GetChunkWithId(chunkId);
		if (chunk == null)
		{
			return;
		}
		if (chunk.GetShouldShowVisually())
		{
			if (!InstancedMeshChunkMapping.TryGetValue(chunkId, out var list))
			{
				return;
			}
			for (int i = 0; i < list.Count; i++)
			{
				ChunkInstanceMeshMapping entry = list[i];
				if (entry.Index == -1)
				{
					entry.Index = InstanceDrawManager.Instance.AddInstance(chunkId, entry.Mesh, entry.Transform);
					list[i] = entry;
				}
			}
		}
		else
		{
			if (!InstancedMeshChunkMapping.TryGetValue(chunkId, out var list2))
			{
				return;
			}
			for (int j = 0; j < list2.Count; j++)
			{
				ChunkInstanceMeshMapping entry2 = list2[j];
				if (entry2.Index != -1)
				{
					InstanceDrawManager.Instance.RemoveInstance(chunkId, entry2.Mesh, entry2.Index);
					entry2.Index = -1;
					list2[j] = entry2;
				}
			}
		}
	}

	public void UpdateInstancedMeshOnChunk(Vector3I chunkPos, Mesh mesh, int index, Transform3D transform)
	{
		if (!InstancedMeshChunkMapping.TryGetValue(chunkPos, out var list))
		{
			return;
		}
		for (int i = list.Count - 1; i >= 0; i--)
		{
			ChunkInstanceMeshMapping entry = list[i];
			if (entry.Index == index && entry.Mesh == mesh)
			{
				InstanceDrawManager.Instance.UpdateInstance(chunkPos, entry.Mesh, entry.Index, transform);
				entry.Transform = transform;
				list[i] = entry;
			}
		}
	}

	public int RegisterInstancedMeshOnChunk(Vector3 worldPos, Mesh mesh, Transform3D transform, bool despawnOnChunkUnload = true, bool forceSpawn = false)
	{
		Vector3I chunkPos = GetChunkIdFromWorldPosition(worldPos);
		if (!InstancedMeshChunkMapping.TryGetValue(chunkPos, out var list))
		{
			list = new List<ChunkInstanceMeshMapping>();
			InstancedMeshChunkMapping[chunkPos] = list;
		}
		int index = -1;
		if (forceSpawn)
		{
			index = InstanceDrawManager.Instance.AddInstance(chunkPos, mesh, transform);
		}
		list.Add(new ChunkInstanceMeshMapping
		{
			Mesh = mesh,
			Index = index,
			Pos = worldPos,
			Transform = transform,
			DespawnOnChunkUnload = despawnOnChunkUnload
		});
		return index;
	}

	public void UnregisterInstancedMeshOnChunk(Vector3 worldPos, int index, Mesh mesh)
	{
		Vector3I chunkPos = GetChunkIdFromWorldPosition(worldPos);
		if (!InstancedMeshChunkMapping.TryGetValue(chunkPos, out var list))
		{
			return;
		}
		for (int i = list.Count - 1; i >= 0; i--)
		{
			ChunkInstanceMeshMapping entry = list[i];
			if (entry.Index == index && entry.Mesh == mesh)
			{
				InstanceDrawManager.Instance.RemoveInstance(chunkPos, entry.Mesh, entry.Index);
				list.RemoveAt(i);
			}
		}
	}

	public void ClearInstancedMeshesAtPosition(Vector3 worldPos, float radius)
	{
		Vector3I posMin = GetChunkIdFromWorldPosition(worldPos - new Vector3(radius, radius, radius));
		Vector3I posMax = GetChunkIdFromWorldPosition(worldPos + new Vector3(radius, radius, radius));
		for (int x = posMin.X; x <= posMax.X; x++)
		{
			for (int y = posMin.Y; y <= posMax.Y; y++)
			{
				for (int z = posMin.Z; z <= posMax.Z; z++)
				{
					if (!InstancedMeshChunkMapping.TryGetValue(new Vector3I(x, y, z), out var list))
					{
						continue;
					}
					for (int i = list.Count - 1; i >= 0; i--)
					{
						ChunkInstanceMeshMapping entry = list[i];
						if (entry.Pos.DistanceSquaredTo(worldPos) <= radius * radius)
						{
							InstanceDrawManager.Instance.RemoveInstance(new Vector3I(x, y, z), entry.Mesh, entry.Index);
							list.RemoveAt(i);
						}
					}
				}
			}
		}
	}

	public void ClearInstancedMeshOnChunk(Vector3I pos)
	{
		if (!InstancedMeshChunkMapping.TryGetValue(pos, out var list))
		{
			return;
		}
		for (int i = list.Count - 1; i >= 0; i--)
		{
			ChunkInstanceMeshMapping entry = list[i];
			if (entry.DespawnOnChunkUnload)
			{
				InstanceDrawManager.Instance.RemoveInstance(pos, entry.Mesh, entry.Index);
				list.RemoveAt(i);
			}
		}
	}

	public void RegisterEntityOnChunk(Vector3I pos, IEntity entity)
	{
		if (EntityChunkMapping.TryGetValue(pos, out var list))
		{
			list.Add(entity);
			return;
		}
		EntityChunkMapping[pos] = new List<IEntity> { entity };
	}

	public void UnregisterEntityOnChunk(Vector3I pos, IEntity entity)
	{
		if (EntityChunkMapping.TryGetValue(pos, out var list))
		{
			list.Remove(entity);
			if (list.Count == 0)
			{
				EntityChunkMapping.Remove(pos);
			}
		}
	}

	public void ClearEntitiesInChunk(Vector3I pos)
	{
		if (EntityChunkMapping.TryGetValue(pos, out var list))
		{
			for (int i = list.Count - 1; i >= 0; i--)
			{
				if ((list[i].ChunkEntityComponent.IsValid() && list[i].ChunkEntityComponent.ForceNoNetwork) || !list[i].NetworkComponent.IsValid() || list[i].NetworkComponent.HasAuthority())
				{
					Node3D node = list[i] as Node3D;
					BudgetWorker.Instance.Enqueue(delegate
					{
						bool flag = false;
						if (node is IEntity entity && entity.IsEntityValid() && entity.ChunkEntityComponent.IsValid() && entity.ChunkEntityComponent.IsPooled)
						{
							flag = node.ReturnToPool<Node>();
						}
						if (!flag && node.IsValid())
						{
							node.Free();
						}
					});
				}
				list.RemoveAt(i);
			}
		}
		InstancedObjectManager.Instance.NotifyChunkUnloadedEntities(pos);
	}

	public void UnloadChunk(Vector3I pos)
	{
		if (Chunks.TryGetValue(pos, out var chunk))
		{
			_updateActions.Enqueue(delegate
			{
				chunk.IsAlive = false;
				Chunks.Remove(chunk.ChunkID, out var _);
			});
		}
		ClearEntitiesInChunk(pos);
		ClearInstancedMeshOnChunk(pos);
	}

	public void AddChunkLoader(Vector3I pos, ChunkLoaderComponent chunkLoader)
	{
		_loaderActions.Enqueue(delegate
		{
			VoxelChunk3DComponent value2;
			if (Chunks.TryGetValue(pos, out var value))
			{
				if (!value.ChunkLoaders.Contains(chunkLoader))
				{
					value.ChunkLoaders.Add(chunkLoader);
					value.UpdateShouldShowVisually();
					if (value.ChunkLoaders.Count == 1)
					{
						SetChunkShouldRender(value, shouldRender: true);
					}
				}
			}
			else if (ChunksInLoading.TryGetValue(pos, out value2))
			{
				if (!value2.ChunkLoaders.Contains(chunkLoader))
				{
					value2.ChunkLoaders.Add(chunkLoader);
				}
			}
			else
			{
				value = LoadChunk(pos, immediately: true);
				value.ChunkLoaders.Add(chunkLoader);
				value.UpdateShouldShowVisually();
			}
		});
	}

	public void AddChunkImposterLoader(Vector3I pos, ChunkLoaderComponent chunkLoader)
	{
		_loaderActions.Enqueue(delegate
		{
			VoxelChunk3DComponent value2;
			if (Chunks.TryGetValue(pos, out var value))
			{
				if (!value.IsImposterLoaded)
				{
					value.IsImposterLoaded = true;
					OnChunkImposterLoaded?.Invoke(pos);
				}
			}
			else if (ChunksInLoading.TryGetValue(pos, out value2))
			{
				value2.IsImposterLoaded = true;
			}
		});
	}

	public void RemoveChunkLoader(Vector3I pos, ChunkLoaderComponent chunkLoader)
	{
		_loaderActions.Enqueue(delegate
		{
			VoxelChunk3DComponent value2;
			if (Chunks.TryGetValue(pos, out var value))
			{
				if (value.ChunkLoaders.Contains(chunkLoader))
				{
					value.ChunkLoaders.Remove(chunkLoader);
					value.UpdateShouldShowVisually();
					if (value.ChunkLoaders.Count == 0)
					{
						SetChunkShouldRender(value, shouldRender: false);
					}
				}
			}
			else if (ChunksInLoading.TryGetValue(pos, out value2))
			{
				value2.ChunkLoaders.Remove(chunkLoader);
			}
		});
	}

	public void SetChunkShouldRender(VoxelChunk3DComponent chunk, bool shouldRender)
	{
		chunk.SetShouldRender(shouldRender);
		if (!shouldRender)
		{
			chunk.IsImposterLoaded = false;
			ClearEntitiesInChunk(chunk.ChunkID);
			ClearInstancedMeshOnChunk(chunk.ChunkID);
			return;
		}
		BudgetWorker.Instance.EnqueueParallel(delegate
		{
			long start = ProcgenProfiler.Begin();
			for (int i = 0; i < ChunkSize; i++)
			{
				for (int j = 0; j < ChunkSize; j++)
				{
					for (int k = 0; k < ChunkSize; k++)
					{
						Vector3I pos = chunk.ChunkID * ChunkSize + new Vector3I(i, j, k);
						VoxelData voxelData = chunk.Voxels[i, j, k];
						ProceduralCaveComponent.Instance.InitVoxels_EntitiesOnly(pos, voxelData);
					}
				}
			}
			ProcgenProfiler.End(ProcgenProfiler.Stage.EntityInit, start);
		});
		chunk.SetDirty();
	}

	public VoxelData GetVoxelAtWorldPosition(Vector3 pos)
	{
		return GetVoxelAt((Vector3I)(pos - WorldOffset));
	}

	public VoxelData GetVoxelAt(Vector3I pos)
	{
		Vector3I chunkId = GetChunkIdFromLocalPosition(pos);
		int x = Mod(pos.X, ChunkSize);
		int y = Mod(pos.Y, ChunkSize);
		int z = Mod(pos.Z, ChunkSize);
		if (Chunks.TryGetValue(chunkId, out var chunk))
		{
			return chunk.Voxels[x, y, z];
		}
		if (PreLoadModifiedVoxels.TryGetValue(chunkId, out var dict) && dict != null && dict.TryGetValue(new Vector3I(x, y, z), out var voxel))
		{
			return voxel;
		}
		if (ProceduralCaveComponent.Instance.IsValid())
		{
			UnloadedVoxelCache cache = _unloadedCache;
			if (cache != null && cache.Active)
			{
				Vector3I local = pos - cache.Min;
				int size = cache.Size;
				if ((uint)local.X < (uint)size && (uint)local.Y < (uint)size && (uint)local.Z < (uint)size)
				{
					int index = (local.X * size + local.Y) * size + local.Z;
					if (cache.Stamps[index] == cache.Stamp)
					{
						return cache.Values[index];
					}
					VoxelData value = ProceduralCaveComponent.Instance.InitVoxels(pos, ChunkSpawnType.Unloaded);
					cache.Values[index] = value;
					cache.Stamps[index] = cache.Stamp;
					return value;
				}
			}
			return ProceduralCaveComponent.Instance.InitVoxels(pos, ChunkSpawnType.Unloaded);
		}
		return default(VoxelData);
	}

	private VoxelData GetVoxelAtCustomChunk(VoxelChunk3DComponent chunk, Vector3I pos, VoxelData defaultVoxel = default(VoxelData))
	{
		if (pos.X < 0 || pos.Y < 0 || pos.Z < 0 || pos.X >= chunk.ChunkSize || pos.Y >= chunk.ChunkSize || pos.Z >= chunk.ChunkSize)
		{
			return defaultVoxel;
		}
		return chunk.Voxels[pos.X, pos.Y, pos.Z];
	}

	public void SetVoxelAt(Vector3I pos, VoxelData data)
	{
		_updateActions.Enqueue(delegate
		{
			data.materialId = CustomGameManager.ConvertMaterial(data.materialId);
			Vector3I chunkIdFromLocalPosition = GetChunkIdFromLocalPosition(pos);
			if (Chunks.TryGetValue(chunkIdFromLocalPosition, out var value))
			{
				int num = Mod(pos.X, ChunkSize);
				int num2 = Mod(pos.Y, ChunkSize);
				int num3 = Mod(pos.Z, ChunkSize);
				VoxelData voxel = value.Voxels[num, num2, num3];
				if (IsAllowedToChangeVoxel(voxel))
				{
					value.Voxels[num, num2, num3] = data;
					value.SetDirty();
					QueueVoxelChanged(pos);
					MarkNeighboursDirtyIfNeeded(pos, num, num2, num3);
				}
			}
		});
	}

	private void SetVoxelAtDirectly(Vector3I pos, VoxelData data)
	{
		Vector3I chunkId = GetChunkIdFromLocalPosition(pos);
		int x = Mod(pos.X, ChunkSize);
		int y = Mod(pos.Y, ChunkSize);
		int z = Mod(pos.Z, ChunkSize);
		if (Chunks.TryGetValue(chunkId, out var chunk))
		{
			VoxelData oldData = chunk.Voxels[x, y, z];
			bool num = !oldData.density.ApproximatelyEqual(data.density) || oldData.materialId != data.materialId;
			chunk.Voxels[x, y, z] = data;
			chunk.SetDirty();
			if (num)
			{
				if (_notifyGoldCallback && oldData.materialId == 17 && data.materialId == 17 && oldData.density < 0f && data.density > 0f)
				{
					OnGoldMined?.Invoke(pos);
				}
				QueueVoxelChanged(pos);
			}
			MarkNeighboursDirtyIfNeeded(pos, x, y, z);
		}
		else
		{
			Vector3I localPos = new Vector3I(x, y, z);
			if (PreLoadModifiedVoxels.TryGetValue(chunkId, out var dict))
			{
				dict[localPos] = data;
			}
			else
			{
				AddPreLoadModifiedVoxel(chunkId, localPos, data);
			}
		}
	}

	private void AddPreLoadModifiedVoxel(Vector3I chunkId, Vector3I localPos, VoxelData data)
	{
		PreLoadModifiedVoxels.AddOrUpdate(chunkId, delegate
		{
			ConcurrentDictionary<Vector3I, VoxelData> concurrentDictionary = new ConcurrentDictionary<Vector3I, VoxelData>();
			concurrentDictionary.AddOrUpdate(localPos, (Vector3I vector3I) => data, (Vector3I vector3I, VoxelData old) => data);
			return concurrentDictionary;
		}, delegate(Vector3I key, ConcurrentDictionary<Vector3I, VoxelData> old)
		{
			old.AddOrUpdate(localPos, (Vector3I vector3I) => data, (Vector3I vector3I, VoxelData voxelData) => data);
			return old;
		});
	}

	private void MarkNeighboursDirtyIfNeeded(Vector3I pos, int x, int y, int z)
	{
		if (x != 0 && y != 0 && z != 0 && x != ChunkSize - 1 && y != ChunkSize - 1 && z != ChunkSize - 1)
		{
			return;
		}
		Vector3I chunkId = GetChunkIdFromLocalPosition(pos);
		for (int i = -1; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				for (int k = -1; k <= 1; k++)
				{
					Vector3I neighbourChunkId = GetChunkIdFromLocalPosition(pos + new Vector3I(i, j, k));
					if (neighbourChunkId != chunkId && Chunks.TryGetValue(neighbourChunkId, out var chunk))
					{
						chunk.SetDirty();
					}
				}
			}
		}
	}

	private void SetVoxelAtDirectlyCustomChunk(VoxelChunk3DComponent chunk, Vector3I pos, VoxelData data)
	{
		if (pos.X >= 0 && pos.Y >= 0 && pos.Z >= 0 && pos.X < chunk.ChunkSize && pos.Y < chunk.ChunkSize && pos.Z < chunk.ChunkSize)
		{
			chunk.Voxels[pos.X, pos.Y, pos.Z] = data;
			chunk.SetDirty();
		}
	}

	private int Mod(int val, int mod)
	{
		return (val % mod + mod) % mod;
	}

	public void EnsureChunkAtPositionLoaded(Vector3I pos, int radius, Action onLoaded = null)
	{
		if (_shutdown)
		{
			return;
		}
		int queued = 0;
		bool waitingForLoad = false;
		for (int x = -radius; x <= radius; x++)
		{
			for (int y = -radius; y <= radius; y++)
			{
				for (int z = -radius; z <= radius; z++)
				{
					Vector3I chunkId = GetChunkIdFromWorldPosition(pos + new Vector3I(x, y, z));
					if (Chunks.TryGetValue(chunkId, out var _))
					{
						continue;
					}
					queued++;
					waitingForLoad = true;
					LoadChunk(chunkId, immediately: false, delegate
					{
						queued--;
						if (queued == 0)
						{
							onLoaded?.Invoke();
						}
					});
				}
			}
		}
		if (!waitingForLoad)
		{
			onLoaded?.Invoke();
		}
	}

	public void EnsureChunkAreNotDirty(Vector3I pos, int radius, Action onReady)
	{
		Job.Create(delegate(JobHandle j, double d)
		{
			if (_updateActions.Count <= 0 && _loaderActions.Count <= 0)
			{
				for (int i = -radius; i <= radius; i++)
				{
					for (int k = -radius; k <= radius; k++)
					{
						for (int l = -radius; l <= radius; l++)
						{
							Vector3I chunkIdFromWorldPosition = GetChunkIdFromWorldPosition(pos + new Vector3I(i, k, l));
							if (!Chunks.TryGetValue(chunkIdFromWorldPosition, out var value) || value.IsDirtyOrWaiting)
							{
								return;
							}
						}
					}
				}
				for (int m = -radius; m <= radius; m++)
				{
					for (int n = -radius; n <= radius; n++)
					{
						for (int num = -radius; num <= radius; num++)
						{
							Vector3I chunkIdFromWorldPosition2 = GetChunkIdFromWorldPosition(pos + new Vector3I(m, n, num));
							if (!Chunks.TryGetValue(chunkIdFromWorldPosition2, out var value2) || value2.IsDirtyOrWaiting)
							{
								return;
							}
						}
					}
				}
				Job.Complete(ref j);
				onReady?.Invoke();
			}
		});
	}

	public void ChangeMaterialInSphere(Vector3 center, float radius, MaterialConfig material, Func<VoxelData, bool> predicate = null)
	{
		byte materialId = CustomGameManager.ConvertMaterial(material.MaterialId);
		_updateActions.Enqueue(delegate
		{
			Vector3 vector = center - WorldOffset - Vector3.One * 0.5f;
			float num = radius;
			int num2 = (int)MathF.Floor(vector.X - num) - 1;
			int num3 = (int)MathF.Ceiling(vector.X + num) + 1;
			int num4 = (int)MathF.Floor(vector.Y - num) - 1;
			int num5 = (int)MathF.Ceiling(vector.Y + num) + 1;
			int num6 = (int)MathF.Floor(vector.Z - num) - 1;
			int num7 = (int)MathF.Ceiling(vector.Z + num) + 1;
			for (int i = num2; i <= num3; i++)
			{
				for (int j = num4; j <= num5; j++)
				{
					for (int k = num6; k <= num7; k++)
					{
						float num8 = (float)i - vector.X;
						float num9 = (float)j - vector.Y;
						float num10 = (float)k - vector.Z;
						if (!(MathF.Sqrt(num8 * num8 + num9 * num9 + num10 * num10) > radius))
						{
							Vector3I pos = new Vector3I(i, j, k);
							VoxelData voxelAt = GetVoxelAt(pos);
							if ((predicate == null || predicate(voxelAt)) && material.IsValid() && IsAllowedToChangeVoxel(voxelAt))
							{
								voxelAt.materialId = materialId;
								SetVoxelAtDirectly(pos, voxelAt);
							}
						}
					}
				}
			}
		});
	}

	private bool IsAllowedToChangeVoxel(VoxelData voxel)
	{
		if (voxel.density > 0f)
		{
			return true;
		}
		if (MaterialsThatCannotBeReplaced[voxel.materialId])
		{
			return false;
		}
		return true;
	}

	public void AddSphere(Vector3 center, float radius, MaterialConfig material = null, bool cut = false, VoxelChunk3DComponent customChunk = null, bool isSetup = false, Func<VoxelData, bool> predicate = null, bool useCustomGameSettings = true, bool notifyGold = true)
	{
		byte materialId = 0;
		if (material.IsValid())
		{
			materialId = material.MaterialId;
			if (useCustomGameSettings)
			{
				materialId = CustomGameManager.ConvertMaterial(material.MaterialId);
			}
		}
		_updateActions.Enqueue(delegate
		{
			bool notifyGoldCallback = _notifyGoldCallback;
			_notifyGoldCallback = notifyGold;
			_cachedMaterialChanges.Clear();
			float num = 0.5f;
			bool notifyVoxelChanges = _notifyVoxelChanges;
			if (isSetup)
			{
				_notifyVoxelChanges = false;
			}
			Vector3 vector = center - WorldOffset;
			if (customChunk != null)
			{
				vector += WorldOffset;
			}
			float num2 = radius + num;
			int num3 = (int)MathF.Floor(vector.X - num2) - 1;
			int num4 = (int)MathF.Ceiling(vector.X + num2) + 1;
			int num5 = (int)MathF.Floor(vector.Y - num2) - 1;
			int num6 = (int)MathF.Ceiling(vector.Y + num2) + 1;
			int num7 = (int)MathF.Floor(vector.Z - num2) - 1;
			int num8 = (int)MathF.Ceiling(vector.Z + num2) + 1;
			for (int i = num3; i <= num4; i++)
			{
				for (int j = num5; j <= num6; j++)
				{
					for (int k = num7; k <= num8; k++)
					{
						float num9 = (float)i - vector.X;
						float num10 = (float)j - vector.Y;
						float num11 = (float)k - vector.Z;
						float num12 = MathF.Sqrt(num9 * num9 + num10 * num10 + num11 * num11) - radius;
						Vector3I vector3I = new Vector3I(i, j, k);
						VoxelData voxelData = ((customChunk != null) ? GetVoxelAtCustomChunk(customChunk, vector3I) : GetVoxelAt(vector3I));
						if (predicate == null || predicate(voxelData))
						{
							float density = voxelData.density;
							bool flag = false;
							float num13;
							if (cut)
							{
								float b = 0f - num12;
								num13 = SmoothMax(voxelData.density, b, num);
							}
							else
							{
								num13 = SmoothMin(voxelData.density, num12, num);
							}
							if (!Mathf.IsEqualApprox(num13, density))
							{
								if (!cut && !IsFreeOfPlayers(vector3I + WorldOffset))
								{
									continue;
								}
								voxelData.density = num13;
								flag = true;
								if (material.IsValid())
								{
									if (IsAllowedToChangeVoxel(voxelData))
									{
										voxelData.materialId = materialId;
									}
									if (!cut)
									{
										for (int l = -1; l <= 1; l++)
										{
											for (int m = -1; m <= 1; m++)
											{
												for (int n = -1; n <= 1; n++)
												{
													if (l != 0 || m != 0 || n != 0)
													{
														Vector3I p = vector3I + new Vector3I(l, m, n);
														_cachedMaterialChanges.Add(p);
													}
												}
											}
										}
									}
								}
							}
							if (flag)
							{
								if (customChunk != null)
								{
									SetVoxelAtDirectlyCustomChunk(customChunk, vector3I, voxelData);
								}
								else
								{
									SetVoxelAtDirectly(vector3I, voxelData);
								}
							}
						}
					}
				}
			}
			for (int num14 = 0; num14 < _cachedMaterialChanges.Count; num14++)
			{
				Vector3I pos = _cachedMaterialChanges[num14];
				VoxelData voxelAt = GetVoxelAt(pos);
				if ((predicate == null || predicate(voxelAt)) && IsAllowedToChangeVoxel(voxelAt))
				{
					voxelAt.materialId = materialId;
					SetVoxelAtDirectly(pos, voxelAt);
				}
			}
			_cachedMaterialChanges.Clear();
			if (isSetup)
			{
				_notifyVoxelChanges = notifyVoxelChanges;
			}
			_notifyGoldCallback = notifyGoldCallback;
		});
	}

	private static float Lerp(float a, float b, float t)
	{
		return a * (1f - t) + b * t;
	}

	private static float Clamp01(float v)
	{
		if (v < 0f)
		{
			return 0f;
		}
		if (v > 1f)
		{
			return 1f;
		}
		return v;
	}

	private static float SmoothMin(float a, float b, float k)
	{
		if (k == 0f)
		{
			return Math.Min(a, b);
		}
		float h = Clamp01(0.5f + 0.5f * (b - a) / k);
		return Lerp(b, a, h) - k * h * (1f - h);
	}

	public static float SmoothMax(float a, float b, float k)
	{
		if (k == 0f)
		{
			return Math.Max(a, b);
		}
		return 0f - SmoothMin(0f - a, 0f - b, k);
	}

	private bool IsFreeOfPlayers(Vector3 pos)
	{
		foreach (Player player in PlayerManager.Instance.GetAllPlayer())
		{
			if ((player.Position + new Vector3(0f, player.PlayerHeight, 0f)).DistanceSquaredTo(pos) <= MinDistanceToPlayers * MinDistanceToPlayers)
			{
				return false;
			}
		}
		return true;
	}

	public void AddBox(Vector3 center, Vector3 halfExtents, MaterialConfig material = null, bool cut = false, bool isSetup = false)
	{
		byte materialId = 0;
		if (material.IsValid())
		{
			materialId = CustomGameManager.ConvertMaterial(material.MaterialId);
		}
		_updateActions.Enqueue(delegate
		{
			_cachedMaterialChanges.Clear();
			bool notifyVoxelChanges = _notifyVoxelChanges;
			if (isSetup)
			{
				_notifyVoxelChanges = false;
			}
			center -= WorldOffset;
			int num = (int)MathF.Floor(center.X - halfExtents.X) - 1;
			int num2 = (int)MathF.Ceiling(center.X + halfExtents.X) + 1;
			int num3 = (int)MathF.Floor(center.Y - halfExtents.Y) - 1;
			int num4 = (int)MathF.Ceiling(center.Y + halfExtents.Y) + 1;
			int num5 = (int)MathF.Floor(center.Z - halfExtents.Z) - 1;
			int num6 = (int)MathF.Ceiling(center.Z + halfExtents.Z) + 1;
			for (int i = num; i <= num2; i++)
			{
				for (int j = num3; j <= num4; j++)
				{
					for (int k = num5; k <= num6; k++)
					{
						Vector3 vector = new Vector3(MathF.Abs((float)i - center.X) - halfExtents.X, MathF.Abs((float)j - center.Y) - halfExtents.Y, MathF.Abs((float)k - center.Z) - halfExtents.Z);
						float num7 = new Vector3(MathF.Max(vector.X, 0f), MathF.Max(vector.Y, 0f), MathF.Max(vector.Z, 0f)).Length();
						float num8 = MathF.Min(MathF.Max(vector.X, MathF.Max(vector.Y, vector.Z)), 0f);
						float num9 = num7 + num8;
						Vector3I vector3I = new Vector3I(i, j, k);
						VoxelData voxelAt = GetVoxelAt(vector3I);
						float density = voxelAt.density;
						if (cut)
						{
							voxelAt.density = MathF.Max(voxelAt.density, 0f - num9);
						}
						else
						{
							voxelAt.density = MathF.Min(voxelAt.density, num9);
						}
						if (voxelAt.density != density && material.IsValid())
						{
							if (IsAllowedToChangeVoxel(voxelAt))
							{
								voxelAt.materialId = materialId;
							}
							if (!cut)
							{
								for (int l = -1; l <= 1; l++)
								{
									for (int m = -1; m <= 1; m++)
									{
										for (int n = -1; n <= 1; n++)
										{
											if (l != 0 || m != 0 || n != 0)
											{
												Vector3I p = vector3I + new Vector3I(l, m, n);
												_cachedMaterialChanges.Add(p);
											}
										}
									}
								}
							}
						}
						SetVoxelAtDirectly(vector3I, voxelAt);
					}
				}
			}
			for (int num10 = 0; num10 < _cachedMaterialChanges.Count; num10++)
			{
				Vector3I pos = _cachedMaterialChanges[num10];
				VoxelData voxelAt2 = GetVoxelAt(pos);
				if (IsAllowedToChangeVoxel(voxelAt2))
				{
					voxelAt2.materialId = materialId;
					SetVoxelAtDirectly(pos, voxelAt2);
				}
			}
			_cachedMaterialChanges.Clear();
			if (isSetup)
			{
				_notifyVoxelChanges = notifyVoxelChanges;
			}
		});
	}

	public void SetMaterialNeighboursAt(Vector3I pos, byte matId, Func<VoxelData, bool> predicate = null)
	{
		for (int x = -1; x <= 1; x++)
		{
			for (int y = -1; y <= 1; y++)
			{
				for (int z = -1; z <= 1; z++)
				{
					if (x != 0 || y != 0 || z != 0)
					{
						VoxelData voxel = GetVoxelAt(pos + new Vector3I(x, y, z));
						if (IsAllowedToChangeVoxel(voxel))
						{
							voxel.materialId = matId;
							SetVoxelAtDirectly(pos + new Vector3I(x, y, z), voxel);
						}
					}
				}
			}
		}
	}

	public VoxelChunk3DComponent GetChunkAtWorldPosition(Vector3 position)
	{
		Vector3I chunkId = GetChunkIdFromWorldPosition(position);
		if (Chunks.TryGetValue(chunkId, out var chunk))
		{
			return chunk;
		}
		return null;
	}

	public VoxelChunk3DComponent GetChunkWithId(Vector3I chunkId)
	{
		if (Chunks.TryGetValue(chunkId, out var chunk))
		{
			return chunk;
		}
		return null;
	}

	public bool IsChunkLoadedAndHasCollider(Vector3I chunkId)
	{
		if (Chunks.TryGetValue(chunkId, out var chunk))
		{
			return chunk.HasCollider;
		}
		return false;
	}

	public bool IsChunkLoadedAndShouldRender(Vector3I chunkId)
	{
		if (Chunks.TryGetValue(chunkId, out var chunk))
		{
			return chunk.IsRendering;
		}
		return false;
	}

	public Vector3I GetChunkIdFromWorldPosition(Vector3 position)
	{
		Vector3 vector = position - WorldOffset;
		int cx = (int)MathF.Floor(vector.X / (float)ChunkSize);
		int cy = (int)MathF.Floor(vector.Y / (float)ChunkSize);
		int cz = (int)MathF.Floor(vector.Z / (float)ChunkSize);
		return new Vector3I(cx, cy, cz);
	}

	public Vector3I GetChunkIdFromLocalPosition(Vector3 position)
	{
		int x = (int)MathF.Floor(position.X / (float)ChunkSize);
		int cy = (int)MathF.Floor(position.Y / (float)ChunkSize);
		int cz = (int)MathF.Floor(position.Z / (float)ChunkSize);
		return new Vector3I(x, cy, cz);
	}

	public byte GetMajorityMaterialAround(Vector3 worldPos)
	{
		int[] materials = new int[16];
		for (int x = -1; x <= 1; x++)
		{
			for (int y = -1; y <= 1; y++)
			{
				for (int z = -1; z <= 1; z++)
				{
					materials[GetVoxelAtWorldPosition(worldPos + new Vector3I(x, y, z)).materialId]++;
				}
			}
		}
		byte mat = 0;
		int amount = 0;
		for (int i = 0; i < materials.Length; i++)
		{
			if (materials[i] > amount)
			{
				amount = materials[i];
				mat = (byte)i;
			}
		}
		return mat;
	}

	public VoxelData SampleField(float x, float y, float z)
	{
		int x2 = Mathf.FloorToInt(x);
		int y2 = Mathf.FloorToInt(y);
		int z2 = Mathf.FloorToInt(z);
		int x3 = x2 + 1;
		int y3 = y2 + 1;
		int z3 = z2 + 1;
		float fx = x - (float)x2;
		float fy = y - (float)y2;
		float fz = z - (float)z2;
		float density = GetVoxelAt(new Vector3I(x2, y2, z2)).density;
		float d001 = GetVoxelAt(new Vector3I(x2, y2, z3)).density;
		float d10 = GetVoxelAt(new Vector3I(x2, y3, z2)).density;
		float d11 = GetVoxelAt(new Vector3I(x2, y3, z3)).density;
		float d100 = GetVoxelAt(new Vector3I(x3, y2, z2)).density;
		float d101 = GetVoxelAt(new Vector3I(x3, y2, z3)).density;
		float d110 = GetVoxelAt(new Vector3I(x3, y3, z2)).density;
		float d111 = GetVoxelAt(new Vector3I(x3, y3, z3)).density;
		float num = Mathf.Lerp(density, d100, fx);
		float d112 = Mathf.Lerp(d001, d101, fx);
		float d113 = Mathf.Lerp(d10, d110, fx);
		float d114 = Mathf.Lerp(d11, d111, fx);
		float num2 = Mathf.Lerp(num, d113, fy);
		float d115 = Mathf.Lerp(d112, d114, fy);
		float density2 = Mathf.Lerp(num2, d115, fz);
		int nearestX = ((fx < 0.5f) ? x2 : x3);
		int nearestY = ((fy < 0.5f) ? y2 : y3);
		int nearestZ = ((fz < 0.5f) ? z2 : z3);
		byte materialId = GetVoxelAt(new Vector3I(nearestX, nearestY, nearestZ)).materialId;
		VoxelData result = new VoxelData();
		result.density = density2;
		result.materialId = materialId;
		return result;
	}

	public VoxelData SampleCustomChunk(VoxelChunk3DComponent chunk, float x, float y, float z, VoxelData defaultData)
	{
		int x2 = Mathf.FloorToInt(x);
		int y2 = Mathf.FloorToInt(y);
		int z2 = Mathf.FloorToInt(z);
		int x3 = x2 + 1;
		int y3 = y2 + 1;
		int z3 = z2 + 1;
		float fx = x - (float)x2;
		float fy = y - (float)y2;
		float fz = z - (float)z2;
		float density = GetVoxelAtCustomChunk(chunk, new Vector3I(x2, y2, z2), defaultData).density;
		float d001 = GetVoxelAtCustomChunk(chunk, new Vector3I(x2, y2, z3), defaultData).density;
		float d10 = GetVoxelAtCustomChunk(chunk, new Vector3I(x2, y3, z2), defaultData).density;
		float d11 = GetVoxelAtCustomChunk(chunk, new Vector3I(x2, y3, z3), defaultData).density;
		float d100 = GetVoxelAtCustomChunk(chunk, new Vector3I(x3, y2, z2), defaultData).density;
		float d101 = GetVoxelAtCustomChunk(chunk, new Vector3I(x3, y2, z3), defaultData).density;
		float d110 = GetVoxelAtCustomChunk(chunk, new Vector3I(x3, y3, z2), defaultData).density;
		float d111 = GetVoxelAtCustomChunk(chunk, new Vector3I(x3, y3, z3), defaultData).density;
		float num = Mathf.Lerp(density, d100, fx);
		float d112 = Mathf.Lerp(d001, d101, fx);
		float d113 = Mathf.Lerp(d10, d110, fx);
		float d114 = Mathf.Lerp(d11, d111, fx);
		float num2 = Mathf.Lerp(num, d113, fy);
		float d115 = Mathf.Lerp(d112, d114, fy);
		float density2 = Mathf.Lerp(num2, d115, fz);
		VoxelData result = new VoxelData();
		result.density = density2;
		result.materialId = GetVoxelAtCustomChunk(chunk, new Vector3I(x2, y2, z2), defaultData).materialId;
		return result;
	}

	public bool RayIntersectsTriangle(Vector3 rayOrigin, Vector3 rayDir, Vector3 v0, Vector3 v1, Vector3 v2, out float t, out float u, out float v, out float w)
	{
		t = (u = (v = (w = 0f)));
		Vector3 edge1 = v1 - v0;
		Vector3 edge2 = v2 - v0;
		Vector3 pvec = rayDir.Cross(edge2);
		float det = edge1.Dot(pvec);
		if (det > -1E-06f && det < 1E-06f)
		{
			return false;
		}
		float invDet = 1f / det;
		Vector3 tvec = rayOrigin - v0;
		u = tvec.Dot(pvec) * invDet;
		if (u < 0f || u > 1f)
		{
			return false;
		}
		Vector3 qvec = tvec.Cross(edge1);
		v = rayDir.Dot(qvec) * invDet;
		if (v < 0f || u + v > 1f)
		{
			return false;
		}
		t = edge2.Dot(qvec) * invDet;
		if (t <= 1E-06f)
		{
			return false;
		}
		w = 1f - u - v;
		return true;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private bool RayAabb(Vector3 origin, Vector3 dir, Vector3 min, Vector3 max)
	{
		float t1 = (min.X - origin.X) / dir.X;
		float t2 = (max.X - origin.X) / dir.X;
		float tmin = MathF.Min(t1, t2);
		float x = MathF.Max(t1, t2);
		t1 = (min.Y - origin.Y) / dir.Y;
		t2 = (max.Y - origin.Y) / dir.Y;
		tmin = MathF.Max(tmin, MathF.Min(t1, t2));
		float x2 = MathF.Min(x, MathF.Max(t1, t2));
		t1 = (min.Z - origin.Z) / dir.Z;
		t2 = (max.Z - origin.Z) / dir.Z;
		tmin = MathF.Max(tmin, MathF.Min(t1, t2));
		return MathF.Min(x2, MathF.Max(t1, t2)) >= MathF.Max(tmin, 0f);
	}

	private bool GetMaterialIdAtPosition(Vector3 position, Vector3 normal, VoxelChunk3DComponent chunk, out byte materialId, out bool isOutsideOfMesh, out Vector3 faceNormal)
	{
		isOutsideOfMesh = false;
		faceNormal = Vector3.Zero;
		bool found = false;
		byte mat0 = 0;
		byte mat1 = 0;
		byte mat2 = 0;
		float minT = float.MaxValue;
		materialId = 0;
		List<int> indices = chunk.SafeIndices;
		List<Vector3> vertices = chunk.SafeVertices;
		List<byte> materials = chunk.SafeMaterials;
		Vector3 chunkOffset = chunk.GlobalPosition;
		for (int tri = 0; tri < chunk.SafeIndices.Count; tri += 3)
		{
			int i0 = indices[tri];
			int i1 = indices[tri + 1];
			int i2 = indices[tri + 2];
			Vector3 v0 = vertices[i0] + chunkOffset;
			Vector3 v1 = vertices[i1] + chunkOffset;
			Vector3 v2 = vertices[i2] + chunkOffset;
			if (RayAabb(min: new Vector3(Mathf.Min(v0.X, Mathf.Min(v1.X, v2.X)), Mathf.Min(v0.Y, Mathf.Min(v1.Y, v2.Y)), Mathf.Min(v0.Z, Mathf.Min(v1.Z, v2.Z))), max: new Vector3(Mathf.Max(v0.X, Mathf.Max(v1.X, v2.X)), Mathf.Max(v0.Y, Mathf.Max(v1.Y, v2.Y)), Mathf.Max(v0.Z, Mathf.Max(v1.Z, v2.Z))), origin: position, dir: normal) && RayIntersectsTriangle(position, normal, v0, v1, v2, out var t, out var u, out var v3, out var w) && t < minT)
			{
				mat0 = materials[i0];
				mat1 = materials[i1];
				mat2 = materials[i2];
				Vector3 n = (v1 - v0).Cross(v2 - v0).Normalized();
				float dot = normal.Dot(n);
				isOutsideOfMesh = dot > 0f;
				faceNormal = n;
				if (u >= v3 && u >= w)
				{
					materialId = mat1;
				}
				else if (v3 >= u && v3 >= w)
				{
					materialId = mat2;
				}
				else
				{
					materialId = mat0;
				}
				found = true;
				minT = t;
			}
		}
		return found;
	}

	public bool RaycastMaterialId(Vector3 pos, Vector3 normal, out byte materialId)
	{
		VoxelChunk3DComponent chunk = GetChunkAtWorldPosition(pos);
		bool isInside;
		Vector3 faceNormal;
		if (chunk != null)
		{
			return GetMaterialIdAtPosition(pos, normal, chunk, out materialId, out isInside, out faceNormal);
		}
		materialId = 0;
		return false;
	}

	public bool RaycastMaterialId(Vector3 pos, Vector3 normal, out byte materialId, out bool isOutsideOfMesh, out Vector3 faceNormal)
	{
		isOutsideOfMesh = false;
		faceNormal = Vector3.Zero;
		VoxelChunk3DComponent chunk = GetChunkAtWorldPosition(pos);
		if (chunk != null)
		{
			return GetMaterialIdAtPosition(pos, normal, chunk, out materialId, out isOutsideOfMesh, out faceNormal);
		}
		materialId = 0;
		return false;
	}

	public void DebugDrawChunk(VoxelChunk3DComponent chunk, Color color, float duration)
	{
	}

	public void DebugDrawChunk(Vector3I chunkId, Color color, float duration)
	{
	}
}
