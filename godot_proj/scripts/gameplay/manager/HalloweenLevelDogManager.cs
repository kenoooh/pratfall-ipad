using Godot;

[GlobalClass]
public partial class HalloweenLevelDogManager : Node3DEntity
{
	[Export(PropertyHint.File, "*.res,*.tres")]
	public string DogMeshPath;

	[Export(PropertyHint.None, "")]
	public MeshInstance3D DogMeshInstance;

	public override void _Ready()
	{
		base._Ready();
		if (HalloweenManager.IsHalloweenEvent())
		{
			Mesh dogMesh = SeasonalEvents.LoadContent<Mesh>(DogMeshPath);
			if (dogMesh.IsValid() && DogMeshInstance.IsValid())
			{
				DogMeshInstance.Mesh = dogMesh;
			}
		}
	}
}
