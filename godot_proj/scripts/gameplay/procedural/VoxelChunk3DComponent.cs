using System;
using System.Collections.Generic;
using System.Threading;
using Godot;

public class VoxelChunk3DComponent
{
	[Export(PropertyHint.None, "")]
	public Material Material;

	[Export(PropertyHint.None, "")]
	public int ChunkSize = 16;

	[Export(PropertyHint.None, "")]
	public Vector3I ChunkID;

	public Func<float, float, float, VoxelData> VoxelFunction;

	public Func<float, float, float, Vector3> VoxelNormalFunction;

	public MeshInstance3D MeshInstance;

	public CollisionShape3D CollisionShape;

	public int ChunkNumber;

	public bool HasBorder = true;

	public bool HasChunkIDAsOffset = true;

	public bool IsCustomChunk;

	public Vector3 GlobalPosition;

	public List<ChunkLoaderComponent> ChunkLoaders = new List<ChunkLoaderComponent>();

	public bool IsImposterLoaded;

	public Action OnLoadQueue;

	public VoxelData[,,] Voxels;

	public bool IsAlive = true;

	private List<int> _indicesA = new List<int>();

	private List<Vector3> _verticesA = new List<Vector3>();

	private List<byte> _materialsA = new List<byte>();

	private List<int> _indicesB = new List<int>();

	private List<Vector3> _verticesB = new List<Vector3>();

	private List<byte> _materialsB = new List<byte>();

	private bool _safeSwapIsA;

	private bool _updateReady;

	private bool _isFinishing;

	private bool _updateRunning;

	private bool _shouldRender;

	private Node3D _parent;

	private StaticBody3D _staticBody;

	private VoxelField3D _field;

	private bool _isDirty;

	private static readonly int NewCollidersPerTick = GetNewCollidersPerTick();

	private static readonly Queue<VoxelChunk3DComponent> PendingColliders = new Queue<VoxelChunk3DComponent>();

	private static ulong _colliderTick = ulong.MaxValue;

	private static int _collidersThisTick;

	private static ulong _pumpFrame = ulong.MaxValue;

	private ConcavePolygonShape3D _pendingShape;

	[ThreadStatic]
	private static float[] _densityCache;

	[ThreadStatic]
	private static byte[] _materialCache;

	public static long CreatedCount;

	public static long DestroyedCount;

	private bool _isDestroyed;

	public List<Vector3> SafeVertices
	{
		get
		{
			if (!_safeSwapIsA)
			{
				return _verticesB;
			}
			return _verticesA;
		}
	}

	public List<int> SafeIndices
	{
		get
		{
			if (!_safeSwapIsA)
			{
				return _indicesB;
			}
			return _indicesA;
		}
	}

	public List<byte> SafeMaterials
	{
		get
		{
			if (!_safeSwapIsA)
			{
				return _materialsB;
			}
			return _materialsA;
		}
	}

	public bool IsRunningThread => _updateRunning;

	public bool IsRendering => _shouldRender;

	public bool HasCollider
	{
		get
		{
			if (CollisionShape.IsValid())
			{
				return CollisionShape.Shape != null;
			}
			return false;
		}
	}

	public bool IsDirtyOrWaiting
	{
		get
		{
			if (!_isDirty && !_updateReady)
			{
				return _updateRunning;
			}
			return true;
		}
	}

	public static int CollidersApplied { get; private set; }

	public static int CollidersPending => PendingColliders.Count;

	public VoxelChunk3DComponent(int size, Node3D parent, VoxelField3D field, Vector3 worldPosition)
	{
		_parent = parent;
		_field = field;
		GlobalPosition = worldPosition;
		ChunkSize = size;
		Voxels = new VoxelData[ChunkSize, ChunkSize, ChunkSize];
		for (int x = 0; x < ChunkSize; x++)
		{
			for (int y = 0; y < ChunkSize; y++)
			{
				for (int z = 0; z < ChunkSize; z++)
				{
					Voxels[x, y, z] = new VoxelData
					{
						density = float.MaxValue,
						materialId = 0
					};
				}
			}
		}
		Interlocked.Increment(ref CreatedCount);
		MeshInstance = new MeshInstance3D();
		parent.AddChild(MeshInstance, forceReadableName: false, Node.InternalMode.Disabled);
		MeshInstance.SetLayerMask(2u);
		_staticBody = new StaticBody3D();
		_staticBody.CollisionLayer = 4u;
		parent.AddChild(_staticBody, forceReadableName: false, Node.InternalMode.Disabled);
		CollisionShape = new CollisionShape3D();
		_staticBody.AddChild(CollisionShape, forceReadableName: false, Node.InternalMode.Disabled);
		MeshInstance.GlobalPosition = worldPosition;
		_staticBody.GlobalPosition = worldPosition;
	}

