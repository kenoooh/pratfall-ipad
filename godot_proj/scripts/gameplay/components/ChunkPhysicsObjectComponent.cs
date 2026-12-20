using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class ChunkPhysicsObjectComponent : Node3D, IComponent
{
	public static bool GlobalChunksLoaded = true;

	[Export(PropertyHint.None, "")]
	public float BackInBoundsDelay = 1f;

	[Export(PropertyHint.None, "")]
	public bool UnfreezeAfterTimeout = true;

	[Export(PropertyHint.None, "")]
	public int CheckInterval = 1;

	public bool IsCurrentlyWaitingForLoad;

	private bool _isOutOfBounds;

	private Vector3 _lastLinearVelocity;

	private Vector3 _lastAngularVelocity;

	private JobHandle _backInBoundsJob;

	private JobHandle _boundsTimeoutJob;

	private Vector3I _lastChunkPos;

	private RigidBody3D _root;

	private int _tick;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _EnterTree()
	{
		RegisterComponent();
	}

	public override void _Ready()
	{
		_root = GetEntity<RigidBody3D>();
		if (CheckInterval > 1)
		{
			_tick = (int)(GetInstanceId() % (ulong)CheckInterval);
		}
	}

	public void Reset()
	{
		Job.Cancel(ref _backInBoundsJob);
		Job.Cancel(ref _boundsTimeoutJob);
		_root.Freeze = false;
		_isOutOfBounds = false;
	}

	public override void _PhysicsProcess(double delta)
	{
		if ((CheckInterval > 1 && ++_tick % CheckInterval != 0) || !Entity.NetworkComponent.HasAuthority() || !ProceduralCaveComponent.Instance.IsValid() || ProceduralCaveComponent.Instance.VoxelField == null || !_root.IsValid())
		{
			return;
		}
		Vector3I chunkPos = ProceduralCaveComponent.Instance.VoxelField.GetChunkIdFromWorldPosition(_root.GlobalPosition);
		bool chunkLoaded = ProceduralCaveComponent.Instance.VoxelField.IsChunkLoadedAndHasCollider(chunkPos);
		if (!GlobalChunksLoaded)
		{
			chunkLoaded = false;
		}
		if (!chunkLoaded)
		{
			if (UnfreezeAfterTimeout && _lastChunkPos != chunkPos)
			{
				_lastChunkPos = chunkPos;
				Job.Cancel(ref _boundsTimeoutJob);
				_boundsTimeoutJob = WaitJob.Create(delegate
				{
					if (this.IsValid() && _root.IsValid())
					{
						Unfreeze();
						_boundsTimeoutJob = JobHandle.Invalid;
					}
				}, 5.0);
			}
			Job.Cancel(ref _backInBoundsJob);
			_root.Freeze = true;
			if (!_isOutOfBounds)
			{
				_isOutOfBounds = true;
				IsCurrentlyWaitingForLoad = true;
				_lastLinearVelocity = _root.LinearVelocity;
				_lastAngularVelocity = _root.AngularVelocity;
			}
			return;
		}
		Job.Cancel(ref _boundsTimeoutJob);
		if (!_isOutOfBounds)
		{
			return;
		}
		_isOutOfBounds = false;
		IsCurrentlyWaitingForLoad = false;
		if (_backInBoundsJob.IsValid())
		{
			return;
		}
		_backInBoundsJob = WaitJob.Create(delegate
		{
			if (this.IsValid() && _root.IsValid())
			{
				Unfreeze();
			}
		}, BackInBoundsDelay);
	}

	private void Unfreeze()
	{
		if (this.IsValid())
		{
			RigidBody3D entity = GetEntity<RigidBody3D>();
			entity.Freeze = false;
			entity.LinearVelocity = _lastLinearVelocity;
			entity.AngularVelocity = _lastAngularVelocity;
			_backInBoundsJob = JobHandle.Invalid;
			_isOutOfBounds = false;
		}
	}

	[DebugAction("ChunkObject")]
	private void AddRandomImpulse()
	{
		RigidBody3DEntity entity = GetEntity<RigidBody3DEntity>();
		Vector3 impulse = default(Vector3);
		impulse.X = (float)GD.RandRange(-1.0, 1.0);
		impulse.Y = (float)GD.RandRange(0.0, 1.0);
		impulse.Z = (float)GD.RandRange(-1.0, 1.0);
		entity.ApplyCentralImpulseSafe(impulse * 100000f);
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.ChunkPhysicsObjectComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
