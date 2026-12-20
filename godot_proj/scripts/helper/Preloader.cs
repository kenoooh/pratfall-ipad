#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;

[GlobalClass]
public partial class Preloader : Node
{
	public static Preloader Instance;

	private static readonly List<Resource> PreloadedGameResources = new List<Resource>();

	private static readonly List<Resource> PrespawnedPrefabs = new List<Resource>();

	[Export(PropertyHint.None, "")]
	public bool AutoPrespawn = true;

	[Export(PropertyHint.None, "")]
	public ulong QueueFreeFrameDelay = 3uL;

	[ExportGroup("Prefabs", "")]
	[Export(PropertyHint.None, "")]
	public PackedScene[] Prefabs;

	[Export(PropertyHint.File, "*.tscn,*.glb")]
	public string[] MobilePrefabPaths;

	[Export(PropertyHint.File, "*.tscn")]
	public string[] RenderCopyPaths;

	[Export(PropertyHint.None, "")]
	public Node3D PrefabParent;

	[ExportGroup("Audio", "")]
	[Export(PropertyHint.File, "*.tres")]
	public string AudioStreamsConfigPath;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer AudioPlayer;

	private static Material _outlineMaterial;

	private static bool _outlineAsOverlay;

	public bool IsPreloadTriggered { get; private set; }

