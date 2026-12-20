using Godot;

[GlobalClass]
public partial class HalloweenMainMenuManager : Node3DEntity
{
	public static HalloweenMainMenuManager Instance;

	[Export(PropertyHint.File, "*.tscn")]
	public string HalloweenHubScenePath;

	[Export(PropertyHint.File, "*.res,*.tres")]
	public string DogMeshPath;

	[Export(PropertyHint.None, "")]
	public Node3D NormalDirectionalLight1;

	[Export(PropertyHint.None, "")]
	public Node3D NormalDirectionalLight2;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D DogMeshInstance;

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
		GraphicsProfile.ApplyToMainMenu(NormalDirectionalLight1 as Light3D, NormalDirectionalLight2 as Light3D);
		if (HalloweenManager.IsHalloweenEvent())
		{
			CallDeferred(MethodName.SpawnHalloweenScene);
		}
	}

	private void SpawnHalloweenScene()
	{
		PackedScene hubScene = SeasonalEvents.LoadContent<PackedScene>(HalloweenHubScenePath);
		if (hubScene.IsValid())
		{
			NormalDirectionalLight1.Visible = false;
			NormalDirectionalLight2.Visible = false;
			Node3D instance = hubScene.Instantiate<Node3D>(PackedScene.GenEditState.Disabled);
			AddChild(instance, forceReadableName: false, InternalMode.Disabled);
			GraphicsProfile.ApplyToHalloweenScene(instance);
			Mesh dogMesh = SeasonalEvents.LoadContent<Mesh>(DogMeshPath);
			if (dogMesh.IsValid() && DogMeshInstance.IsValid())
			{
				DogMeshInstance.Mesh = dogMesh;
			}
		}
	}
}
