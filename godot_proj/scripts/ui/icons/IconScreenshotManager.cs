using System.Linq;
using Godot;

[Tool]
[GlobalClass]
public partial class IconScreenshotManager : Node3D
{
	[Export(PropertyHint.None, "")]
	public string TargetPath = "res://assets/icons/";

	[Export(PropertyHint.None, "")]
	public PackedScene ScreenshotTaker;

	[Export(PropertyHint.None, "")]
	public PackedScene[] Items;

	private string GetChildNameOfScene(PackedScene scene)
	{
		return scene.ResourcePath.Split('/').Last().Replace(".", "_")
			.Replace("_tscn", "");
	}

	private Node3D GetChildOfScene(PackedScene scene)
	{
		StringName name = new StringName(GetChildNameOfScene(scene));
		foreach (Node child in GetChildren())
		{
			if (child.Name == name)
			{
				return (Node3D)child;
			}
		}
		return null;
	}

	private void UpdateScenes()
	{
	}

	private void TakeAllScreenshots()
	{
	}
}
