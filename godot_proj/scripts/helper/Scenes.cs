#define INCLUDE_LOGGING
using Godot;

public static class Scenes
{
	public const string GAME_CONTROLLER_SCENE_PATH = "res://scenes/core/game_controller.tscn";

	public const string INTRO_SCENE_PATH = "res://scenes/intro.tscn";

	public const string MAIN_MENU_SCENE_PATH = "res://scenes/main_menu.tscn";

	public const string GAME_SCENE_PATH = "res://scenes/game.tscn";

	public const string EMPTY_SCENE_PATH = "res://scenes/empty.tscn";

	public const string SHADER_COMPILER_PATH = "res://scenes/shader_compiler.tscn";

	private const int MaxSceneLoadTries = 3;

	public static void LoadAndAddScene(Node parent, string scenePath, int tryCount = 0)
	{
		if (tryCount > 0)
		{
			Log.Error($"Failed to load first scene, try count:\n{tryCount} - {scenePath}", null, "C:\\Dev\\pratfall\\Project\\scripts\\helper\\Scenes.cs", 22);
		}
		if (tryCount > 3)
		{
			return;
		}
		WaitFrameJob.Create(delegate
		{
			try
			{
				Node node = SceneCache.CreateInstanceFromScene<Node>(scenePath);
				if (node.IsValid())
				{
					parent.AddChild(node, forceReadableName: false, Node.InternalMode.Disabled);
				}
				else
				{
					tryCount++;
					LoadAndAddScene(parent, scenePath, tryCount);
				}
			}
			catch
			{
				tryCount++;
				LoadAndAddScene(parent, scenePath, tryCount);
			}
		}, 3uL);
	}
}
