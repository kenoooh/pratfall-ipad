#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Collections.Generic;
using System.Threading;
using Godot;

[Tool]
[GlobalClass]
public partial class ShaderPreloader : Resource, IPreBuildCallback
{
	private const int FramesBetweenBatches = 2;

	private const string CompiledEventsFile = "user://shader_cache/qh_events.json";

	[Export(PropertyHint.None, "")]
	public string[] AllMaterialPaths;

	[Export(PropertyHint.None, "")]
	public SeasonalEventMaterials[] EventMaterials;

	[Export(PropertyHint.None, "")]
	public string[] AlwaysLoadedPathPrefixes;

	[Export(PropertyHint.None, "")]
	public Mesh CubeMesh;

	[Export(PropertyHint.None, "")]
	public bool WaitBetweenBatches = true;

	[Export(PropertyHint.None, "")]
	public int BatchSize = 50;

	private static int _totalPaths;

	private static int _pathsScanned;

	private static int _totalMaterials;

	private static int _materialsCompiled;

	private Thread _thread;

	private static readonly List<Resource> PreloadedResources = new List<Resource>();

	public static void ReleasePreloadedResources()
	{
		lock (PreloadedResources)
		{
			PreloadedResources.Clear();
		}
	}

	public override void _Notification(int what)
	{
		base._Notification(what);
		if ((long)what == 1)
		{
			_thread?.Join();
		}
	}

	public static bool NeedsPrecompile()
	{
		if (!ShaderCache.NeedsPrecompile())
		{
			return GetUncompiledActiveEvents().Count > 0;
		}
		return true;
	}

	public static void PreloadMaterials(Node parent, Action onComplete)
	{
		if (GodotHelper.GetRenderer() == GodotRenderer.Compatibility)
		{
			bool fullPrecompile = ShaderCache.NeedsPrecompile();
			List<SeasonalEvent> uncompiledEvents = GetUncompiledActiveEvents();
			if (!fullPrecompile && uncompiledEvents.Count == 0)
			{
				onComplete?.Invoke();
				return;
			}
			ShaderPreloader preloader = GD.Load<ShaderPreloader>("res://data/shader_preloader.tres");
			if (preloader.IsValid())
			{
				List<SeasonalEvent> events = (fullPrecompile ? GetActiveEvents() : uncompiledEvents);
				List<string> paths = preloader.GetMaterialPaths(fullPrecompile, events);
				preloader.DoPreloadMaterials(parent, paths, delegate
				{
					MarkEventsCompiled(fullPrecompile, events);
					onComplete?.Invoke();
				});
			}
			else
			{
				onComplete?.Invoke();
			}
		}
		else
		{
			onComplete?.Invoke();
		}
	}

	private List<string> GetMaterialPaths(bool includeAll, List<SeasonalEvent> events)
	{
		List<string> paths = new List<string>(1024);
		if (includeAll && AllMaterialPaths != null)
		{
			paths.AddRange(AllMaterialPaths);
		}
		if (EventMaterials != null)
		{
			SeasonalEventMaterials[] eventMaterials = EventMaterials;
			foreach (SeasonalEventMaterials eventMaterials2 in eventMaterials)
			{
				if (eventMaterials2.IsValid() && eventMaterials2.MaterialPaths != null && events.Contains(eventMaterials2.Event))
				{
					paths.AddRange(eventMaterials2.MaterialPaths);
				}
			}
		}
		return paths;
	}

	private void DoPreloadMaterials(Node parent, List<string> paths, Action onComplete)
	{
		_thread = new Thread(DoPreloadMaterialsInThread)
		{
			Priority = ThreadPriority.Lowest,
			IsBackground = true
		};
		(Node, List<string>, Action) obj = (parent, paths, onComplete);
		_thread.Start(obj);
	}

