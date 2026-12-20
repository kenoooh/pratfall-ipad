using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
public partial class ApplyPhysicsDeltaComponent : Node3D, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Node3D Reference;

	[Export(PropertyHint.None, "")]
	public RigidBody3D RigidBody;

	[Export(PropertyHint.None, "")]
	public float ForceMultiplier = 1f;

	private Vector3 _prevAnchorPos;

	private Basis _prevAnchorBasis;

	private Vector3 _prevAnchorVel;

	public override void _Ready()
	{
		_prevAnchorPos = Reference.GlobalPosition;
		_prevAnchorBasis = Reference.GlobalTransform.Basis;
	}

	public override void _PhysicsProcess(double delta)
	{
		float dt = (float)delta;
		Vector3 anchorPos = Reference.GlobalPosition;
		Basis anchorBasis = Reference.GlobalTransform.Basis.Orthonormalized();
		Vector3 anchorVel = (anchorPos - _prevAnchorPos) / dt;
		Vector3 anchorAccel = (anchorVel - _prevAnchorVel) / dt;
		RigidBody.ApplyCentralForceSafe(-anchorAccel * RigidBody.Mass * 0.5f * ForceMultiplier);
		Quaternion prevQ = _prevAnchorBasis.GetRotationQuaternion();
		Quaternion deltaQ = anchorBasis.GetRotationQuaternion() * prevQ.Inverse();
		float angle = deltaQ.GetAngle();
		Vector3 axis = deltaQ.GetAxis();
		if (angle > 0.0001f)
		{
			Vector3 angularVel = axis * angle / dt;
			RigidBody.ApplyCentralForceSafe(-angularVel * 0.2f * ForceMultiplier);
		}
		_prevAnchorPos = anchorPos;
		_prevAnchorVel = anchorVel;
		_prevAnchorBasis = anchorBasis;
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
