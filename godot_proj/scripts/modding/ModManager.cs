#define INCLUDE_LOGGING
#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;
using Godot;
using Godot.Bridge;
#if !IOS && !DISABLE_STEAMWORKS
using Steamworks.Ugc;
#endif

public static class ModManager
{
	public static readonly List<string> LoadedMods = new List<string>();

	public static string ModsDirectory;

	public static Action OnModsLoaded;

	public static bool IsInitialized { get; private set; }

	public static bool IsLoading { get; private set; }

	public static List<ModManifest> Mods { get; private set; } = new List<ModManifest>(32);

	public static int EnabledModCount => LoadedMods.Count;

	public static bool ShouldLoadMods => !SystemArguments.HasFlag("--qh-skip-mods");

	public static bool ShouldHideModLoaderUi
	{
		get
		{
			if (!Game.IsRunningOnConsole && !Game.IsRunningOnMobile)
			{
				return SystemArguments.HasFlag("--qh-disable-mod-ui");
			}
			return true;
		}
	}

	public static void Setup()
	{
		if (IsInitialized)
		{
			return;
		}
		Steam.SetupWorkshopCallbacks(delegate
		{
			LoadAllModManifests(isInitialLoad: false);
		});
		try
		{
			CreateModDirectory();
			if (!DoesLoadedModsFileExist())
			{
				WriteLoadedModsToFile();
			}
			LoadAllModManifests(isInitialLoad: true, delegate
			{
				if (ShouldLoadMods)
				{
					LoadEnabledMods();
					LoadAutoLoadMods();
				}
			});
			IsInitialized = true;
		}
		catch
		{
		}
	}

