using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json.Serialization;
using Godot;
#if !IOS && !DISABLE_STEAMWORKS
using Steamworks.Ugc;
#endif

public class ModManifest
{
	public string Name { get; init; }

	public string Version { get; init; }

	public string Description { get; init; }

	public string Author { get; init; }

	public string[] Tags { get; init; }

	public string PackageName { get; init; }

	public bool SkipRootSceneLoad { get; init; }

	public string Assembly { get; init; }

	public bool AutoLoad { get; init; }

	[JsonIgnore]
	public string Directory { get; set; }

	[JsonIgnore]
	public string DirectoryName { get; set; }

	[JsonIgnore]
	public bool IsSteamWorkshopMod { get; set; }

	[JsonIgnore]
	public SteamWorkshopManifest SteamWorkshopManifest { get; set; }

#if !IOS && !DISABLE_STEAMWORKS
	[JsonIgnore]
	public Item SteamWorkshopItem { get; set; }
#endif

	[JsonIgnore]
	public Node RootNode { get; set; }

	[JsonIgnore]
	public AssemblyLoadContext LoadedAssemblyLoadContext { get; set; }

	[JsonIgnore]
	public Assembly LoadedAssembly { get; set; }

	public override string ToString()
	{
		return $"Name: {Name}, Version: {Version}, PackageName: {PackageName}, Assembly: {Assembly}, Directory: {Directory}, DirectoryName: {DirectoryName}";
	}
}
