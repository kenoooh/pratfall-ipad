#define INCLUDE_LOGGING
using Godot;

public static class PhysicsHelperExtension
{
	public static void ApplyCentralImpulseSafe(this RigidBody3D rigidBody3D, Vector3 impulse)
	{
		if (impulse.IsFinite())
		{
			rigidBody3D.ApplyCentralImpulse(impulse);
			return;
		}
		Log.Error($"Apply Central impulse failed:\n {impulse} to rigid body: {rigidBody3D.GetPath()}", null, "C:\\Dev\\pratfall\\Project\\scripts\\helper\\PhysicsHelper.cs", 133);
	}

	public static void ApplyForceSafe(this RigidBody3D rigidBody3D, Vector3 force)
	{
		if (force.IsFinite())
		{
			rigidBody3D.ApplyForce(force);
			return;
		}
		Log.Error($"Apply force failed:\n {force} to rigid body: {rigidBody3D.GetPath()}", null, "C:\\Dev\\pratfall\\Project\\scripts\\helper\\PhysicsHelper.cs", 145);
	}

	public static void ApplyCentralForceSafe(this RigidBody3D rigidBody3D, Vector3 force)
	{
		if (force.IsFinite())
		{
			rigidBody3D.ApplyCentralForce(force);
			return;
		}
		Log.Error($"Apply central force failed:\n {force} to rigid body: {rigidBody3D.GetPath()}", null, "C:\\Dev\\pratfall\\Project\\scripts\\helper\\PhysicsHelper.cs", 157);
	}

	public static void ApplyImpulseSafe(this RigidBody3D rigidBody3D, Vector3 force)
	{
		if (force.IsFinite())
		{
			rigidBody3D.ApplyImpulse(force);
			return;
		}
		Log.Error($"Apply impulse failed:\n {force} to rigid body: {rigidBody3D.GetPath()}", null, "C:\\Dev\\pratfall\\Project\\scripts\\helper\\PhysicsHelper.cs", 169);
	}

	public static void ApplyTorqueImpulseSafe(this RigidBody3D rigidBody3D, Vector3 force)
	{
		if (force.IsFinite())
		{
			rigidBody3D.ApplyTorqueImpulse(force);
			return;
		}
		Log.Error($"Apply torque impulse failed:\n {force} to rigid body: {rigidBody3D.GetPath()}", null, "C:\\Dev\\pratfall\\Project\\scripts\\helper\\PhysicsHelper.cs", 181);
	}

	public static void ApplyCentralImpulseSafe(this PhysicalBone3D bone, Vector3 impulse)
	{
		if (impulse.IsFinite())
		{
			bone.ApplyCentralImpulse(impulse);
			return;
		}
		Log.Error($"Apply Central impulse failed:\n {impulse} to bone: {bone.GetPath()}", null, "C:\\Dev\\pratfall\\Project\\scripts\\helper\\PhysicsHelper.cs", 193);
	}

	public static bool IsZeroApproxSafe(this Vector3 vector)
	{
		if (vector.X.IsZeroApproxSafe() && vector.Y.IsZeroApproxSafe())
		{
			return vector.Z.IsZeroApproxSafe();
		}
		return false;
	}

	public static bool IsZeroApproxSafe(this float val)
	{
		return (double)Mathf.Abs(val) < 1E-05;
	}

	public static void LookAtSafe(this Node3D node, Vector3 target, Vector3 up)
	{
		if (up.IsZeroApproxSafe())
		{
			up = Vector3.Up;
		}
		Vector3 dir = (node.GlobalPosition - target).Normalized();
		if (Mathf.Abs(dir.Dot(up)) > 0.99f)
		{
			Vector3 newUp = up.Cross(dir);
			if (newUp.IsZeroApproxSafe())
			{
				newUp = up.Cross(dir.Cross(Vector3.Forward));
			}
			if (!newUp.IsZeroApproxSafe() && node.GlobalPosition.DistanceSquaredTo(target) > 0.0001f)
			{
				node.LookAt(target, newUp);
			}
		}
		else if (node.GlobalPosition.DistanceSquaredTo(target) > 0.0001f)
		{
			node.LookAt(target, up);
		}
	}

	public static Transform3D LookingAtSafe(this Transform3D node, Vector3 target, Vector3 up)
	{
		if (up.IsZeroApproxSafe())
		{
			up = Vector3.Up;
		}
		Vector3 dir = (node.Origin - target).Normalized();
		if (Mathf.Abs(dir.Dot(up)) > 0.99f)
		{
			Vector3 newUp = up.Cross(dir);
			if (newUp.IsZeroApproxSafe())
			{
				newUp = up.Cross(dir.Cross(Vector3.Forward));
			}
			return node.LookingAt(target, newUp);
		}
		if (node.Origin.DistanceSquaredTo(target) > 0.0001f)
		{
			return node.LookingAt(target, up);
		}
		return node;
	}

	public static Basis LookingAtSafe(this Basis node, Vector3 from, Vector3 target, Vector3 up)
	{
		if (up.IsZeroApproxSafe())
		{
			up = Vector3.Up;
		}
		Vector3 dir = (from - target).Normalized();
		if (Mathf.Abs(dir.Dot(up)) > 0.99f)
		{
			Vector3 newUp = up.Cross(dir);
			if (newUp.IsZeroApproxSafe())
			{
				newUp = up.Cross(dir.Cross(Vector3.Forward));
			}
			return Basis.LookingAt(target, newUp);
		}
		if (from.DistanceSquaredTo(target) > 0.0001f)
		{
			return Basis.LookingAt(target, up);
		}
		return node;
	}
}