	public void SetDirty()
	{
		if (!_isDirty)
		{
			_isDirty = true;
			_field.ChunksNeedingUpdate.Enqueue(this);
		}
	}

	public void ClearDirty()
	{
		_isDirty = false;
	}

	public bool IsDirty()
	{
		return _isDirty;
	}

	public void SetShouldRender(bool shouldRender)
	{
		_shouldRender = shouldRender;
		SetDirty();
	}

	public void UpdateShouldShowVisually()
	{
		bool shouldShow = GetShouldShowVisually();
		if (!_updateRunning && !_updateReady && !_isFinishing)
		{
			if (MeshInstance.IsValid())
			{
				MeshInstance.Visible = shouldShow;
			}
			_field.UpdateRenderInstancedMeshesOnChunk(ChunkID);
		}
	}

	public bool GetShouldShowVisually()
	{
		foreach (ChunkLoaderComponent chunkLoaderComponent in ChunkLoaders)
		{
			if (chunkLoaderComponent.IsValid() && chunkLoaderComponent.VisuallyLoadMeshes)
			{
				return true;
			}
		}
		return false;
	}

	public static int Idx(int x, int y, int z)
	{
		return (x * 15 + y) * 15 + z;
	}

	public bool UpdateMeshInThread()
	{
		if (!_updateRunning || _updateReady || _isFinishing)
		{
			return false;
		}
		long profileStart = ProcgenProfiler.Begin();
		Vector3I chunkOffset = (HasChunkIDAsOffset ? (ChunkID * ChunkSize) : Vector3I.Zero);
		int border = (HasBorder ? 1 : 0);
		int minX = chunkOffset.X - border;
		int minY = chunkOffset.Y - border;
		int minZ = chunkOffset.Z - border;
		int maxX = chunkOffset.X + ChunkSize + border;
		int maxY = chunkOffset.Y + ChunkSize + border;
		int maxZ = chunkOffset.Z + ChunkSize + border;
		int length = (maxX - minX + 3) * (maxY - minY + 3) * (maxZ - minZ + 3);
		if (_densityCache == null || _densityCache.Length < length)
		{
			_densityCache = new float[length];
		}
		if (_materialCache == null || _materialCache.Length < length)
		{
			_materialCache = new byte[length];
		}
		long fillStart = ProcgenProfiler.Begin();
		ProceduralCaveComponent.BeginGenerationScope();
		try
		{
			for (int x = minX - 1; x <= maxX + 1; x++)
			{
				for (int y = minY - 1; y <= maxY + 1; y++)
				{
					for (int z = minZ - 1; z <= maxZ + 1; z++)
					{
						VoxelData v = _field.GetVoxelAt(new Vector3I(x, y, z));
						_densityCache[Idx(x - (minX - 1), y - (minY - 1), z - (minZ - 1))] = v.density;
						_materialCache[Idx(x - (minX - 1), y - (minY - 1), z - (minZ - 1))] = v.materialId;
					}
				}
			}
		}
		finally
		{
			ProceduralCaveComponent.EndGenerationScope();
		}
		ProcgenProfiler.End(ProcgenProfiler.Stage.MeshFill, fillStart);
		if (_safeSwapIsA)
		{
			DualContour3D.DualContour3DUpdateMesh_Partial(ref _densityCache, ref _materialCache, minX, minY, minZ, maxX, maxY, maxZ, -chunkOffset, ref _verticesB, ref _indicesB, ref _materialsB);
		}
		else
		{
			DualContour3D.DualContour3DUpdateMesh_Partial(ref _densityCache, ref _materialCache, minX, minY, minZ, maxX, maxY, maxZ, -chunkOffset, ref _verticesA, ref _indicesA, ref _materialsA);
		}
		_updateReady = true;
		_updateRunning = false;
		_field.ChunksNeedingUpdate.Enqueue(this);
		ProcgenProfiler.End(ProcgenProfiler.Stage.MeshThread, profileStart);
		return true;
	}

	public bool Update(double delta)
	{
		if (_updateReady && !_isFinishing)
		{
			_isFinishing = true;
			if (!_shouldRender)
			{
				DisableVisuals();
				_isFinishing = false;
				_updateReady = false;
			}
			else if (_safeSwapIsA)
			{
				DualContour3D.DualContour3DUpdateMesh_Finish(_verticesB, _indicesB, _materialsB, FinishMeshGeneration);
			}
			else
			{
				DualContour3D.DualContour3DUpdateMesh_Finish(_verticesA, _indicesA, _materialsA, FinishMeshGeneration);
			}
		}
		if (IsDirty() && !_isFinishing && !_updateRunning)
		{
			if (_shouldRender && !IsCustomChunk && _field.HasNeighbourInLoading(ChunkID))
			{
				return false;
			}
			if (_shouldRender)
			{
				_updateReady = false;
				_updateRunning = true;
				_field.ScheduleThreadUpdate(this);
			}
			else
			{
				DisableVisuals();
			}
			ClearDirty();
		}
		return !_isDirty;
	}