	private void DoPreloadMaterialsInThread(object obj)
	{
		(Node, List<string>, Action) tuple = ((Node, List<string>, Action))obj;
		Node parent = tuple.Item1;
		List<string> paths = tuple.Item2;
		Action onComplete = tuple.Item3;
		HashSet<Material> materials = new HashSet<Material>(4096);
		List<Node> nodesToFree = new List<Node>(4096);
		try
		{
			_totalPaths = paths.Count;
			_pathsScanned = 0;
			_totalMaterials = 0;
			_materialsCompiled = 0;
			foreach (string path in paths)
			{
				Resource resource = GD.Load(path);
				if (resource.IsValid())
				{
					lock (PreloadedResources)
					{
						PreloadedResources.Add(resource);
					}
					IterateResourceForMaterials(path, resource, delegate(string p, Material m)
					{
						materials.Add(m);
					}, nodesToFree);
				}
				Interlocked.Increment(ref _pathsScanned);
			}
			_totalMaterials = materials.Count;
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
			MainThreadDispatcher.Instance.Enqueue(delegate
			{
				foreach (Node current in nodesToFree)
				{
					if (current.IsValid())
					{
						current.Free();
					}
				}
				onComplete?.Invoke();
			});
			return;
		}
		MainThreadDispatcher.Instance.Enqueue(delegate
		{
			QueueCompileTasks(parent, onComplete, materials, nodesToFree);
		});
	}

	private void QueueCompileTasks(Node parent, Action onComplete, HashSet<Material> materials, List<Node> nodesToFree)
	{
		FrameBudgetTaskRunner.AssetLoader.Add(delegate
		{
			DirectionalLight3D directionalLight3D = new DirectionalLight3D
			{
				ShadowEnabled = true
			};
			parent.AddChild(directionalLight3D, forceReadableName: false, Node.InternalMode.Disabled);
			nodesToFree.Add(directionalLight3D);
			OmniLight3D omniLight3D = new OmniLight3D
			{
				ShadowEnabled = true
			};
			parent.AddChild(omniLight3D, forceReadableName: false, Node.InternalMode.Disabled);
			nodesToFree.Add(omniLight3D);
			SpotLight3D spotLight3D = new SpotLight3D
			{
				ShadowEnabled = true
			};
			parent.AddChild(spotLight3D, forceReadableName: false, Node.InternalMode.Disabled);
			nodesToFree.Add(spotLight3D);
		});
		int count = 0;
		foreach (Material m in materials)
		{
			Material mat = m;
			FrameBudgetTaskRunner.AssetLoader.Add(delegate
			{
				if (mat is ParticleProcessMaterial processMaterial)
				{
					GpuParticles3D gpuParticles3D = new GpuParticles3D
					{
						ProcessMaterial = processMaterial,
						Emitting = true,
						Amount = 10,
						Lifetime = 100.0,
						OneShot = false,
						Explosiveness = 1f
					};
					parent.AddChild(gpuParticles3D, forceReadableName: false, Node.InternalMode.Disabled);
					nodesToFree.Add(gpuParticles3D);
				}
				else
				{
					MeshInstance3D meshInstance3D = new MeshInstance3D
					{
						Mesh = CubeMesh
					};
					meshInstance3D.SetSurfaceOverrideMaterial(0, mat);
					parent.AddChild(meshInstance3D, forceReadableName: false, Node.InternalMode.Disabled);
					nodesToFree.Add(meshInstance3D);
				}
				Interlocked.Increment(ref _materialsCompiled);
			});
			count++;
			if (!WaitBetweenBatches || count % BatchSize != 0)
			{
				continue;
			}
			FrameBudgetTaskRunner.AssetLoader.Add(delegate
			{
				FrameBudgetTaskRunner.AssetLoader.RequestBreak();
				FrameBudgetTaskRunner.AssetLoader.StopUpdate();
				WaitFrameJob.Create(delegate
				{
					FrameBudgetTaskRunner.AssetLoader.StartUpdateJob();
				}, 2uL);
			});
		}
		FrameBudgetTaskRunner.AssetLoader.Add(delegate
		{
			WaitJob.Create(delegate
			{
				LifecycleHelper.BlockAllNotifications = true;
				foreach (Node current in nodesToFree)
				{
					if (current.IsValid())
					{
						current.Free();
					}
				}
				LifecycleHelper.BlockAllNotifications = false;
				ShaderCache.MarkCompiled();
				onComplete?.Invoke();
			}, 1.0);
		});
	}

