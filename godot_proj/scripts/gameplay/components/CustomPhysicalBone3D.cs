using System.Collections.Generic;
using Godot;

[GlobalClass]
public partial class CustomPhysicalBone3D : PhysicalBone3D
{
	public List<Vector3> Torque = new List<Vector3>();

	public override void _IntegrateForces(PhysicsDirectBodyState3D state)
	{
		base._IntegrateForces(state);
		foreach (Vector3 vector3 in Torque)
		{
			state.ApplyTorqueImpulse(vector3);
		}
		Torque.Clear();
	}
}
