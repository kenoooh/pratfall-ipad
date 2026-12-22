#define INCLUDE_LOGGING
using System;
using System.Collections.Generic;
using Godot;

public partial class SceneManager : Node
{
	public static SceneManager Instance;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public LoadingScreenManager LoadingScreenManager;

	[Export(PropertyHint.None, "")]
	public Node World;

	private readonly List<LoadedSceneData> _loadedScenes = new List<LoadedSceneData>();

	private string _currentLoadingScenePath;

	private SceneLoadSettings _currentLoadingSceneSettings;

	private Action<Action> _preSceneActivationCallback;

	private Action<bool, LoadedSceneData> _onLoadCompleteCallback;

	private int _loadTryCount;

	private int _instantiateTryCount;

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
		SetProcess(enable: false);
	}

	public override void _Process(double delta)
	{
		ResourceLoader.ThreadLoadStatus status = ResourceLoader.LoadThreadedGetStatus(_currentLoadingScenePath);
		if ((ulong)status <= 3uL)
		{
			switch ((int)status)
			{
			case 3:
				ScenePreloadCompleted();
				break;
			case 0:
			case 2:
				SetProcess(enable: false);
				GcManager.Instance.ReleaseCollectBlock(this);
				_currentLoadingScenePath = null;
				_preSceneActivationCallback = null;
				_onLoadCompleteCallback?.Invoke(arg1: false, null);
				_onLoadCompleteCallback = null;
				break;
			case 1:
				break;
			}
		}
	}

	public void CancelSceneLoad()
	{
		if (_currentLoadingScenePath != null)
		{
			_currentLoadingScenePath = null;
			_preSceneActivationCallback = null;
			_onLoadCompleteCallback = null;
			_loadTryCount = 0;
			GcManager.Instance.ReleaseCollectBlock(this);
			LoadingScreenManager.HideLoadingScreen(animated: true);
			SetProcess(enable: false);
		}
	}

	public void LoadScene(string scenePath, SceneLoadSettings settings, Action<Action> preActivation = null, Action<bool, LoadedSceneData> onComplete = null)
	{
		if (_currentLoadingScenePath == null)
		{
			GcManager.Instance.RequestCollectBlock(this, 2, 30000uL);
			_currentLoadingScenePath = scenePath;
			_currentLoadingSceneSettings = settings;
			_preSceneActivationCallback = preActivation;
			_onLoadCompleteCallback = onComplete;
			if (settings.ShowLoadingScreen)
			{
				LoadingScreenManager.SetLoadingScreenTextVisible(!settings.HideLoadingScreenText);
				LoadingScreenManager.ShowLoadingScreen(animated: true, StartSceneLoad);
			}
			else
			{
				StartSceneLoad();
			}
		}
	}

	private void StartSceneLoad()
	{
		if (_currentLoadingSceneSettings.LoadAsync)
		{
			SetProcess(enable: true);
			ResourceLoader.LoadThreadedRequest(_currentLoadingScenePath, "", useSubThreads: false, ResourceLoader.CacheMode.Reuse);
		}
		else
		{
			ScenePreloadCompleted();
		}
	}

	private void ScenePreloadCompleted()
	{
		SetProcess(enable: false);
		if (_preSceneActivationCallback != null)
		{
			_preSceneActivationCallback?.Invoke(ActivateLoadedScene);
			_preSceneActivationCallback = null;
		}
		else
		{
			ActivateLoadedScene();
		}
	}

	public void ActivateLoadedScene()
	{
		if (_currentLoadingScenePath == null)
		{
			return;
		}
		Time.GetTicksUsec();
		PackedScene loadedResource = ((!_currentLoadingSceneSettings.LoadAsync) ? ResourceLoader.Load<PackedScene>(_currentLoadingScenePath, null, ResourceLoader.CacheMode.Reuse) : ((PackedScene)ResourceLoader.LoadThreadedGet(_currentLoadingScenePath)));
		if (loadedResource == null || !loadedResource.IsValid())
		{
			loadedResource = ResourceLoader.Load<PackedScene>(_currentLoadingScenePath, null, ResourceLoader.CacheMode.Reuse);
		}
		if (loadedResource == null || !loadedResource.IsValid())
		{
			if (_loadTryCount > 3)
			{
				Log.Error("Failed to load scene:\n" + _currentLoadingScenePath, null, "C:\\Dev\\pratfall\\Project\\scripts\\scenes\\SceneManager.cs", 193);
				HandleSceneLoadError();
				return;
			}
			_loadTryCount++;
			WaitFrameJob.Create(delegate
			{
				if (Instance.IsValid())
				{
					ActivateLoadedScene();
				}
			}, 3uL);
			return;
		}
		Time.GetTicksUsec();
		Node instantiatedScene = loadedResource.Instantiate(PackedScene.GenEditState.Disabled);
		if (instantiatedScene == null || !instantiatedScene.IsValid())
		{
			instantiatedScene = loadedResource.Instantiate(PackedScene.GenEditState.Disabled);
		}
		Time.GetTicksUsec();
		if (instantiatedScene == null || !instantiatedScene.IsValid())
		{
			if (_instantiateTryCount > 3)
			{
				Log.Error("Failed to instantiate scene:\n" + _currentLoadingScenePath, null, "C:\\Dev\\pratfall\\Project\\scripts\\scenes\\SceneManager.cs", 226);
				HandleSceneLoadError();
				return;
			}
			_instantiateTryCount++;
			WaitFrameJob.Create(delegate
			{
				if (Instance.IsValid())
				{
					ActivateLoadedScene();
				}
			}, 3uL);
			return;
		}
		if (_currentLoadingSceneSettings.LoadMode == SceneLoadMode.Single)
		{
			UnloadAllScenes();
		}
		if (!World.IsValid())
		{
			Log.Error("Cannot activate scene because the World node is unavailable:", null, "C:\\Dev\\pratfall\\Project\\scripts\\scenes\\SceneManager.cs", 176);
			HandleSceneLoadError();
			return;
		}
		LoadedSceneData loadedScene = new LoadedSceneData
		{
			Path = _currentLoadingScenePath,
			RootNode = instantiatedScene
		};
		_loadedScenes.Add(loadedScene);
		Action<bool, LoadedSceneData> onLoadCompleteCallback = _onLoadCompleteCallback;
		_currentLoadingScenePath = null;
		_onLoadCompleteCallback = null;
		_loadTryCount = 0;
		_instantiateTryCount = 0;
		World.AddChild(instantiatedScene, forceReadableName: false, InternalMode.Disabled);
		if (_currentLoadingSceneSettings.AutoHideLoadingScreen)
		{
			LoadingScreenManager.HideLoadingScreen(animated: true);
		}
		GcManager.Instance.ReleaseCollectBlock(this);
		onLoadCompleteCallback?.Invoke(arg1: true, loadedScene);
	}

	private void HandleSceneLoadError()
	{
		Action<bool, LoadedSceneData> onLoadCompleteCallback = _onLoadCompleteCallback;
		CancelSceneLoad();
		onLoadCompleteCallback?.Invoke(arg1: false, null);
	}

	public bool IsSceneLoaded(string path)
	{
		return GetLoadedScene(path) != null;
	}

	public LoadedSceneData GetLoadedScene(Node node)
	{
		foreach (LoadedSceneData scene in _loadedScenes)
		{
			if (scene.RootNode == node)
			{
				return scene;
			}
		}
		return null;
	}

	public LoadedSceneData GetLoadedScene(string path)
	{
		foreach (LoadedSceneData scene in _loadedScenes)
		{
			if (scene.Path == path)
			{
				return scene;
			}
		}
		return null;
	}

	public List<LoadedSceneData> GetLoadedScenes()
	{
		return _loadedScenes;
	}

	public void UnloadScene(LoadedSceneData sceneData)
	{
		_loadedScenes.Remove(sceneData);
		if (sceneData.RootNode.IsValid())
		{
			sceneData.RootNode.QueueFree();
		}
	}

	public void UnloadAllScenes()
	{
		for (int i = _loadedScenes.Count - 1; i >= 0; i--)
		{
			LoadedSceneData sceneData = _loadedScenes[i];
			if (sceneData.RootNode.IsValid())
			{
				sceneData.RootNode.QueueFree();
			}
		}
		_loadedScenes.Clear();
	}
}
