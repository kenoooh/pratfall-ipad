#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class WormMovementComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public float Speed = 5f;

	[Export(PropertyHint.None, "")]
	public Vector3 Gravity = new Vector3(0f, -0.98100007f, 0f);

	[Export(PropertyHint.None, "")]
	public float DigDistance = 1f;

	[Export(PropertyHint.None, "")]
	public float DigRadius = 1.5f;

	[Export(PropertyHint.None, "")]
	public float RecordingInterval = 0.3f;

	[Export(PropertyHint.None, "")]
	public float LifeTimeAfterTargetReached = 10f;

	[Export(PropertyHint.None, "")]
	public int SegmentAmount = 20;

	[Export(PropertyHint.None, "")]
	public PackedScene SegmentScene;

	[Export(PropertyHint.None, "")]
	public PackedScene HeadSegmentScene;

	[Export(PropertyHint.None, "")]
	public PackedScene TaildSegmentScene;

	[Export(PropertyHint.None, "")]
	public DynamicParticleSystem ParticleSystem;

	[Export(PropertyHint.None, "")]
	public float ParticleSpawnInterval = 0.5f;

	[Export(PropertyHint.None, "")]
	public int BuryParticleAmount = 5;

	[Export(PropertyHint.None, "")]
	public int DigParticleAmount = 20;

	[Export(PropertyHint.None, "")]
	public float DigSegmentsParticleChance = 3f;

	[Export(PropertyHint.None, "")]
	public float DigParticleDistanceToPlayer = 20f;

	[Export(PropertyHint.None, "")]
	public ushort Damage = 500;

	[Export(PropertyHint.None, "")]
	public float KnockbackForce = 10f;

	[Export(PropertyHint.None, "")]
	public float HomingDistance = 5f;

	[Export(PropertyHint.None, "")]
	public float HomingAccuracy = 2f;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D WormSoundPlayer;

	[Export(PropertyHint.None, "")]
	public float HitFlashDuration = 0.2f;

	[Export(PropertyHint.None, "")]
	public AudioClip DamageSound;

	[Export(PropertyHint.None, "")]
	public float HitMovementStoppedDuration = 2f;

	[Export(PropertyHint.None, "")]
	public PackedScene GoldClumpScene;

	[Export(PropertyHint.None, "")]
	public int GoldClumpChancePerSegment = 20;

	[Export(PropertyHint.None, "")]
	public float ClumpSpawnRadius = 1.5f;

	public Node3D Target;

	private Vector3 _lastDigPosition;

	private Vector3 _lastPosition;

	private List<Node3D> _segments = new List<Node3D>();

	private List<CollisionShape3D> _segmentColliders = new List<CollisionShape3D>();

	private List<Area3D> _segmentAreas = new List<Area3D>();

	private float _particleSpawnTime;

	private List<(Vector3, Basis, float)> _segmentHistory = new List<(Vector3, Basis, float)>();

	private List<(double, int)> _segmentTimes = new List<(double, int)>();

	private List<ShaderMaterial> _materials = new List<ShaderMaterial>();

	private NetworkVarVector3 _currentPosition = new NetworkVarVector3();

	private NetworkVarVector3 _velocity = new NetworkVarVector3();

	private NetworkVarBool _isEnding = new NetworkVarBool();

	private NetworkVarFloat _currentTime = new NetworkVarFloat();

	public NetworkVarInt SpawnId = new NetworkVarInt();

	private bool _isHoming = true;

	private Vector3 _startPosition;

	private double _timeTargetReached;

	private double _lastHitTime = -100.0;

	private static StringName HitFlashMixShaderParam = new StringName("hit_flash_mix");

	private List<StaticBody3DEntity> _clumps = new List<StaticBody3DEntity>();

	private bool _hadStart;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_currentPosition);
		Entity.NetworkComponent.RegisterVar(_isEnding);
		Entity.NetworkComponent.RegisterVar(_velocity);
		Entity.NetworkComponent.RegisterVar(_currentTime);
		Entity.NetworkComponent.RegisterVar(SpawnId);
		_currentPosition.OnRemoteValueChanged += delegate(Vector3 vector3)
		{
			GetEntity<Node3D>().GlobalPosition = vector3;
		};
	}

	public void OnStart()
	{
		_hadStart = true;
		Node3D root = GetEntity<Node3D>();
		_lastDigPosition = root.GlobalPosition;
		_lastPosition = root.GlobalPosition;
		_startPosition = root.GlobalPosition;
		_isHoming = true;
		if (Entity.NetworkComponent.HasAuthority())
		{
			_velocity.Value = (Target.GlobalPosition - root.GlobalPosition).Normalized() * Speed;
		}
		ExplosionReceiverComponent explosionReceiverComponent = Entity.ExplosionReceiverComponent;
		explosionReceiverComponent.OnHitByNonRandomExplosion = (Action)Delegate.Combine(explosionReceiverComponent.OnHitByNonRandomExplosion, (Action)delegate
		{
			if ((double)Time.GetTicksMsec() - _lastHitTime > 10000.0)
			{
				DamageSound.Play(GetEntity<Node3D>().GlobalPosition);
			}
			WorldEntity.Instance.WormSpawnComponent.MarkWormDead();
			_lastHitTime = Time.GetTicksMsec();
		});
		bool spawnGold = false;
		if (GameModeManager.Instance.IsValid())
		{
			GameModeType type = GameModeManager.Instance.GetCurrentModeType();
			if (type == GameModeType.Default || type == GameModeType.Progression)
			{
				spawnGold = true;
			}
		}
		Pcg32 random = new Pcg32((ulong)(ProceduralCaveComponent.Instance.WorldSeed + SpawnId.Value));
		for (int i = 0; i < SegmentAmount; i++)
		{
			PackedScene scene = SegmentScene;
			if (i == 0)
			{
				scene = HeadSegmentScene;
			}
			if (i == SegmentAmount - 1)
			{
				scene = TaildSegmentScene;
			}
			Node3D segment = (Node3D)scene.Instantiate(PackedScene.GenEditState.Disabled);
			_segments.Add(segment);
			root.AddChild(segment, forceReadableName: false, InternalMode.Disabled);
			CollisionShape3D shape = Helper.GetChildOfType<CollisionShape3D>(segment);
			_segmentColliders.Add(shape);
			shape.Reparent(root);
			Area3D area3D = Helper.GetChildOfType<Area3D>(segment);
			area3D.BodyEntered += OnAreaEntered;
			_segmentAreas.Add(area3D);
			area3D.Reparent(root);
			Helper.IterateChildrenRecursively(segment, (Node child) => true, delegate(MeshInstance3D child)
			{
				_materials.Add(child.GetMaterialOverlay() as ShaderMaterial);
			});
			_segmentTimes.Add((0.0, 0));
			if (!spawnGold || !((float)random.Next(0, 1000) / 10f < (float)GoldClumpChancePerSegment))
			{
				continue;
			}
			Node3D clump = (Node3D)GoldClumpScene.Instantiate(PackedScene.GenEditState.Disabled);
			float rot = Mathf.DegToRad(random.Next(-90, 90));
			Basis rotation = Basis.FromEuler(new Vector3(0f, 0f, rot), EulerOrder.Yxz);
			clump.Position = Vector3.Up * ClumpSpawnRadius * rotation;
			clump.Basis = default(Basis).LookingAtSafe(Vector3.Zero, Vector3.Forward, clump.Position.Normalized());
			segment.AddChild(clump, forceReadableName: false, InternalMode.Disabled);
			StaticBody3DEntity clumpEntity = clump as StaticBody3DEntity;
			int clumpIndex = _clumps.Count;
			_clumps.Add(clumpEntity);
			DeathComponent deathComponent = clumpEntity.DeathComponent;
			deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, (Action)delegate
			{
				if (clumpEntity.IsEntityValid())
				{
					Entity.NetworkComponent.SendEvent(164, new NetworkEventInt(clumpIndex), NetworkMessageSendOption.Reliable, "Constants.EventIdNotifyWormClumpDeath");
				}
			});
		}
		_segmentHistory.Insert(0, (_startPosition, default(Basis).LookingAtSafe(Vector3.Zero, _velocity, Vector3.Up), _currentTime.Value));
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Combine(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void OnNetworkEventReceived(ushort eventId, NetworkFrameEvent eventData)
	{
		if (eventId == 164)
		{
			NetworkEventInt e = eventData.GetEvent<NetworkEventInt>();
			if (_clumps[e.Value].IsEntityValid())
			{
				_clumps[e.Value].QueueFree();
			}
		}
	}

	public void OnDestroy()
	{
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnNetworkEventReceived = (NetworkEventReceived)Delegate.Remove(networkComponent.OnNetworkEventReceived, new NetworkEventReceived(OnNetworkEventReceived));
	}

	private void OnAreaEntered(Node3D obj)
	{
		if (obj is Player player && player.NetworkComponent.HasAuthority())
		{
			player.HitPointsComponent.TakeDamage(Damage);
			Vector3 dir = obj.Position - player.GlobalPosition;
			dir.Y = 0f;
			dir = dir.Normalized();
			dir.Y = 0.5f;
			dir = dir.Normalized();
			Vector3 impulse = dir * KnockbackForce;
			player.ApplyCentralImpulseSafe(impulse * player.Mass);
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		if (!_hadStart)
		{
			return;
		}
		if (Entity.NetworkComponent.HasAuthority())
		{
			_currentTime.Value += (float)delta;
		}
		if ((double)Time.GetTicksMsec() - _lastHitTime < (double)(HitFlashDuration * 1000f))
		{
			float mix = (float)((double)Time.GetTicksMsec() - _lastHitTime) / 1000f / HitFlashDuration;
			mix = 1f - Mathf.Clamp(mix, 0f, 1f);
			foreach (ShaderMaterial material in _materials)
			{
				material.SetShaderParameter(HitFlashMixShaderParam, mix);
			}
		}
		else if (!Mathf.IsEqualApprox(_lastHitTime, -100.0))
		{
			_lastHitTime = -100.0;
			foreach (ShaderMaterial material2 in _materials)
			{
				material2.SetShaderParameter(HitFlashMixShaderParam, 0);
			}
		}
		try
		{
			UpdateWormPosition(delta);
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
		if (!Player.LocalPlayer.IsValid())
		{
			return;
		}
		Node3D root = GetEntity<Node3D>();
		_particleSpawnTime += (float)delta;
		if (_particleSpawnTime >= ParticleSpawnInterval)
		{
			_particleSpawnTime -= ParticleSpawnInterval;
			List<(double, int)> segmentTimes = _segmentTimes;
			if (segmentTimes[segmentTimes.Count - 1].Item2 == 0)
			{
				ParticleSystem.NumParticles = BuryParticleAmount;
				SpawnRandomParticle(_startPosition);
			}
			if ((bool)_isEnding)
			{
				ParticleSystem.NumParticles = BuryParticleAmount;
				SpawnRandomParticle(root.GlobalPosition);
			}
		}
	}

	public Vector3 GetClosestPointOnWorm(Vector3 pos)
	{
		Node3D closestSegment = null;
		float closestDist = float.MaxValue;
		for (int i = 0; i < _segments.Count; i++)
		{
			Node3D segment = _segments[i];
			float dist = segment.GlobalPosition.DistanceSquaredTo(pos);
			if (dist < closestDist)
			{
				closestDist = dist;
				closestSegment = segment;
			}
		}
		return closestSegment?.GlobalPosition ?? GetEntity<Node3D>().GlobalPosition;
	}

	private void UpdateWormPosition(double delta)
	{
		Node3D root = GetEntity<Node3D>();
		Vector3 newPos = root.GlobalPosition;
		if (Entity.NetworkComponent.HasAuthority() && !_isEnding)
		{
			Vector3 targetPosition = Vector3.Zero;
			if (Target.IsValid())
			{
				targetPosition = Target.GlobalPosition;
			}
			Dictionary<Type, List<Node>> instancesDict = NodeInstanceRegistry.Instance.GetInstancesDict();
			InteractableThumperComponent targetThumper = null;
			if (instancesDict.TryGetValue(typeof(InteractableThumperComponent), out var thumpers) && thumpers.Count > 0)
			{
				List<Node> list = thumpers;
				targetThumper = list[list.Count - 1] as InteractableThumperComponent;
				if (targetThumper.IsValid())
				{
					targetPosition = targetThumper.GetEntity<Node3D>().GlobalPosition;
				}
			}
			if (!Target.IsValid())
			{
				_isHoming = false;
				_timeTargetReached = (float)_currentTime;
			}
			if (_isHoming)
			{
				if (targetPosition.DistanceTo(root.GlobalPosition) > HomingDistance)
				{
					Vector3 targetVel = (targetPosition - root.GlobalPosition).Normalized() * Speed;
					_velocity.Value = _velocity.Value.Lerp(targetVel, HomingAccuracy * (float)delta);
				}
				else
				{
					_isHoming = false;
					_timeTargetReached = (float)_currentTime;
					if (targetThumper.IsValid())
					{
						targetThumper.WormReached();
					}
				}
			}
			if (!_isHoming)
			{
				_velocity.Value += Gravity * (float)delta;
			}
			if (_velocity.Value.Length() > Speed)
			{
				_velocity.Value = _velocity.Value.Normalized() * Speed;
			}
			root.GlobalPosition += _velocity.Value * (float)delta;
			_currentPosition.Value = root.GlobalPosition;
		}
		newPos = root.GlobalPosition;
		root.LookAtSafe(root.GlobalPosition - _velocity, Vector3.Up);
		if (!_isEnding)
		{
			float num = _currentTime;
			List<(Vector3, Basis, float)> segmentHistory = _segmentHistory;
			if (num - segmentHistory[segmentHistory.Count - 1].Item3 >= RecordingInterval)
			{
				_segmentHistory.Add((newPos, root.GlobalBasis, _currentTime));
				_lastPosition = newPos;
			}
		}
		for (int i = 0; i < _segments.Count; i++)
		{
			Node3D segment = _segments[i];
			CollisionShape3D shape = _segmentColliders[i];
			Area3D area = _segmentAreas[i];
			if (_segmentHistory.Count <= i + 1)
			{
				segment.GlobalPosition = _startPosition;
				shape.GlobalPosition = _startPosition;
				area.GlobalPosition = _startPosition;
				continue;
			}
			(double, int) currentState = _segmentTimes[i];
			int currentIndex = currentState.Item2;
			_segmentTimes[i] = (currentState.Item1 + delta, currentState.Item2);
			if (currentIndex < _segmentHistory.Count - 2 && _segmentTimes[i].Item1 > (double)_segmentHistory[currentIndex + 1].Item3)
			{
				currentIndex++;
				_segmentTimes[i] = (_segmentTimes[i].Item1, currentIndex);
			}
			if (currentIndex >= _segmentHistory.Count - 1)
			{
				currentIndex = _segmentHistory.Count - 2;
			}
			double fromTime = _segmentHistory[currentIndex + 1].Item3;
			double toTime = _segmentHistory[currentIndex].Item3;
			Basis fromBasis = _segmentHistory[currentIndex + 1].Item2.Orthonormalized();
			Basis toBasis = _segmentHistory[currentIndex].Item2.Orthonormalized();
			Vector3 fromPos = _segmentHistory[currentIndex + 1].Item1;
			Vector3 toPos = _segmentHistory[currentIndex].Item1;
			float t = (float)(_segmentTimes[i].Item1 - fromTime) / (float)(toTime - fromTime);
			t = Mathf.Clamp(t, 0f, 1f);
			Vector3 pos = (shape.GlobalPosition = (segment.GlobalPosition = fromPos.Lerp(toPos, t)));
			area.GlobalPosition = pos;
			Basis newBasis = fromBasis.Slerp(toBasis, t).Orthonormalized();
			if (newBasis.IsFinite())
			{
				segment.GlobalBasis = newBasis;
			}
			shape.GlobalRotation = segment.GlobalRotation;
			area.GlobalRotation = segment.GlobalRotation;
		}
		if (Player.LocalPlayer.IsValid())
		{
			WormSoundPlayer.GlobalPosition = GetClosestPointOnWorm(Player.LocalPlayer.CameraShakeComponent.GetCurrentCameraPosition());
		}
		if (Entity.NetworkComponent.HasAuthority() && !_isHoming)
		{
			if (!_isEnding && (double)(float)_currentTime - _timeTargetReached > (double)LifeTimeAfterTargetReached && (ProceduralCaveComponent.Instance.VoxelField.GetVoxelAtWorldPosition(root.GlobalPosition + _velocity.Value.Normalized() * DigRadius * 1.5f).density < 0f || (double)(float)_currentTime - _timeTargetReached > (double)(LifeTimeAfterTargetReached * 3f)))
			{
				_isEnding.Value = true;
			}
			List<(double, int)> segmentTimes = _segmentTimes;
			double item = segmentTimes[segmentTimes.Count - 1].Item1;
			List<(Vector3, Basis, float)> segmentHistory2 = _segmentHistory;
			if (item > (double)segmentHistory2[segmentHistory2.Count - 1].Item3)
			{
				root.QueueFree();
				return;
			}
		}
		if (!(newPos.DistanceSquaredTo(_lastDigPosition) > DigDistance * DigDistance))
		{
			return;
		}
		if (Player.LocalPlayer.IsValid() && Player.LocalPlayer.GlobalPosition.DistanceTo(newPos) < DigParticleDistanceToPlayer)
		{
			if (ProceduralCaveComponent.Instance.VoxelField.GetVoxelAtWorldPosition(newPos).density < 0f)
			{
				ParticleSystem.NumParticles = DigParticleAmount;
				SpawnRandomParticle(newPos);
			}
			for (int j = 0; j < _segments.Count; j++)
			{
				if ((float)GD.RandRange(0, 100) < DigSegmentsParticleChance)
				{
					ParticleSystem.NumParticles = DigParticleAmount;
					SpawnRandomParticle(_segments[j].GlobalPosition);
				}
			}
		}
		ProceduralCaveComponent.Instance.VoxelField.AddSphere(newPos, DigRadius, null, cut: true);
		ProceduralCaveComponent.Instance.VoxelField.ClearInstancedMeshesAtPosition(newPos, DigRadius + 1f);
		_lastDigPosition = newPos;
	}

	private void SpawnRandomParticle(Vector3 pos)
	{
		MaterialConfig material = GetBiomeMaterialAt(pos);
		DynamicParticleManager.Instance.SpawnParticleSystem(ParticleSystem, pos, material.ParticleColor);
	}

	private MaterialConfig GetBiomeMaterialAt(Vector3 pos)
	{
		int index = ProceduralCaveComponent.Instance.GetIndexForDepthPosition(pos.RoundToVector3I());
		BiomeDepthMapping biome = ProceduralCaveComponent.Instance.GetBiomeMappingForDepthIndex(index);
		if (biome.IsValid())
		{
			return biome.Biome.DefaultBiomeMaterial;
		}
		return ProceduralCaveComponent.Instance.GetMaterialForId(0);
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
		return ComponentType.WormMovementComponent;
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
