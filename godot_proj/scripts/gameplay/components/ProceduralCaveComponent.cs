#define INCLUDE_LOGGING
#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Collections;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class ProceduralCaveComponent : Node3D, IComponent, ILifecycleHandler
{
	private sealed class DepthEntry
	{
		public BiomeDepthMapping Mapping;

		public int ModifiedDepth;
	}

	public static ProceduralCaveComponent Instance;

	[Export(PropertyHint.None, "")]
	public MaterialConfig[] Materials;

	[Export(PropertyHint.None, "")]
	public MaterialConfig MaterialStone;

	[Export(PropertyHint.None, "")]
	public MaterialConfig MaterialRockHard;

	[Export(PropertyHint.None, "")]
	public BiomeGenerationConfig HubBiomeGenerationConfig;

	[Export(PropertyHint.None, "")]
	public BiomeGenerationConfig[] BiomeGenerationConfigs;

	[Export(PropertyHint.None, "")]
	public BiomeConfig[] DefaultInfiniteBiomeConfigs;

	[Export(PropertyHint.None, "")]
	public BiomeConfig DefaultBiome;

	[Export(PropertyHint.None, "")]
	public Material Material;

	[Export(PropertyHint.None, "")]
	public Material MaterialSwitch2;

	[Export(PropertyHint.None, "")]
	public int ChunkSize = 10;

	[Export(PropertyHint.None, "")]
	public int StartCaveRadius = 5;

	[Export(PropertyHint.None, "")]
	public bool SpawnStartCave = true;

	[Export(PropertyHint.None, "")]
	public double FinalizeSceneLoadTimeout = 10.0;

	public VoxelField3D VoxelField;

	private BiomeDepthMapping _defaultDepthMappingLow = new BiomeDepthMapping();

	private BiomeDepthMapping _defaultDepthMappingHigh = new BiomeDepthMapping();

	private bool _hasSpawnedStartCave;

	private readonly HashSet<ulong> _objectsMarkedAsDead = new HashSet<ulong>();

	private readonly HashSet<ulong> _objectsAlive = new HashSet<ulong>();

	private readonly HashSet<Node> _pendingSpawns = new HashSet<Node>();

	private readonly NetworkVarInt _worldSeed = new NetworkVarInt();

	private bool _updateMaterialEverySecond;

	private float _materialUpdateTime;

	private JobHandle _finalizeSceneLoadJob;

	private static int _debugForceNextSeed = -1;

	private static readonly StringName AlbedoParamName = new StringName("x_albedo");

	private static readonly StringName AlbedoWallParamName = new StringName("x_albedo_wall");

	private static readonly StringName EmissionMapParamName = new StringName("x_emission");

	private static readonly StringName NormalMapParamName = new StringName("x_normal_map");

	private static readonly StringName RoughnessParamName = new StringName("x_roughness");

	private static readonly StringName MetaParamName = new StringName("meta");

	public bool RecordProceduralSpawns;

	public ConcurrentDictionary<PackedScene, List<int>> RecordedSpawns = new ConcurrentDictionary<PackedScene, List<int>>();

	private BiomeGenerationConfig _currentBiomeGenerationConfig;

	private bool _didCalculateBottomDepth;

	private float _bottomDepth;

	private BiomeConfig _defaultBiomeConfig;

	private CustomGameSettingsBiomeLength _biomeLength;

	private DepthEntry[] _depthCache;

	[ThreadStatic]
	private static int _generationScopeDepth;

	[ThreadStatic]
	private static bool _generationScopeConvert;

	private static Material _cachedMaterial;

	private IEntity __internalEntity;

	public int WorldSeed => _worldSeed.Value;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public static void BeginGenerationScope()
	{
		if (_generationScopeDepth++ == 0)
		{
			_generationScopeConvert = CustomGameManager.Instance.IsValid() && CustomGameManager.IsActive();
		}
	}

	public static void EndGenerationScope()
	{
		if (_generationScopeDepth > 0)
		{
			_generationScopeDepth--;
		}
	}

	private static byte ConvertMaterial(byte materialId)
	{
		if (_generationScopeDepth > 0 && !_generationScopeConvert)
		{
			return materialId;
		}
		return CustomGameManager.ConvertMaterial(materialId);
	}

	private VoxelChunk3DComponent CreateChunk(Material material, int size, Vector3 worldPosition, Vector3I chunkId)
	{
		return new VoxelChunk3DComponent(size, this, VoxelField, worldPosition)
		{
			ChunkID = chunkId,
			Material = material
		};
	}

	public void OnEnterTree()
	{
		Instance = this;
	}

	public void OnReady()
	{
		_depthCache = null;
		if (WorldEntity.Instance.IsHub)
		{
			_currentBiomeGenerationConfig = HubBiomeGenerationConfig;
		}
		else
		{
			CustomGameSettingsSingleBiome biomeMode = CustomGameManager.GetGameSettings(CustomGameSettings.SingleBiome, CustomGameSettingsSingleBiome.AllBiomes);
			if (CustomGameManager.IsActive() && biomeMode >= CustomGameSettingsSingleBiome.AllBiomes && (int)biomeMode < BiomeGenerationConfigs.Length)
			{
				_currentBiomeGenerationConfig = BiomeGenerationConfigs[(int)biomeMode];
			}
			else
			{
				_currentBiomeGenerationConfig = GameModeManager.Instance.GetCurrentMode().GetBiomeGenerationConfig();
			}
		}
		Entity.NetworkComponent.RegisterVar(_worldSeed);
		_worldSeed.OnValueChanged += delegate
		{
			InitWorld();
		};
		if (Entity.NetworkComponent.HasAuthority())
		{
			int seed = GameModeManager.Instance.GetCurrentMode().GetWorldSeed();
			if (LateJoinManager.Instance.IsValid() && LateJoinManager.Instance.IsLateSpawning)
			{
				seed = LateJoinManager.Instance.Seed;
			}
			int? seedOverride = PratfallBenchmark.GetSeedOverride();
			if (seedOverride.HasValue)
			{
				seed = seedOverride.Value;
			}
			if (seed == 0)
			{
				seed = 1;
			}
			_worldSeed.Value = seed;
			if (_debugForceNextSeed != -1)
			{
				_worldSeed.Value = _debugForceNextSeed;
				_debugForceNextSeed = -1;
			}
		}
		_defaultBiomeConfig = DefaultBiome;
		_biomeLength = CustomGameManager.GetGameSettings(CustomGameSettings.BiomeLength, CustomGameSettingsBiomeLength.Default);
		if (_biomeLength == CustomGameSettingsBiomeLength.Infinite)
		{
			CustomGameSettingsSingleBiome biomeMode2 = CustomGameManager.GetGameSettings(CustomGameSettings.SingleBiome, CustomGameSettingsSingleBiome.AllBiomes);
			_defaultBiomeConfig = DefaultInfiniteBiomeConfigs[(int)biomeMode2];
		}
		_defaultDepthMappingLow.Depth = -100;
		_defaultDepthMappingLow.Biome = _defaultBiomeConfig;
		_defaultDepthMappingHigh.Depth = GetTotalDepth(_currentBiomeGenerationConfig.BiomeConfigDepths[_currentBiomeGenerationConfig.BiomeConfigDepths.Length - 1]);
		_defaultDepthMappingHigh.Biome = _defaultBiomeConfig;
		_defaultDepthMappingLow.ModifiedDepth = _defaultDepthMappingLow.Depth;
		_defaultDepthMappingHigh.ModifiedDepth = _defaultDepthMappingHigh.Depth;
		if (!_cachedMaterial.IsValid())
		{
			if (MaterialSwitch2.IsValid() && UseLiteCaveShader())
			{
				Material = MaterialSwitch2;
			}
			UpdateProceduralMaterial();
			_cachedMaterial = Material;
		}
		else
		{
			Material = _cachedMaterial;
		}
	}

	public BiomeDepthMapping[] GetBiomeConfigDepths()
	{
		return _currentBiomeGenerationConfig.BiomeConfigDepths;
	}

	public float GetBottomDepth()
	{
		if (_didCalculateBottomDepth)
		{
			return _bottomDepth;
		}
		float depth = 600f;
		if (_currentBiomeGenerationConfig.IsValid())
		{
			depth = _currentBiomeGenerationConfig.BottomDepth;
		}
		switch (CustomGameManager.GetGameSettings(CustomGameSettings.BiomeLength, CustomGameSettingsBiomeLength.Default))
		{
		case CustomGameSettingsBiomeLength.Infinite:
			depth = 1f;
			break;
		default:
		{
			if (!_currentBiomeGenerationConfig.IsValid())
			{
				break;
			}
			depth = 0f;
			BiomeDepthMapping[] biomeConfigDepths = _currentBiomeGenerationConfig.BiomeConfigDepths;
			foreach (BiomeDepthMapping biomeDepthMapping in biomeConfigDepths)
			{
				if (biomeDepthMapping.CountInTotalDepth)
				{
					depth += (float)biomeDepthMapping.ModifiedDepth;
				}
			}
			depth += _currentBiomeGenerationConfig.DepthOffset;
			break;
		}
		case CustomGameSettingsBiomeLength.Default:
			break;
		}
		_didCalculateBottomDepth = true;
		_bottomDepth = depth;
		return depth;
	}

	private float CalculateTotalGenerationDepth(float multiplier)
	{
		if (_currentBiomeGenerationConfig.IsValid())
		{
			float depth = 0f;
			BiomeDepthMapping[] biomeConfigDepths = _currentBiomeGenerationConfig.BiomeConfigDepths;
			foreach (BiomeDepthMapping biomeDepthMapping in biomeConfigDepths)
			{
				depth = ((!biomeDepthMapping.ScaleWithCustomGame) ? (depth + (float)biomeDepthMapping.Depth) : (depth + (float)biomeDepthMapping.Depth * multiplier));
			}
			return depth + _currentBiomeGenerationConfig.DepthOffset;
		}
		return 1f;
	}

	private int ConvertDepthWithCustomGame(int depth)
	{
		return CustomGameManager.GetGameSettings(CustomGameSettings.BiomeLength, CustomGameSettingsBiomeLength.Default) switch
		{
			CustomGameSettingsBiomeLength.Infinite => depth, 
			CustomGameSettingsBiomeLength.VeryShort => (int)((float)depth * CustomGameManager.BiomeLengthMultiplierVeryShort), 
			CustomGameSettingsBiomeLength.Short => (int)((float)depth * CustomGameManager.BiomeLengthMultiplierShort), 
			CustomGameSettingsBiomeLength.Long => (int)((float)depth * CustomGameManager.BiomeLengthMultiplierLong), 
			CustomGameSettingsBiomeLength.VeryLong => (int)((float)depth * CustomGameManager.BiomeLengthMultiplierVeryLong), 
			_ => depth, 
		};
	}

	public void OnExitTree()
	{
		Job.Cancel(ref _finalizeSceneLoadJob);
	}

	private void InitWorld()
	{
		Node3D root = GetEntity<Node3D>();
		if (InstancedObjectManager.Instance.IsValid())
		{
			InstancedObjectManager.Instance.DespawnAll();
		}
		VoxelField?.Destroy();
		VoxelField = new VoxelField3D(ChunkSize);
		VoxelField.WorldOffset = root.GlobalPosition;
		VoxelField3D voxelField = VoxelField;
		voxelField.CreateChunk = (Func<Vector3, Vector3I, VoxelChunk3DComponent>)Delegate.Combine(voxelField.CreateChunk, (Func<Vector3, Vector3I, VoxelChunk3DComponent>)((Vector3 worldPos, Vector3I id) => CreateChunk(Material, ChunkSize, worldPos, id)));
		MaterialConfig[] materials = Materials;
		foreach (MaterialConfig materialConfig in materials)
		{
			if (!materialConfig.CanBeReplacedWithOtherMaterial)
			{
				VoxelField.MaterialsThatCannotBeReplaced[materialConfig.MaterialId] = true;
			}
		}
		int depth = 0;
		BiomeDepthMapping[] biomeConfigDepths = _currentBiomeGenerationConfig.BiomeConfigDepths;
		DepthEntry[] depthCache = new DepthEntry[biomeConfigDepths.Length];
		int depthIndex = 0;
		BiomeDepthMapping[] array = biomeConfigDepths;
		foreach (BiomeDepthMapping biome in array)
		{
			NoiseNodeResource_Master masterNoiseNode = biome.Biome.NoiseGraph.GetMasterNode();
			masterNoiseNode.CacheNodesWithSeed(biome.Biome.NoiseGraph, WorldSeed);
			biome.Biome.CachedNode = masterNoiseNode;
			int modifiedDepth = (biome.ModifiedDepth = (biome.ScaleWithCustomGame ? ConvertDepthWithCustomGame(biome.Depth) : biome.Depth));
			biome.MinWorldDepth = depth;
			biome.MaxWorldDepth = depth + modifiedDepth - 1;
			depth += modifiedDepth;
			depthCache[depthIndex++] = new DepthEntry
			{
				Mapping = biome,
				ModifiedDepth = modifiedDepth
			};
			int seedCounter = WorldSeed;
			ProceduralGenerator[] generators = biome.Biome.Generators;
			BiomeGeneratorEntry[] cachedGenerators = new BiomeGeneratorEntry[generators.Length];
			for (int i = 0; i < generators.Length; i++)
			{
				ProceduralGenerator proceduralGenerator = generators[i];
				int seed = seedCounter++;
				if (proceduralGenerator.UseOverrideSeed)
				{
					seed = WorldSeed + proceduralGenerator.OverrideSeed;
				}
				proceduralGenerator.Setup(VoxelField, biome, seed);
				cachedGenerators[i] = new BiomeGeneratorEntry
				{
					Generator = proceduralGenerator,
					RunForUninitializedChunks = proceduralGenerator.RunForUninitializedChunks,
					RunForEntitySpawn = proceduralGenerator.RunForEntitySpawn
				};
			}
			biome.Biome.CachedGenerators = cachedGenerators;
		}
		_depthCache = depthCache;
	}

	[DebugAction("Procedural")]
	private void RunProceduralRecordTest()
	{
		RecordProceduralSpawns = true;
		int SpawnRange = 50;
		int startY = -310;
		for (int i = 0; i < 10; i++)
		{
			RecordedSpawns.Clear();
			_worldSeed.Value = GD.RandRange(-10000, 10000);
			for (int x = -SpawnRange; x <= SpawnRange; x++)
			{
				for (int y = -SpawnRange * 2; y < 0; y++)
				{
					for (int z = -SpawnRange; z < SpawnRange; z++)
					{
						InitVoxels(new Vector3I(x, y + startY, z), ChunkSpawnType.Spawn);
					}
				}
			}
			DumpRecordedSpawns();
		}
	}

	public void RecordSpawn(PackedScene scene, Vector3I pos)
	{
		if (RecordedSpawns.TryGetValue(scene, out var list))
		{
			list.Add(pos.Y);
			RecordedSpawns.AddOrUpdate(scene, (PackedScene packedScene) => list, delegate(PackedScene key, List<int> oldValue)
			{
				oldValue.Add(pos.Y);
				return oldValue;
			});
		}
		else
		{
			RecordedSpawns.AddOrUpdate(scene, (PackedScene packedScene) => new List<int> { pos.Y }, delegate(PackedScene key, List<int> oldValue)
			{
				oldValue.Add(pos.Y);
				return oldValue;
			});
		}
	}

	private void DumpRecordedSpawns()
	{
		foreach (KeyValuePair<PackedScene, List<int>> recordedSpawn in RecordedSpawns)
		{
			_ = recordedSpawn;
		}
	}

	public VoxelData InitVoxels(Vector3I pos, ChunkSpawnType type)
	{
		BiomeDepthMapping biomeMapping = GetBiomeMappingForDepthIndex(GetIndexForDepthPosition(pos));
		(float, float) value3D = biomeMapping.Biome.CachedNode.GetValue3D(biomeMapping.Biome.NoiseGraph, pos.X, pos.Y, pos.Z, biomeMapping.MinWorldDepth);
		float n = value3D.Item1;
		byte materialId = (byte)value3D.Item2;
		BiomeGeneratorEntry[] cachedGenerators = biomeMapping.Biome.CachedGenerators;
		VoxelData result;
		if (cachedGenerators != null)
		{
			foreach (BiomeGeneratorEntry entry in cachedGenerators)
			{
				if (type switch
				{
					ChunkSpawnType.Unloaded => entry.RunForUninitializedChunks, 
					ChunkSpawnType.EntitiesOnly => entry.RunForEntitySpawn, 
					_ => type == ChunkSpawnType.Spawn, 
				})
				{
					entry.Generator.Generate(VoxelField, type, biomeMapping, pos, ref n, ref materialId);
				}
			}
			result = new VoxelData();
			result.density = n;
			result.materialId = ConvertMaterial(materialId);
			return result;
		}
		ProceduralGenerator[] generators = biomeMapping.Biome.Generators;
		foreach (ProceduralGenerator proceduralGenerator in generators)
		{
			bool run = type == ChunkSpawnType.Spawn;
			if (type == ChunkSpawnType.Unloaded)
			{
				run = proceduralGenerator.RunForUninitializedChunks;
			}
			if (type == ChunkSpawnType.EntitiesOnly)
			{
				run = proceduralGenerator.RunForEntitySpawn;
			}
			if (run)
			{
				proceduralGenerator.Generate(VoxelField, type, biomeMapping, pos, ref n, ref materialId);
			}
		}
		result = new VoxelData();
		result.density = n;
		result.materialId = CustomGameManager.ConvertMaterial(materialId);
		return result;
	}

	public void InitVoxels_EntitiesOnly(Vector3I pos, VoxelData voxelData)
	{
		BiomeDepthMapping biomeMapping = GetBiomeMappingForDepthIndex(GetIndexForDepthPosition(pos));
		BiomeGeneratorEntry[] cachedGenerators = biomeMapping.Biome.CachedGenerators;
		if (cachedGenerators != null)
		{
			foreach (BiomeGeneratorEntry entry in cachedGenerators)
			{
				if (entry.RunForEntitySpawn)
				{
					entry.Generator.Generate(VoxelField, ChunkSpawnType.EntitiesOnly, biomeMapping, pos, ref voxelData.density, ref voxelData.materialId);
				}
			}
			return;
		}
		ProceduralGenerator[] generators = biomeMapping.Biome.Generators;
		foreach (ProceduralGenerator proceduralGenerator in generators)
		{
			if (proceduralGenerator.RunForEntitySpawn)
			{
				proceduralGenerator.Generate(VoxelField, ChunkSpawnType.EntitiesOnly, biomeMapping, pos, ref voxelData.density, ref voxelData.materialId);
			}
		}
	}

	private BiomeConfig GetBiomeForPosition(Vector3I pos)
	{
		int yPos = 0;
		BiomeDepthMapping[] biomeConfigDepths = _currentBiomeGenerationConfig.BiomeConfigDepths;
		foreach (BiomeDepthMapping entry in biomeConfigDepths)
		{
			if (pos.Y > yPos - entry.ModifiedDepth)
			{
				return entry.Biome;
			}
			yPos -= entry.ModifiedDepth;
		}
		return _defaultBiomeConfig;
	}

	public BiomeDepthMapping[] GetBiomeDepths()
	{
		return _currentBiomeGenerationConfig?.BiomeConfigDepths;
	}

	public int GetIndexForDepthPosition(Vector3I pos)
	{
		if (_currentBiomeGenerationConfig == null)
		{
			return 0;
		}
		DepthEntry[] cache = _depthCache;
		if (cache != null)
		{
			int y = 0;
			for (int i = 0; i < cache.Length; i++)
			{
				int modifiedDepth = cache[i].ModifiedDepth;
				if (pos.Y > y - modifiedDepth)
				{
					return i;
				}
				y -= modifiedDepth;
			}
			return 0;
		}
		BiomeDepthMapping[] depths = _currentBiomeGenerationConfig.BiomeConfigDepths;
		if (depths == null || depths.Length == 0)
		{
			return 0;
		}
		int yPos = 0;
		for (int j = 0; j < depths.Length; j++)
		{
			BiomeDepthMapping entry = depths[j];
			if (entry.IsValid())
			{
				if (pos.Y > yPos - entry.ModifiedDepth)
				{
					return j;
				}
				yPos -= entry.ModifiedDepth;
			}
		}
		return 0;
	}

	public BiomeDepthMapping GetBiomeMappingForFirstBiomeConfig(BiomeConfig biomeConfig)
	{
		BiomeDepthMapping[] depths = _currentBiomeGenerationConfig.BiomeConfigDepths;
		for (int i = 0; i < depths.Length; i++)
		{
			if (depths[i].Biome == biomeConfig)
			{
				return depths[i];
			}
		}
		return null;
	}

	public int GetIndexForBiomeMapping(BiomeDepthMapping biome)
	{
		BiomeDepthMapping[] depths = _currentBiomeGenerationConfig.BiomeConfigDepths;
		for (int i = 0; i < depths.Length; i++)
		{
			if (depths[i] == biome)
			{
				return i;
			}
		}
		return -1;
	}

	public BiomeDepthMapping GetBiomeMappingForDepthIndex(int index)
	{
		DepthEntry[] cache = _depthCache;
		if (cache != null)
		{
			if (index < 0)
			{
				return _defaultDepthMappingLow;
			}
			if (index >= cache.Length)
			{
				return _defaultDepthMappingHigh;
			}
			if (_biomeLength == CustomGameSettingsBiomeLength.Infinite)
			{
				return _defaultDepthMappingLow;
			}
			return cache[index].Mapping;
		}
		if (!_currentBiomeGenerationConfig.IsValid() || index < 0)
		{
			return _defaultDepthMappingLow;
		}
		BiomeDepthMapping[] depths = _currentBiomeGenerationConfig.BiomeConfigDepths;
		if (index >= depths.Length)
		{
			return _defaultDepthMappingHigh;
		}
		if (_biomeLength == CustomGameSettingsBiomeLength.Infinite)
		{
			return _defaultDepthMappingLow;
		}
		return depths[index];
	}

	public int GetTotalDepth(BiomeDepthMapping depthMapping)
	{
		int depth = 0;
		BiomeDepthMapping[] biomeConfigDepths = _currentBiomeGenerationConfig.BiomeConfigDepths;
		foreach (BiomeDepthMapping entry in biomeConfigDepths)
		{
			if (entry == depthMapping)
			{
				return depth;
			}
			depth += entry.ModifiedDepth;
		}
		return depth;
	}

	public void SpawnProceduralEntity(Vector3 pos, bool networked, PackedScene scene, Vector3 rotation, InstancedObjectConfig instancedConfig, Action<Node3D> onSpawned = null)
	{
		if (!pos.IsFinite())
		{
			Log.Error($"Invalid spawn position:\n{pos}", null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\components\\ProceduralCaveComponent.cs", 651);
			onSpawned?.Invoke(null);
			return;
		}
		Vector3I posI = pos.RoundToVector3I();
		Pcg32 random = new Pcg32(GetPositionSeed(posI));
		ulong entityId = GetPositionSeed(posI);
		if (IsObjectMarkedAsDead(entityId))
		{
			onSpawned?.Invoke(null);
			return;
		}
		if (instancedConfig.IsValid())
		{
			if (!_objectsAlive.Add(entityId))
			{
				onSpawned?.Invoke(null);
				return;
			}
			BudgetWorker.Instance.Enqueue(delegate
			{
				if (InstancedObjectManager.Instance.IsValid() && this.IsValid())
				{
					if (IsObjectMarkedAsDead(entityId))
					{
						MarkObjectAsDespawned(entityId);
					}
					else
					{
						Vector3 vector = VoxelField.WorldOffset + pos;
						if (VoxelField.Chunks.TryGetValue(VoxelField.GetChunkIdFromWorldPosition(vector), out var value) && !value.IsRendering)
						{
							MarkObjectAsDespawned(entityId);
						}
						else
						{
							long start = ProcgenProfiler.Begin();
							Vector3 euler = new Vector3(Mathf.DegToRad(rotation.X), Mathf.DegToRad(rotation.Y), Mathf.DegToRad(rotation.Z));
							Transform3D xform = new Transform3D(Basis.FromEuler(euler, EulerOrder.Yxz), vector);
							InstancedObjectManager.Instance.AddInstance(instancedConfig, xform, entityId);
							ProcgenProfiler.End(ProcgenProfiler.Stage.InstanceAdd, start);
						}
					}
				}
			});
			return;
		}
		Action<Node3D, IEntity, bool> setupSpawnedNode = delegate(Node3D n, IEntity e, bool isPooled)
		{
			n.GlobalPosition = VoxelField.WorldOffset + pos;
			n.GlobalRotationDegrees = rotation;
			e.ChunkEntityComponent.SetChunkId(VoxelField.GetChunkIdFromWorldPosition(n.GlobalPosition));
			e.ChunkEntityComponent.SetEntityId(entityId);
			e.ChunkEntityComponent.IsPooled = isPooled;
		};
		if (networked)
		{
			if (!LevelManager.Instance.NetworkComponent.HasAuthority())
			{
				onSpawned?.Invoke(null);
				return;
			}
			if (!_objectsAlive.Add(entityId))
			{
				onSpawned?.Invoke(null);
				return;
			}
			int networkPrefabIndex = Network.PrefabManager.GetPrefabIndex(scene);
			BudgetWorker.Instance.Enqueue(delegate
			{
				NetworkPrefabInstantiateResult instantiateResult = Network.PrefabManager.InstantiateNetworkPrefab((byte)networkPrefabIndex);
				Node pending = instantiateResult.SpawnedNode;
				if (pending != null)
				{
					_pendingSpawns.Add(pending);
				}
				BudgetWorker.Instance.Enqueue(delegate
				{
					if (pending != null)
					{
						_pendingSpawns.Remove(pending);
					}
					if (Network.LobbyManager == null || Network.LobbyManager.LocalLobbyMember == null)
					{
						FreePendingSpawn(pending);
					}
					else
					{
						NetworkId networkId = Network.ComponentManager.GenerateNetworkId();
						if (!networkId.IsValid())
						{
							FreePendingSpawn(pending);
						}
						else
						{
							long start = ProcgenProfiler.Begin();
							byte index = Network.LobbyManager.LocalLobbyMember.Index;
							Node3D node3D = Network.ComponentManager.ConfigureNetworkPrefabAndAddToTree(networkPrefabIndex, networkId, index, instantiateResult).RootNode as Node3D;
							if (LifecycleHelper.ProfileEnabled)
							{
								LifecycleHelper.Record("Spawn.NetworkAddToTree", start);
							}
							long start2 = ProcgenProfiler.Begin();
							setupSpawnedNode(node3D, node3D as IEntity, arg3: false);
							onSpawned?.Invoke(node3D);
							if (LifecycleHelper.ProfileEnabled)
							{
								LifecycleHelper.Record("Spawn.SetupAndCallback", start2);
							}
							ProcgenProfiler.EndEntity(scene.ResourcePath, start);
						}
					}
				});
			});
			return;
		}
		BudgetWorker.Instance.Enqueue(delegate
		{
			Node3D node = (Node3D)scene.Instantiate(PackedScene.GenEditState.Disabled);
			IEntity entity = node as IEntity;
			_pendingSpawns.Add(node);
			if (entity.NetworkGroupComponent.IsValid())
			{
				entity.NetworkGroupComponent.Id = random.Next(0, 100000);
			}
			BudgetWorker.Instance.Enqueue(delegate
			{
				_pendingSpawns.Remove(node);
				if (LevelManager.GetActiveWorldRoot(out var worldRoot))
				{
					long start = ProcgenProfiler.Begin();
					worldRoot.AddChild(node, forceReadableName: false, InternalMode.Disabled);
					if (LifecycleHelper.ProfileEnabled)
					{
						LifecycleHelper.Record("Spawn.AddChild", start);
					}
					setupSpawnedNode(node, entity, arg3: false);
					onSpawned?.Invoke(node);
					ProcgenProfiler.EndEntity(scene.ResourcePath, start);
				}
				else if (node.IsValid())
				{
					node.QueueFree();
				}
			});
		});
	}

	public static ulong ReinterpretFloat(float f)
	{
		return Unsafe.As<float, uint>(ref f);
	}

	public static ulong GetPositionSeed(Vector3 pos, int seed)
	{
		return ((((((ulong)((0x14650FB0739D0383L ^ seed) * 1099511628211L) ^ ReinterpretFloat(pos.X)) * 1099511628211L) ^ ReinterpretFloat(pos.Y)) * 1099511628211L) ^ ReinterpretFloat(pos.Z)) * 1099511628211L;
	}

	public ulong GetPositionSeed(Vector3I pos)
	{
		return GetPositionSeed(pos, WorldSeed);
	}

	private static void FreePendingSpawn(Node node)
	{
		if (node.IsValid() && !node.IsInsideTree())
		{
			node.QueueFree();
		}
	}

	public void OnDestroy()
	{
		foreach (Node pendingSpawn in _pendingSpawns)
		{
			FreePendingSpawn(pendingSpawn);
		}
		_pendingSpawns.Clear();
		if (this.IsValid() && VoxelField != null)
		{
			if (InstancedObjectManager.Instance.IsValid())
			{
				InstancedObjectManager.Instance.DespawnAll();
			}
			VoxelField.Destroy();
		}
	}

	public override void _Process(double delta)
	{
		if (VoxelField == null)
		{
			return;
		}
		VoxelField.Update(delta);
		if (_hasSpawnedStartCave)
		{
			return;
		}
		_hasSpawnedStartCave = true;
		if (SpawnStartCave)
		{
			ChunkPhysicsObjectComponent.GlobalChunksLoaded = false;
			VoxelField.EnsureChunkAtPositionLoaded(Vector3I.Zero, StartCaveRadius + 2, delegate
			{
				VoxelField.AddSphere(Vector3.Zero, StartCaveRadius + 2, MaterialStone);
				VoxelField.AddSphere(Vector3.Zero, StartCaveRadius, MaterialStone, cut: true);
				VoxelField.AddBox(new Vector3(0f, -2f, 0f), new Vector3(StartCaveRadius, 1f, StartCaveRadius), MaterialStone);
				VoxelField.AddSphere(new Vector3(0f, StartCaveRadius, 0f), 1.5f, null, cut: true);
				VoxelField.ClearInstancedMeshesAtPosition(Vector3.Zero, StartCaveRadius + 2);
				VoxelField.EnsureChunkAreNotDirty(Vector3I.Zero, StartCaveRadius + 2, delegate
				{
					FinalizeSceneLoad();
					ChunkPhysicsObjectComponent.GlobalChunksLoaded = true;
				});
			});
			return;
		}
		WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				FinalizeSceneLoad();
			}
		}, 1.0);
	}

	private void FinalizeSceneLoad()
	{
		Job.Cancel(ref _finalizeSceneLoadJob);
		double passedTime = 0.0;
		_finalizeSceneLoadJob = Job.Create(delegate(JobHandle _, double delta)
		{
			passedTime += delta;
			byte currentLevelIndex = LevelManager.Instance.CurrentLevelIndex;
			if (LevelManager.Instance.HasEveryPlayerLoadedLevelWithIndex(currentLevelIndex) || passedTime > FinalizeSceneLoadTimeout)
			{
				LoadingScreenManager.Instance.HideLoadingScreen(animated: true);
				Job.Complete(ref _finalizeSceneLoadJob);
				if (!WorldEntity.Instance.IsHub)
				{
					LiveSplitManager.Instance.StartTimer();
					GameModeManager.Instance.OnGameModeStart();
				}
			}
		});
	}

	public MaterialConfig GetMaterialForId(int materialId)
	{
		if (materialId < 0)
		{
			return null;
		}
		MaterialConfig[] materials = Materials;
		foreach (MaterialConfig mat in materials)
		{
			if (mat.MaterialId == materialId)
			{
				return mat;
			}
		}
		return MaterialStone;
	}

	public void MarkObjectAsDead(ulong id)
	{
		_objectsMarkedAsDead.Add(id);
	}

	public bool IsObjectMarkedAsDead(ulong id)
	{
		return _objectsMarkedAsDead.Contains(id);
	}

	public void MarkObjectAsDespawned(ulong id)
	{
		_objectsAlive.Remove(id);
	}

	[DebugAction("Procedural")]
	public void DrawVoxelDensities()
	{
	}

	[DebugAction("Update Material Every Second")]
	public void SetUpdateMaterialEverySecond()
	{
		_updateMaterialEverySecond = true;
	}

	private static bool UseLiteCaveShader()
	{
		GodotRenderer renderer = GodotHelper.GetRenderer();
		if (renderer == GodotRenderer.Mobile || renderer == GodotRenderer.Compatibility)
		{
			return GraphicsProfile.GetBool("cave_lite", defaultValue: true);
		}
		return false;
	}

	public void UpdateProceduralMaterial()
	{
		bool useSRGB = GodotHelper.GetRenderer() == GodotRenderer.Compatibility;
		try
		{
			List<MaterialConfig> list = new List<MaterialConfig>(Materials);
			list.Sort((MaterialConfig a, MaterialConfig b) => a.MaterialId - b.MaterialId);
			Image metaTextureImg = Image.CreateEmpty(256, 256, useMipmaps: false, Image.Format.Rgbaf);
			Array<Image> albedoImages = new Array<Image>();
			Array<Image> albedoWallImages = new Array<Image>();
			Array<Image> emissionImages = new Array<Image>();
			Array<Image> normalImages = new Array<Image>();
			Array<Image> roughnessImages = new Array<Image>();
			foreach (MaterialConfig materialConfig in list)
			{
				albedoImages.Add(materialConfig.AlbedoTexture.GetImage());
				albedoWallImages.Add(materialConfig.AlbedoWallTexture.GetImage());
				emissionImages.Add(materialConfig.EmissionTexture.GetImage());
				normalImages.Add(materialConfig.NormalTexture.GetImage());
				roughnessImages.Add(materialConfig.RoughnessTexture.GetImage());
				metaTextureImg.SetPixel(0, materialConfig.MaterialId, useSRGB ? materialConfig.AlbedoColor : materialConfig.AlbedoColor.SrgbToLinear());
				metaTextureImg.SetPixel(1, materialConfig.MaterialId, useSRGB ? materialConfig.EmissionColor : materialConfig.EmissionColor.SrgbToLinear());
				metaTextureImg.SetPixel(2, materialConfig.MaterialId, useSRGB ? materialConfig.BacklightColor : materialConfig.BacklightColor.SrgbToLinear());
				metaTextureImg.SetPixel(3, materialConfig.MaterialId, new Color(materialConfig.AlbedoScale, materialConfig.EmissionScale, materialConfig.NormalDepth, materialConfig.NormalScale));
				metaTextureImg.SetPixel(4, materialConfig.MaterialId, new Color(materialConfig.RoughnessScale, 0f, 0f));
				metaTextureImg.SetPixel(5, materialConfig.MaterialId, new Color(materialConfig.NoiseScale.X, materialConfig.NoiseScale.Y, materialConfig.NoiseScale.Z, materialConfig.NoiseScale.W));
				metaTextureImg.SetPixel(6, materialConfig.MaterialId, materialConfig.NoiseColor);
			}
			ShaderMaterial shaderMaterial = (ShaderMaterial)Material.Duplicate();
			shaderMaterial.SetShaderParameter(AlbedoParamName, CreateTexture2DArray(albedoImages));
			shaderMaterial.SetShaderParameter(AlbedoWallParamName, CreateTexture2DArray(albedoWallImages));
			shaderMaterial.SetShaderParameter(EmissionMapParamName, CreateTexture2DArray(emissionImages));
			shaderMaterial.SetShaderParameter(NormalMapParamName, CreateTexture2DArray(normalImages));
			shaderMaterial.SetShaderParameter(RoughnessParamName, CreateTexture2DArray(roughnessImages));
			ImageTexture metaTexture = ImageTexture.CreateFromImage(metaTextureImg);
			shaderMaterial.SetShaderParameter(MetaParamName, metaTexture);
			Material = shaderMaterial;
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
	}

	private Texture2DArray CreateTexture2DArray(Array<Image> textures)
	{
		Texture2DArray texture2DArray = new Texture2DArray();
		texture2DArray.CreateFromImages(textures);
		return texture2DArray;
	}

	[DebugAction("Biome Teleport")]
	public void ToStart()
	{
		TeleportToDepth(0, 0);
	}

	[DebugAction("Biome Teleport")]
	public void ToBiome1End()
	{
		TeleportToDepth(490, 0);
	}

	[DebugAction("Biome Teleport")]
	public void ToBiome2()
	{
		TeleportToDepth(510, 0);
	}

	[DebugAction("Biome Teleport")]
	public void ToBiome2End()
	{
		TeleportToDepth(1100, 0);
	}

	[DebugAction("Biome Teleport")]
	public void ToBiome3()
	{
		TeleportToDepth(1113, 0);
	}

	[DebugAction("Biome Teleport")]
	public void ToBiome3End()
	{
		TeleportToDepth(1400, 0);
	}

	[DebugAction("Biome Teleport")]
	public void ToBiomeEnd()
	{
		TeleportToDepth(1420, 0);
	}

	[DebugAction("Biome Teleport")]
	public void Down100()
	{
		TeleportDown(100);
	}

	public void TeleportDown(int depth)
	{
		Player.LocalPlayer.GlobalPosition = new Vector3(0f, Player.LocalPlayer.GlobalPosition.Y - (float)depth, 0f);
	}

	public void TeleportToDepth(int depth, int targetX)
	{
		Player.LocalPlayer.GlobalPosition = new Vector3(targetX, -depth, 0f);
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
		return ComponentType.ProceduralCaveComponent;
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
