using Godot;

[GlobalClass]
public partial class PlayerSpawn : Node3D
{
	[Export(PropertyHint.None, "")]
	public Vector3 SpawnAreaSize = new Vector3(2f, 2f, 2f);

	public Vector3 GetSpawnPosition()
	{
		return new Vector3(base.GlobalPosition.X, base.GlobalPosition.Y + 1f, base.GlobalPosition.Z);
	}

	public Vector3 GetSpawnRotation()
	{
		return base.GlobalRotation;
	}
}
