using Godot;

[GlobalClass]
public partial class Generator_SpawnPipe : Generator_SpawnObjectCelled
{
	[Export(PropertyHint.None, "")]
	public float Radius = 3f;

	[Export(PropertyHint.None, "")]
	public float Length = 30f;

	[Export(PropertyHint.None, "")]
	public float StepSize = 2f;

	[Export(PropertyHint.None, "")]
	public Vector3 DirectionAxis = new Vector3(1f, 0f, 0f);

	[Export(PropertyHint.None, "")]
	public float PipeChance = 30f;

	protected override void RunObjectSDF(Vector3I pos, Vector3I pipePos, Vector3 rotation, ref float depth)
	{
		Vector3 p = pos - pipePos;
		p = new Basis(Quaternion.FromEuler(new Vector3(Mathf.DegToRad(rotation.X), Mathf.DegToRad(rotation.Y), Mathf.DegToRad(rotation.Z)))).Inverse() * p;
		float halfLength = Length * 0.5f;
		float z = Mathf.Clamp(p.Z, 0f - halfLength, halfLength);
		Vector3 closest = new Vector3(0f, 0f, z);
		float sdf = (p - closest).Length() - Radius;
		depth = VoxelField3D.SmoothMax(depth, 0f - sdf, 0.5f);
	}
}
