using Godot;

public struct PhysicsContact
{
	public Vector3 Position;

	public Vector3 Normal;

	public Vector3 Velocity;

	public PhysicsBody3D Body;

	public bool IsConfirmed;

	public ulong Rid;
}