	private void FinishMeshGeneration(Mesh mesh, ConcavePolygonShape3D shape)
	{
		if (_parent.IsValid())
		{
			if (mesh.GetSurfaceCount() > 0)
			{
				mesh.SurfaceSetMaterial(0, Material);
			}
			MeshInstance.Mesh = mesh;
			SetCollisionShape(shape);
			MeshInstance.Visible = true;
			MeshInstance.Visible = GetShouldShowVisually();
			_field.UpdateRenderInstancedMeshesOnChunk(ChunkID);
			_safeSwapIsA = !_safeSwapIsA;
			if (!_staticBody.IsInsideTree())
			{
				_parent.AddChild(_staticBody, forceReadableName: false, Node.InternalMode.Disabled);
			}
			if (!MeshInstance.IsInsideTree())
			{
				_parent.AddChild(MeshInstance, forceReadableName: false, Node.InternalMode.Disabled);
			}
			_isFinishing = false;
			_updateReady = false;
		}
	}

	public void Destroy()
	{
		if (!_isDestroyed)
		{
			_isDestroyed = true;
			Interlocked.Increment(ref DestroyedCount);
			if (MeshInstance.IsValid())
			{
				MeshInstance.QueueFree();
			}
			if (CollisionShape.IsValid())
			{
				CollisionShape.QueueFree();
			}
			if (_staticBody.IsValid())
			{
				_staticBody.QueueFree();
			}
			if (_isFinishing)
			{
				_verticesA = new List<Vector3>();
				_indicesA = new List<int>();
				_materialsA = new List<byte>();
				_verticesB = new List<Vector3>();
				_indicesB = new List<int>();
				_materialsB = new List<byte>();
			}
			else
			{
				_verticesA.Clear();
				_indicesA.Clear();
				_materialsA.Clear();
				_verticesB.Clear();
				_indicesB.Clear();
				_materialsB.Clear();
			}
			_pendingShape = null;
			_field = null;
			_parent = null;
			Voxels = null;
			ChunkLoaders.Clear();
			IsAlive = false;
		}
	}

	private static int GetNewCollidersPerTick()
	{
		return 0;
	}

	private void SetCollisionShape(ConcavePolygonShape3D shape)
	{
		bool isUpdate = CollisionShape.Shape != null;
		if (NewCollidersPerTick <= 0 || shape == null || TryTakeColliderSlot(isUpdate))
		{
			_pendingShape = null;
			CollisionShape.Shape = shape;
			CollidersApplied++;
			return;
		}
		if (_pendingShape == null)
		{
			PendingColliders.Enqueue(this);
		}
		_pendingShape = shape;
	}

	private static bool TryTakeColliderSlot(bool force)
	{
		ulong tick = Engine.GetPhysicsFrames();
		if (tick != _colliderTick)
		{
			_colliderTick = tick;
			_collidersThisTick = 0;
		}
		if (!force && _collidersThisTick >= NewCollidersPerTick)
		{
			return false;
		}
		_collidersThisTick++;
		return true;
	}

	public static void ApplyPendingColliders()
	{
		if (PendingColliders.Count == 0)
		{
			return;
		}
		ulong frame = Engine.GetProcessFrames();
		if (frame == _pumpFrame)
		{
			return;
		}
		_pumpFrame = frame;
		while (PendingColliders.Count > 0)
		{
			VoxelChunk3DComponent chunk = PendingColliders.Peek();
			if (chunk._pendingShape == null || !chunk.IsAlive || !chunk.CollisionShape.IsValid())
			{
				chunk._pendingShape = null;
				PendingColliders.Dequeue();
				continue;
			}
			if (!TryTakeColliderSlot(force: false))
			{
				break;
			}
			PendingColliders.Dequeue();
			chunk.CollisionShape.Shape = chunk._pendingShape;
			chunk._pendingShape = null;
			CollidersApplied++;
		}
	}

	private void DisableVisuals()
	{
		MeshInstance.Mesh = null;
		CollisionShape.Shape = null;
		_pendingShape = null;
		if (_staticBody.IsInsideTree())
		{
			_staticBody.GetParent().RemoveChild(_staticBody);
		}
		if (MeshInstance.IsInsideTree())
		{
			MeshInstance.GetParent().RemoveChild(MeshInstance);
		}
	}
}