	private static void LoadEnabledMods()
	{
		try
		{
			Log.Always("Loading enabled mods from file", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\modding\\ModManager.cs", 69);
			CreateModDirectory();
			List<string> enabledMods = ReadLoadedModsFromFile();
			if (enabledMods == null || enabledMods.Count == 0)
			{
				return;
			}
			foreach (string modName in enabledMods)
			{
				if (!string.IsNullOrEmpty(modName))
				{
					ModManifest manifest = GetModManifestFromDirectory(modName);
					if (manifest != null)
					{
						EnableMod(manifest);
					}
				}
			}
		}
		catch
		{
		}
	}

	private static void LoadAutoLoadMods()
	{
		try
		{
			Log.Always("Loading autoload mods", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\modding\\ModManager.cs", 96);
			CreateModDirectory();
			if (Mods == null || Mods.Count == 0)
			{
				return;
			}
			foreach (ModManifest mod in Mods)
			{
				if (mod != null && mod.AutoLoad)
				{
					EnableMod(mod);
				}
			}
		}
		catch
		{
		}
	}

	private static ModManifest GetModManifestFromDirectory(string nodDirectory)
	{
		if (string.IsNullOrEmpty(nodDirectory))
		{
			return null;
		}
		if (Mods == null)
		{
			return null;
		}
		foreach (ModManifest mod in Mods)
		{
			try
			{
				if (mod.Directory == nodDirectory)
				{
					return mod;
				}
			}
			catch
			{
			}
		}
		return null;
	}

	public static bool EnableMod(ModManifest manifest)
	{
		if (manifest == null || IsModEnabled(manifest))
		{
			return false;
		}
		CrashReporter.SetTag("mods", "1");
		CreateModDirectory();
		LoadAssembly(manifest);
		LoadPackage(manifest, Game.RootNode);
		LoadedMods.Add(manifest.Directory);
		WriteLoadedModsToFile();
#if !IOS && !DISABLE_STEAMWORKS
		if (manifest.IsSteamWorkshopMod && manifest.SteamWorkshopManifest != null)
		{
			Steam.StartPlaytimeTracking(manifest.SteamWorkshopItem.Id);
		}
#endif
		Log.Always("Enabled mod: " + manifest.DirectoryName, Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\modding\\ModManager.cs", 158);
		return true;
	}

	public static bool DisableMod(ModManifest manifest)
	{
		if (manifest == null || !IsModEnabled(manifest))
		{
			return false;
		}
		CreateModDirectory();
		UnloadPackage(manifest);
		UnloadAssembly(manifest);
		LoadedMods.Remove(manifest.Directory);
		WriteLoadedModsToFile();
#if !IOS && !DISABLE_STEAMWORKS
		if (manifest.IsSteamWorkshopMod && manifest.SteamWorkshopManifest != null)
		{
			Steam.StopPlaytimeTracking(manifest.SteamWorkshopItem.Id);
		}
#endif
		Log.Always("Disabled mod: " + manifest.DirectoryName, Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\modding\\ModManager.cs", 181);
		return true;
	}

	public static bool IsModEnabled(ModManifest manifest)
	{
		if (manifest == null)
		{
			return false;
		}
		foreach (string mod in LoadedMods)
		{
			try
			{
				if (mod == null || !(mod == manifest.Directory))
				{
					continue;
				}
				return true;
			}
			catch
			{
			}
		}
		return false;
	}

	private static void LoadAssembly(ModManifest manifest)
	{
		try
		{
			if (string.IsNullOrEmpty(manifest.Assembly))
			{
				return;
			}
			string dllPath = Path.Combine(ProjectSettings.GlobalizePath(manifest.Directory), manifest.Assembly);
			if (!File.Exists(dllPath))
			{
				return;
			}
			AssemblyLoadContext context = AssemblyLoadContext.GetLoadContext(typeof(ScriptManagerBridge).Assembly);
			if (context == null)
			{
				return;
			}
			context.Resolving += ResolveFromLoadedAssemblies;
			try
			{
				Assembly assembly = context.LoadFromAssemblyPath(dllPath);
				try
				{
					ScriptManagerBridge.LookupScriptsInAssembly(assembly);
				}
				catch
				{
				}
				manifest.LoadedAssembly = assembly;
				manifest.LoadedAssemblyLoadContext = context;
				CallModEntryMethod(manifest, "ModInit");
			}
			finally
			{
				context.Resolving -= ResolveFromLoadedAssemblies;
			}
		}
		catch
		{
		}
	}

	private static Assembly ResolveFromLoadedAssemblies(AssemblyLoadContext context, AssemblyName assemblyName)
	{
		foreach (AssemblyLoadContext item in AssemblyLoadContext.All)
		{
			foreach (Assembly loaded in item.Assemblies)
			{
				if (loaded.GetName().Name == assemblyName.Name)
				{
					return loaded;
				}
			}
		}
		return null;
	}

	private static void UnloadAssembly(ModManifest manifest)
	{
		if (manifest == null || manifest.LoadedAssemblyLoadContext == null || manifest.LoadedAssembly == null)
		{
			return;
		}
		try
		{
			CallModEntryMethod(manifest, "ModDestroy");
			manifest.LoadedAssemblyLoadContext.Unload();
			manifest.LoadedAssembly = null;
			manifest.LoadedAssemblyLoadContext = null;
			GC.Collect();
			GC.WaitForPendingFinalizers();
			GC.Collect();
		}
		catch
		{
		}
	}

	private static void CallModEntryMethod(ModManifest manifest, string methodName)
	{
		try
		{
			if (manifest.LoadedAssembly == null)
			{
				return;
			}
			Type modEntryType = manifest.LoadedAssembly.GetType("ModEntry");
			if (!(modEntryType == null))
			{
				System.Reflection.MethodInfo modInitMethod = modEntryType.GetMethod(methodName, BindingFlags.Static | BindingFlags.Public);
				if (!(modInitMethod == null))
				{
					modInitMethod.Invoke(null, null);
				}
			}
		}
		catch
		{
		}
	}

	private static void LoadPackage(ModManifest manifest, Node parent)
	{
		try
		{
			if (string.IsNullOrEmpty(manifest.PackageName) || !parent.IsValid())
			{
				return;
			}
			try
			{
				if (!ProjectSettings.LoadResourcePack(manifest.Directory + "/" + manifest.PackageName))
				{
					return;
				}
			}
			catch
			{
			}
			if (!manifest.SkipRootSceneLoad)
			{
				PackedScene importedScene = ResourceLoader.Load("res://" + manifest.DirectoryName + "/root.tscn", "", ResourceLoader.CacheMode.Reuse) as PackedScene;
				if (importedScene.IsValid())
				{
					Node instantiatedScene = importedScene.Instantiate(PackedScene.GenEditState.Disabled);
					parent.AddChild(instantiatedScene, forceReadableName: false, Node.InternalMode.Disabled);
					manifest.RootNode = instantiatedScene;
				}
			}
		}
		catch
		{
		}
	}

	private static void UnloadPackage(ModManifest manifest)
	{
		try
		{
			if (manifest != null && manifest.RootNode.IsValid())
			{
				manifest.RootNode.Free();
				manifest.RootNode = null;
			}
		}
		catch
		{
		}
	}

	public static void LoadAllModManifests(bool isInitialLoad, Action onComplete = null)
	{
		Log.Always("Loading all mod manifests", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\modding\\ModManager.cs", 372);
		IsLoading = true;
		Mods.Clear();
		LoadAllModManifestsFromBuild(Mods);
		LoadAllModManifestsFromSteamWorkshop(isInitialLoad, Mods, delegate
		{
			IsLoading = false;
			OnModsLoaded?.Invoke();
			onComplete?.Invoke();
		});
	}

	private static void LoadAllModManifestsFromBuild(List<ModManifest> manifests)
	{
		try
		{
			CreateModDirectory();
			using DirAccess dir = DirAccess.Open(ModsDirectory);
			if (dir == null)
			{
				Log.Error("Failed to open mod directory: " + ModsDirectory, null, "C:\\Dev\\pratfall\\Project\\scripts\\modding\\ModManager.cs", 398);
				return;
			}
			dir.ListDirBegin();
			while (true)
			{
				string folderName = dir.GetNext();
				if (string.IsNullOrEmpty(folderName))
				{
					break;
				}
				if (!dir.CurrentIsDir() || folderName.StartsWith("."))
				{
					continue;
				}
				string directoryPath = ModsDirectory + "/" + folderName;
				string manifestPath = directoryPath + "/manifest.json";
				if (!Godot.FileAccess.FileExists(manifestPath))
				{
					continue;
				}
				try
				{
					using Godot.FileAccess file = Godot.FileAccess.Open(manifestPath, Godot.FileAccess.ModeFlags.Read);
					if (file == null)
					{
						Log.Error("Failed to open manifest: " + manifestPath, null, "C:\\Dev\\pratfall\\Project\\scripts\\modding\\ModManager.cs", 423);
						continue;
					}
					ModManifest manifest = JsonSerializer.Deserialize(file.GetAsText(), ModManifestSourceGenerationContext.Default.ModManifest);
					if (manifest != null)
					{
						manifest.Directory = directoryPath;
						manifest.DirectoryName = Path.GetFileName(directoryPath);
						manifests.Add(manifest);
					}
				}
				catch
				{
				}
			}
			dir.ListDirEnd();
		}
		catch
		{
		}
	}

	private static void LoadAllModManifestsFromSteamWorkshop(bool isInitialLoad, List<ModManifest> manifests, Action onComplete)
	{
#if !IOS && !DISABLE_STEAMWORKS
		Steam.GetAllSubscribedWorkshopItems(delegate(List<Item> mods)
		{
			foreach (Item current in mods)
			{
				try
				{
					string directory = current.Directory;
					string path = directory + "/manifest.json";
					if (!File.Exists(path))
					{
						if (isInitialLoad)
						{
							Steam.DownloadWorkshopItem(current.Id);
						}
					}
					else
					{
						ModManifest modManifest = JsonSerializer.Deserialize(File.ReadAllText(path), ModManifestSourceGenerationContext.Default.ModManifest);
						if (modManifest != null)
						{
							string text = directory + "/workshop_manifest.json";
							if (File.Exists(text))
							{
								string json = File.ReadAllText(text);
								modManifest.SteamWorkshopManifest = JsonSerializer.Deserialize(json, SteamWorkshopManifestSourceGenerationContext.Default.SteamWorkshopManifest);
								modManifest.DirectoryName = modManifest.SteamWorkshopManifest.FolderName;
							}
							else
							{
								Log.Error("Failed to find workshop manifest: " + text, null, "C:\\Dev\\pratfall\\Project\\scripts\\modding\\ModManager.cs", 496);
							}
							modManifest.Directory = directory;
							modManifest.IsSteamWorkshopMod = true;
							modManifest.SteamWorkshopItem = current;
							manifests.Add(modManifest);
						}
					}
				}
				catch
				{
				}
			}
			onComplete?.Invoke();
		});
#else
		onComplete?.Invoke();
#endif
	}

	private static void CreateModDirectory()
	{
		try
		{
			if (string.IsNullOrEmpty(ModsDirectory))
			{
				string overridePath = SystemArguments.GetArgFor("--qh-mod-directory");
				if (!string.IsNullOrEmpty(overridePath))
				{
					ModsDirectory = overridePath;
				}
				else if (Game.IsRunningInEditor || OS.HasFeature("macos"))
				{
					ModsDirectory = Game.Platform.GetUserDataPath() + "/mods";
				}
				else
				{
					ModsDirectory = Path.GetDirectoryName(OS.GetExecutablePath()) + "/mods";
				}
				Log.Always("Using mod directory: " + ModsDirectory, Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\modding\\ModManager.cs", 547);
				if (!DirAccess.DirExistsAbsolute(ModsDirectory))
				{
					DirAccess.MakeDirAbsolute(ModsDirectory);
				}
			}
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
	}

	private static void WriteLoadedModsToFile()
	{
		try
		{
			CreateModDirectory();
			string json = JsonSerializer.Serialize(LoadedMods, ModManifestSourceGenerationContext.Default.ListString);
			using Godot.FileAccess file = Godot.FileAccess.Open(ModsDirectory + "/enabled_mods.json", Godot.FileAccess.ModeFlags.Write);
			file?.StoreString(json);
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
	}

	private static List<string> ReadLoadedModsFromFile()
	{
		try
		{
			CreateModDirectory();
			if (!DoesLoadedModsFileExist())
			{
				return null;
			}
			using Godot.FileAccess file = Godot.FileAccess.Open(ModsDirectory + "/enabled_mods.json", Godot.FileAccess.ModeFlags.Read);
			return JsonSerializer.Deserialize(file.GetAsText(), ModManifestSourceGenerationContext.Default.ListString);
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
			return null;
		}
	}

	private static bool DoesLoadedModsFileExist()
	{
		try
		{
			CreateModDirectory();
			return Godot.FileAccess.FileExists(ModsDirectory + "/enabled_mods.json");
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
			return false;
		}
	}
}
