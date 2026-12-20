using Godot;

public class LoadedSceneData
{
	public string Path;

	public Node RootNode;

	public override string ToString()
	{
		return $"Path: {Path}, RootNode: {RootNode}";
	}
}