	public bool IsPreloadCompleted { get; private set; }

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
		if (SkipPreload())
		{
			Network.PrefabManager.EnsureDataIsLoaded();
			IsPreloadTriggered = true;
			IsPreloadCompleted = true;
		}
		else if (AutoPrespawn)
		{
			Execute();
		}
	}

	public void Execute(Action onComplete = null)
	{
		if (IsPreloadTriggered)
		{
			onComplete?.Invoke();
			return;
		}
		IsPreloadTriggered = true;
		try
		{
			Log.Always($"Start preloading at frame: {Engine.GetFramesDrawn()}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\helper\\Preloader.cs", 83);
			GcManager.Instance.RequestCollectBlock(this, 1, 30000uL);
			Network.PrefabManager.LoadData(delegate
			{
				FrameBudgetTaskRunner.AssetLoader.Add(GameplayTags.PreloadAll);
				Network.PrefabManager.PreloadData(prespawnPrefabs: true, delegate
				{
					PrespawnAllPrefabs(delegate
					{
						PreloadAllAudioClips(delegate
						{
							PreloadGameResources(delegate
							{
								IsPreloadCompleted = true;
								GcManager.Instance.ReleaseCollectBlock(this);
								QueueFreeAfterFrames();
								Log.Always($"End preloading at frame: {Engine.GetFramesDrawn()}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\helper\\Preloader.cs", 114);
								onComplete?.Invoke();
							});
						});
					});
				});
			});
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
			IsPreloadCompleted = true;
			GcManager.Instance.ReleaseCollectBlock(this);
			onComplete?.Invoke();
		}
	}

	private void PrespawnAllPrefabs(Action onComplete)
	{
		if (Prefabs == null || Prefabs.Length == 0 || !PrefabParent.IsValid())
		{
			onComplete?.Invoke();
			return;
		}
		PackedScene[] prefabs = Prefabs;
		foreach (PackedScene prefab in prefabs)
		{
			if (prefab.IsValid())
			{
				PrespawnPrefab(() => prefab);
			}
		}
		bool num = Game.IsRunningOnMobile && MobilePrefabPaths != null && MobilePrefabPaths.Length != 0;
		bool hasRenderCopies = RenderCopyPaths != null && RenderCopyPaths.Length != 0;
		if (num | hasRenderCopies)
		{
			PrefabParent.AddChild(new DirectionalLight3D
			{
				ShadowEnabled = true,
				RotationDegrees = new Vector3(-50f, 30f, 0f)
			}, forceReadableName: false, InternalMode.Disabled);
			PrefabParent.AddChild(new OmniLight3D
			{
				OmniRange = 2000f
			}, forceReadableName: false, InternalMode.Disabled);
			MatchMainViewportRendering();
		}
		if (num)
		{
			string[] mobilePrefabPaths = MobilePrefabPaths;
			foreach (string path in mobilePrefabPaths)
			{
				PrespawnPrefab(() => GD.Load<PackedScene>(path));
			}
		}
		if (hasRenderCopies)
		{
			string[] mobilePrefabPaths = RenderCopyPaths;
			foreach (string path2 in mobilePrefabPaths)
			{
				PrespawnRenderCopies(path2);
			}
		}
		FrameBudgetTaskRunner.AssetLoader.Add(delegate
		{
			onComplete?.Invoke();
		});
	}

	private void MatchMainViewportRendering()
	{
		if (PrefabParent.GetViewport() is SubViewport preloadViewport)
		{
			Window main = GetTree().Root;
			preloadViewport.Scaling3DMode = main.Scaling3DMode;
			preloadViewport.Scaling3DScale = main.Scaling3DScale;
			preloadViewport.Msaa3D = main.Msaa3D;
			preloadViewport.ScreenSpaceAA = main.ScreenSpaceAA;
			preloadViewport.UseTaa = main.UseTaa;
			preloadViewport.UseDebanding = main.UseDebanding;
			preloadViewport.UseHdr2D = main.UseHdr2D;
		}
	}

	private void PrespawnPrefab(Func<PackedScene> getPrefab)
	{
		FrameBudgetTaskRunner.AssetLoader.Add(delegate
		{
			LifecycleHelper.BlockAllNotifications = true;
			try
			{
				PackedScene packedScene = getPrefab();
				if (packedScene.IsValid())
				{
					if (Game.IsRunningOnMobile)
					{
						PrespawnedPrefabs.Add(packedScene);
					}
					Node node = packedScene.Instantiate(PackedScene.GenEditState.Disabled);
					if (node.IsValid())
					{
						PrefabParent.AddChild(node, forceReadableName: false, InternalMode.Disabled);
						StartParticleSystems(node);
					}
				}
			}
			catch (Exception exception)
			{
				CrashReporter.CaptureException(exception);
			}
			finally
			{
				LifecycleHelper.BlockAllNotifications = false;
			}
		});
	}

	private void PrespawnRenderCopies(string path)
	{
		FrameBudgetTaskRunner.AssetLoader.Add(delegate
		{
			LifecycleHelper.BlockAllNotifications = true;
			Node node = null;
			try
			{
				PackedScene packedScene = GD.Load<PackedScene>(path);
				if (packedScene.IsValid())
				{
					if (Game.IsRunningOnMobile)
					{
						PrespawnedPrefabs.Add(packedScene);
					}
					node = packedScene.Instantiate(PackedScene.GenEditState.Disabled);
					if (node.IsValid())
					{
						Node3D node3D = new Node3D
						{
							Name = node.Name
						};
						LoadOutlineMaterial();
						AddRenderCopies(node, node3D);
						PrefabParent.AddChild(node3D, forceReadableName: false, InternalMode.Disabled);
						StartParticleSystems(node3D);
					}
				}
			}
			catch (Exception exception)
			{
				CrashReporter.CaptureException(exception);
			}
			finally
			{
				if (node.IsValid())
				{
					node.Free();
				}
				LifecycleHelper.BlockAllNotifications = false;
			}
		});
	}

	private static MeshInstance3D CopyMesh(MeshInstance3D mesh, Material overlay)
	{
		MeshInstance3D copy = new MeshInstance3D
		{
			Mesh = mesh.Mesh,
			MaterialOverride = mesh.MaterialOverride,
			MaterialOverlay = overlay,
			CastShadow = mesh.CastShadow
		};
		for (int i = 0; i < mesh.GetSurfaceOverrideMaterialCount(); i++)
		{
			copy.SetSurfaceOverrideMaterial(i, mesh.GetSurfaceOverrideMaterial(i));
		}
		return copy;
	}

	private static void LoadOutlineMaterial()
	{
		if (_outlineMaterial == null)
		{
			_outlineAsOverlay = Game.Platform.IsSupportingStencilShaders();
			_outlineMaterial = (_outlineAsOverlay ? GD.Load<Material>("res://materials/interactable_outline_overlay.tres") : GD.Load<Material>("res://assets/materials/outline_material.tres"));
		}
	}

	private static void AddRenderCopies(Node source, Node3D parent)
	{
		source.FindChildrenRecursive(delegate(MeshInstance3D mesh)
		{
			if (mesh.Mesh.IsValid())
			{
				parent.AddChild(CopyMesh(mesh, mesh.MaterialOverlay), forceReadableName: false, InternalMode.Disabled);
				if (_outlineMaterial != null)
				{
					if (_outlineAsOverlay)
					{
						parent.AddChild(CopyMesh(mesh, _outlineMaterial), forceReadableName: false, InternalMode.Disabled);
					}
					else
					{
						parent.AddChild(new MeshInstance3D
						{
							Mesh = mesh.Mesh,
							MaterialOverride = _outlineMaterial
						}, forceReadableName: false, InternalMode.Disabled);
					}
				}
			}
		});
		source.FindChildrenRecursive(delegate(GpuParticles3D particles)
		{
			GpuParticles3D gpuParticles3D = new GpuParticles3D
			{
				ProcessMaterial = particles.ProcessMaterial,
				MaterialOverride = particles.MaterialOverride,
				DrawPasses = particles.DrawPasses,
				TransformAlign = particles.TransformAlign,
				CastShadow = particles.CastShadow
			};
			for (int i = 0; i < particles.DrawPasses; i++)
			{
				gpuParticles3D.SetDrawPassMesh(i, particles.GetDrawPassMesh(i));
			}
			parent.AddChild(gpuParticles3D, forceReadableName: false, InternalMode.Disabled);
		});
	}

	private void PreloadGameResources(Action onComplete)
	{
		if (!Game.Platform.UseThreadedResourceLoading())
		{
			onComplete?.Invoke();
			return;
		}
		Loader.Instance.Load("res://scenes/game.tscn", delegate(PackedScene scene)
		{
			if (scene.IsValid())
			{
				PreloadedGameResources.Add(scene);
			}
			Task.Run(delegate
			{
				try
				{
					PersistentIds.GetAllPersistendIds();
				}
				catch (Exception exception)
				{
					CrashReporter.CaptureException(exception);
				}
				MainThreadDispatcher.Instance.Enqueue(delegate
				{
					onComplete?.Invoke();
				});
			});
		}, null, useSubthreads: false, ResourceLoader.CacheMode.Reuse);
	}

	private void PreloadAllAudioClips(Action onComplete = null)
	{
		if (string.IsNullOrEmpty(AudioStreamsConfigPath) || !AudioPlayer.IsValid())
		{
			onComplete?.Invoke();
		}
		else if (Game.Platform.UseThreadedResourceLoading())
		{
			Loader.Instance.Load(AudioStreamsConfigPath, delegate(AudioStreamsPreloadConfig config)
			{
				PreloadAllAudioClips(config, onComplete);
			}, null, useSubthreads: false, ResourceLoader.CacheMode.Reuse);
		}
		else
		{
			PreloadAllAudioClips(GD.Load<AudioStreamsPreloadConfig>(AudioStreamsConfigPath), onComplete);
		}
	}

	private void PreloadAllAudioClips(AudioStreamsPreloadConfig config, Action onComplete)
	{
		if (!config.IsValid() || !AudioPlayer.IsValid())
		{
			onComplete?.Invoke();
		}
		else
		{
			config.PreloadAllAudioClips(AudioPlayer, onComplete);
		}
	}

	private void QueueFreeAfterFrames()
	{
		WaitFrameJob.Create(delegate
		{
			if (this.IsValid())
			{
				QueueFree();
			}
		}, QueueFreeFrameDelay);
	}

	private static void StartParticleSystems(Node root)
	{
		root.FindChildrenRecursive(delegate(GpuParticles3D particles)
		{
			if (particles.IsValid())
			{
				particles.Amount = 1;
				particles.OneShot = true;
				particles.Explosiveness = 1f;
				particles.Preprocess = 0.0;
				particles.Emitting = true;
				particles.IgnoreOcclusionCulling = true;
				particles.Restart();
			}
		});
	}

	private static bool SkipPreload()
	{
		if (GodotHelper.GetRenderer() == GodotRenderer.Compatibility)
		{
			return false;
		}
		RenderingDevice device = RenderingServer.GetRenderingDevice();
		if (device == null)
		{
			return true;
		}
		string vendorName = device.GetDeviceVendorName();
		if (!string.IsNullOrEmpty(vendorName) && vendorName.Contains("Intel", StringComparison.OrdinalIgnoreCase))
		{
			Log.Always("Skipping preload on Intel GPU", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\helper\\Preloader.cs", 450);
			return true;
		}
		return false;
	}
}