	private void IterateResourceForMaterials(string path, Resource resource, Action<string, Material> onMaterial, List<Node> nodesToFree = null)
	{
		if (!resource.IsValid())
		{
			return;
		}
		if (resource is PackedScene packedScene)
		{
			Node instance = packedScene.Instantiate(PackedScene.GenEditState.Disabled);
			Helper.IterateChildrenRecursively(instance, (Node n) => true, delegate(Node n)
			{
				if (n is MeshInstance3D { Mesh: var mesh } meshInstance3D)
				{
					if (mesh.IsValid())
					{
						for (int i = 0; i < mesh.GetSurfaceCount(); i++)
						{
							onMaterial(path, mesh.SurfaceGetMaterial(i));
							onMaterial(path, meshInstance3D.GetSurfaceOverrideMaterial(i));
						}
					}
					onMaterial(path, meshInstance3D.MaterialOverlay);
					onMaterial(path, meshInstance3D.MaterialOverride);
				}
				if (n is GpuParticles3D gpuParticles3D)
				{
					for (int j = 0; j < gpuParticles3D.GetDrawPasses(); j++)
					{
						Mesh drawPassMesh = gpuParticles3D.GetDrawPassMesh(j);
						if (drawPassMesh.IsValid())
						{
							onMaterial(path, drawPassMesh.SurfaceGetMaterial(0));
						}
					}
					onMaterial(path, gpuParticles3D.ProcessMaterial);
					onMaterial(path, gpuParticles3D.MaterialOverlay);
					onMaterial(path, gpuParticles3D.MaterialOverride);
				}
			});
			if (nodesToFree == null)
			{
				instance.QueueFree();
			}
			else
			{
				nodesToFree.Add(instance);
			}
		}
		else if (resource is Material mat)
		{
			onMaterial(path, mat);
		}
	}

	private static List<SeasonalEvent> GetActiveEvents()
	{
		List<SeasonalEvent> events = new List<SeasonalEvent>();
		for (int i = 0; i < SeasonalEvents.EventCount; i++)
		{
			SeasonalEvent seasonalEvent = (SeasonalEvent)i;
			if (SeasonalEvents.IsActive(seasonalEvent))
			{
				events.Add(seasonalEvent);
			}
		}
		return events;
	}

	private static List<SeasonalEvent> GetUncompiledActiveEvents()
	{
		List<SeasonalEvent> events = new List<SeasonalEvent>();
		if (GodotHelper.GetRenderer() != GodotRenderer.Compatibility)
		{
			return events;
		}
		HashSet<string> compiled = LoadCompiledEvents();
		foreach (SeasonalEvent seasonalEvent in GetActiveEvents())
		{
			if (!compiled.Contains(seasonalEvent.ToString()))
			{
				events.Add(seasonalEvent);
			}
		}
		return events;
	}

	private static HashSet<string> LoadCompiledEvents()
	{
		HashSet<string> compiled = new HashSet<string>();
		if (!FileAccess.FileExists("user://shader_cache/qh_events.json"))
		{
			return compiled;
		}
		using FileAccess file = FileAccess.Open("user://shader_cache/qh_events.json", FileAccess.ModeFlags.Read);
		if (file == null)
		{
			return compiled;
		}
		Variant json = Json.ParseString(file.GetAsText());
		if (json.VariantType != Variant.Type.Array)
		{
			return compiled;
		}
		foreach (Variant item in json.AsGodotArray())
		{
			compiled.Add(item.AsString());
		}
		return compiled;
	}

	private static void MarkEventsCompiled(bool fullPrecompile, List<SeasonalEvent> events)
	{
		HashSet<string> compiled = (fullPrecompile ? new HashSet<string>() : LoadCompiledEvents());
		foreach (SeasonalEvent @event in events)
		{
			compiled.Add(@event.ToString());
		}
		string[] names = new string[compiled.Count];
		compiled.CopyTo(names);
		using FileAccess file = FileAccess.Open("user://shader_cache/qh_events.json", FileAccess.ModeFlags.Write);
		file?.StoreString(Json.Stringify(names));
	}

	public static float GetProgress()
	{
		int total = Volatile.Read(in _totalPaths);
		if (total == 0)
		{
			return 0f;
		}
		int num = Volatile.Read(in _pathsScanned);
		int totalMats = Volatile.Read(in _totalMaterials);
		int compiled = Volatile.Read(in _materialsCompiled);
		float num2 = (float)num / (float)total * 0.3f;
		float compileProgress = ((totalMats > 0) ? ((float)compiled / (float)totalMats * 0.7f) : 0f);
		return num2 + compileProgress;
	}
}
